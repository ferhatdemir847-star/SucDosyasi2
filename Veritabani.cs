using System.Data.SQLite;
using System.Text.Json;

namespace SucDosyasi;

public static class Veritabani
{
    public static readonly string Dosya = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SucDosyasi2", "suc_dosyasi.db");
    public static string BaglantiCumlesi => new SQLiteConnectionStringBuilder { DataSource = Dosya }.ConnectionString;
    public static int AktifKullaniciId { get; private set; }
    public static string AktifKullaniciAdi { get; private set; } = "";
    public static int ToplamPuan { get; private set; }
    public static int AcikSeviye { get; private set; } = 1;

    public static string RutbeGetir(int puan) => puan switch
    {
        >= 1500 => "Başdedektif",
        >= 1000 => "Kıdemli Dedektif",
        >= 500 => "Dedektif",
        _ => "Çaylak Dedektif"
    };

    private static SQLiteConnection Ac()
    {
        var c = new SQLiteConnection(BaglantiCumlesi);
        try
        {
            c.Open();
            using var cmd = new SQLiteCommand("PRAGMA foreign_keys=ON; PRAGMA busy_timeout=5000;", c);
            cmd.ExecuteNonQuery();
            return c;
        }
        catch { c.Dispose(); throw; }
    }

    private static SQLiteCommand Komut(SQLiteConnection c, string sql, SQLiteTransaction? tx = null,
        params (string Ad, object Deger)[] p)
    {
        var cmd = new SQLiteCommand(sql, c);
        if (tx != null) cmd.Transaction = tx;
        foreach (var (ad, deger) in p) cmd.Parameters.AddWithValue(ad, deger);
        return cmd;
    }

    private static bool KolonVar(SQLiteConnection c, string tablo, string kolon)
    {
        using var cmd = Komut(c, $"PRAGMA table_info({tablo})");
        using var r = cmd.ExecuteReader();
        while (r.Read()) if (r.GetString(1) == kolon) return true;
        return false;
    }

    public static void VeritabaniOlustur()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Dosya)!);
        using var c = Ac();
        using (var cmd = Komut(c, """
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciAdi TEXT UNIQUE NOT NULL, Sifre TEXT NOT NULL,
                ToplamPuan INTEGER NOT NULL DEFAULT 0, AcikSeviye INTEGER NOT NULL DEFAULT 1,
                SifreSurumu INTEGER NOT NULL DEFAULT 0);
            CREATE TABLE IF NOT EXISTS CaseResults (
                Id INTEGER PRIMARY KEY AUTOINCREMENT, UserId INTEGER NOT NULL,
                VakaAdi TEXT NOT NULL, KazanilanPuan INTEGER NOT NULL,
                BasariliMi INTEGER NOT NULL, Tarih TEXT NOT NULL, VakaId TEXT,
                FOREIGN KEY(UserId) REFERENCES Users(Id));
            CREATE TABLE IF NOT EXISTS DynamicCases (
                Id TEXT PRIMARY KEY, VakaJson TEXT NOT NULL, Tarih TEXT NOT NULL);
            """)) cmd.ExecuteNonQuery();

        // Eski sürümün tabloları da kullanılabilir; eksik kolonlar eklenir.
        if (!KolonVar(c, "Users", "SifreSurumu"))
            using (var cmd = Komut(c, "ALTER TABLE Users ADD COLUMN SifreSurumu INTEGER NOT NULL DEFAULT 0")) cmd.ExecuteNonQuery();
        if (!KolonVar(c, "CaseResults", "VakaId"))
            using (var cmd = Komut(c, "ALTER TABLE CaseResults ADD COLUMN VakaId TEXT")) cmd.ExecuteNonQuery();

        using var tx = c.BeginTransaction();
        var eski = new List<(long Id, string Sifre)>();
        using (var cmd = Komut(c, "SELECT Id,Sifre FROM Users WHERE SifreSurumu=0", tx))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) eski.Add((r.GetInt64(0), r.GetString(1)));
        foreach (var u in eski)
            using (var cmd = Komut(c, "UPDATE Users SET Sifre=@s,SifreSurumu=1 WHERE Id=@id", tx,
                ("@s", SifreGuvenligi.Ozetle(u.Sifre)), ("@id", u.Id))) cmd.ExecuteNonQuery();
        using (var cmd = Komut(c, """
            UPDATE CaseResults SET VakaId=CASE VakaAdi
                WHEN 'Level 1: Kayıp Elmas' THEN 'kariyer-1'
                WHEN 'Level 2: Gece Yarısı Cinayeti' THEN 'kariyer-2'
                WHEN 'Level 3: Gizli Dosya 47' THEN 'kariyer-3'
                ELSE VakaId END WHERE VakaId IS NULL;
            CREATE INDEX IF NOT EXISTS IX_Sonuc ON CaseResults(UserId,VakaId,BasariliMi);
            """, tx)) cmd.ExecuteNonQuery();
        tx.Commit();
    }

    public static bool Kayit(string kullanici, string sifre)
    {
        kullanici = kullanici.Trim();
        if (kullanici.Length < 3 || kullanici.Length > 30 || sifre.Length < 8 || sifre.Length > 128 || string.IsNullOrWhiteSpace(sifre))
            throw new ArgumentException("Kod adı 3–30, şifre 8–128 karakter olmalıdır.");
        string hash = SifreGuvenligi.Ozetle(sifre);
        using var c = Ac();
        using var cmd = Komut(c, """
            INSERT INTO Users(KullaniciAdi,Sifre,SifreSurumu,ToplamPuan,AcikSeviye)
            VALUES(@k,@s,1,0,1) ON CONFLICT(KullaniciAdi) DO NOTHING
            """, null, ("@k", kullanici), ("@s", hash));
        return cmd.ExecuteNonQuery() == 1;
    }

    public static bool Giris(string kullanici, string sifre)
    {
        using var c = Ac();
        using var cmd = Komut(c, "SELECT Id,KullaniciAdi,Sifre,ToplamPuan,AcikSeviye FROM Users WHERE KullaniciAdi=@k",
            null, ("@k", kullanici.Trim()));
        using var r = cmd.ExecuteReader();
        if (!r.Read() || !SifreGuvenligi.Dogrula(sifre, r.GetString(2))) return false;
        AktifKullaniciId = r.GetInt32(0); AktifKullaniciAdi = r.GetString(1);
        ToplamPuan = r.GetInt32(3); AcikSeviye = Math.Clamp(r.GetInt32(4), 1, 3);
        return true;
    }

    public static void Cikis()
    { AktifKullaniciId = 0; AktifKullaniciAdi = ""; ToplamPuan = 0; AcikSeviye = 1; }

    public static VakaModel VakaKaydet(VakaModel vaka)
    {
        using var c = Ac();
        using (var cmd = Komut(c, """
            INSERT INTO DynamicCases(Id,VakaJson,Tarih) VALUES(@i,@j,@t) ON CONFLICT(Id) DO NOTHING
            """, null, ("@i", vaka.Id), ("@j", JsonSerializer.Serialize(vaka)), ("@t", DateTime.UtcNow.ToString("O"))))
            cmd.ExecuteNonQuery();
        using var oku = Komut(c, "SELECT VakaJson FROM DynamicCases WHERE Id=@i", null, ("@i", vaka.Id));
        return JsonSerializer.Deserialize<VakaModel>((string)oku.ExecuteScalar()!)!;
    }

    public static List<VakaModel> Arsiv()
    {
        using var c = Ac();
        using var cmd = Komut(c, "SELECT VakaJson FROM DynamicCases ORDER BY Tarih DESC");
        using var r = cmd.ExecuteReader();
        var liste = new List<VakaModel>();
        while (r.Read())
        {
            var vaka = JsonSerializer.Deserialize<VakaModel>(r.GetString(0));
            if (vaka != null) liste.Add(vaka);
        }
        return liste;
    }

    public static KararSonucu SonucKaydet(VakaModel vaka, string kisi, string delil, string celiski, bool ipucu)
    {
        if (AktifKullaniciId == 0 || vaka.Seviye > AcikSeviye) throw new InvalidOperationException("Vaka erişime kapalı.");
        bool kisiDogru = kisi == vaka.DogruSupheli;
        bool delilDogru = delil == vaka.DogruDelil;
        bool basari = kisiDogru && delilDogru;
        int ham = basari ? 600 + (celiski == vaka.DogruCeliski ? 50 : 0) : kisiDogru ? 0 : -200;
        if (ipucu) ham -= 50;
        using var c = Ac();
        using var tx = c.BeginTransaction();
        using var kontrol = Komut(c, "SELECT COUNT(*) FROM CaseResults WHERE UserId=@u AND VakaId=@v AND BasariliMi=1",
            tx, ("@u", AktifKullaniciId), ("@v", vaka.Id));
        bool tekrar = Convert.ToInt64(kontrol.ExecuteScalar()) > 0;
        int oncekiPuan, oncekiSeviye;
        using (var cmd = Komut(c, "SELECT ToplamPuan,AcikSeviye FROM Users WHERE Id=@u", tx, ("@u", AktifKullaniciId)))
        using (var r = cmd.ExecuteReader())
        {
            if (!r.Read()) throw new InvalidOperationException("Hesap bulunamadı.");
            oncekiPuan = r.GetInt32(0); oncekiSeviye = r.GetInt32(1);
        }
        int yeniPuan = Math.Max(0, oncekiPuan + (tekrar ? 0 : ham));
        int yeniSeviye = basari && vaka.Kariyer && vaka.Seviye == oncekiSeviye
            ? Math.Min(3, oncekiSeviye + 1) : oncekiSeviye;
        int fark = yeniPuan - oncekiPuan;
        using (var cmd = Komut(c, "UPDATE Users SET ToplamPuan=@p,AcikSeviye=@s WHERE Id=@u", tx,
            ("@p", yeniPuan), ("@s", yeniSeviye), ("@u", AktifKullaniciId))) cmd.ExecuteNonQuery();
        using (var cmd = Komut(c, """
            INSERT INTO CaseResults(UserId,VakaAdi,KazanilanPuan,BasariliMi,Tarih,VakaId)
            VALUES(@u,@a,@p,@b,@t,@v)
            """, tx, ("@u", AktifKullaniciId), ("@a", vaka.Ad), ("@p", fark), ("@b", basari ? 1 : 0),
            ("@t", DateTime.Now.ToString("dd.MM.yyyy HH:mm")), ("@v", vaka.Id))) cmd.ExecuteNonQuery();
        tx.Commit();
        ToplamPuan = yeniPuan; AcikSeviye = yeniSeviye;
        return new(basari, ham, fark, tekrar, yeniSeviye > oncekiSeviye);
    }

    public static List<GecmisSonuc> Gecmis()
    {
        using var c = Ac();
        using var cmd = Komut(c, "SELECT VakaAdi,KazanilanPuan,BasariliMi,Tarih FROM CaseResults WHERE UserId=@u ORDER BY Id",
            null, ("@u", AktifKullaniciId));
        using var r = cmd.ExecuteReader();
        var liste = new List<GecmisSonuc>();
        while (r.Read()) liste.Add(new(r.GetString(0), r.GetInt32(1), r.GetInt32(2) == 1, r.GetString(3)));
        return liste;
    }

    public static string[] KariyerDosyalariSec(IEnumerable<string> adaylar, int adet)
    {
        if (AktifKullaniciId == 0) throw new InvalidOperationException("Oturum açılmadı.");
        using var c = Ac();
        using var tx = c.BeginTransaction();

        using (var tablo = Komut(c, """
            CREATE TABLE IF NOT EXISTS CareerOffers (
                UserId INTEGER NOT NULL,
                VakaId TEXT NOT NULL,
                SonGosterim INTEGER NOT NULL,
                PRIMARY KEY(UserId, VakaId)
            );
            """, tx))
            tablo.ExecuteNonQuery();

        var liste = new List<(string Id, long Son, bool Cozuldu)>();
        foreach (string id in adaylar.Distinct())
        {
            using var cmd = Komut(c, """
                SELECT COALESCE((SELECT SonGosterim FROM CareerOffers
                    WHERE UserId=@u AND VakaId=@v), 0),
                    EXISTS(SELECT 1 FROM CaseResults
                    WHERE UserId=@u AND VakaId=@v AND BasariliMi=1);
                """, tx, ("@u", AktifKullaniciId), ("@v", id));
            using var r = cmd.ExecuteReader();
            if (r.Read()) liste.Add((id, r.GetInt64(0), r.GetInt64(1) != 0));
        }

        long sonOturum = liste.Count == 0 ? 0 : liste.Max(x => x.Son);
        var secilenler = liste
            .OrderBy(x => x.Son != 0 && x.Son == sonOturum)
            .ThenBy(x => x.Cozuldu)
            .ThenBy(x => x.Son)
            .ThenBy(x => Random.Shared.Next())
            .Take(adet).Select(x => x.Id).ToArray();

        long simdi = DateTime.UtcNow.Ticks;
        foreach (string id in secilenler)
        {
            using var cmd = Komut(c, """
                INSERT INTO CareerOffers(UserId,VakaId,SonGosterim)
                VALUES(@u,@v,@t)
                ON CONFLICT(UserId,VakaId) DO UPDATE SET SonGosterim=@t;
                """, tx, ("@u", AktifKullaniciId), ("@v", id), ("@t", simdi));
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
        return secilenler;
    }

    private static void CanliHaberTablosu(SQLiteConnection c)
    {
        using var cmd = Komut(c, """
            CREATE TABLE IF NOT EXISTS LiveNews (
                Url TEXT PRIMARY KEY,
                HaberJson TEXT NOT NULL,
                KayitTarihi TEXT NOT NULL
            );
            """);
        cmd.ExecuteNonQuery();
    }

    public static void CanliHaberleriKaydet(IEnumerable<HaberModel> haberler)
    {
        using var c = Ac();
        CanliHaberTablosu(c);
        using var tx = c.BeginTransaction();
        foreach (var haber in haberler)
        {
            using var cmd = Komut(c, """
                INSERT INTO LiveNews(Url,HaberJson,KayitTarihi)
                VALUES(@u,@j,@t)
                ON CONFLICT(Url) DO UPDATE SET
                    HaberJson=@j, KayitTarihi=@t;
                """, tx, ("@u", haber.Url),
                ("@j", JsonSerializer.Serialize(haber)),
                ("@t", DateTime.UtcNow.ToString("O")));
            cmd.ExecuteNonQuery();
        }
        using (var temizle = Komut(c, """
            DELETE FROM LiveNews WHERE Url NOT IN
                (SELECT Url FROM LiveNews ORDER BY KayitTarihi DESC LIMIT 300);
            """, tx)) temizle.ExecuteNonQuery();
        tx.Commit();
    }

    public static List<HaberModel> KayitliCanliHaberler()
    {
        using var c = Ac();
        CanliHaberTablosu(c);
        using var cmd = Komut(c, "SELECT HaberJson FROM LiveNews ORDER BY KayitTarihi DESC");
        using var r = cmd.ExecuteReader();
        var liste = new List<HaberModel>();
        while (r.Read())
        {
            var h = JsonSerializer.Deserialize<HaberModel>(r.GetString(0));
            if (h != null) liste.Add(h);
        }
        return liste;
    }
}