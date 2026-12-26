using System.Security.Cryptography;
using System.Text;

namespace SucDosyasi;

public static class VakaUretici
{
    private sealed record Tema(string Ad, string Mekan, string Nesne, string Olay);
    private static readonly Tema[] Teknoloji =
    {
        new("Kayıp Prototip", "Kurgusal araştırma merkezi", "prototip çizimi", "kurum arşivinden izinsiz çıkarıldı"),
        new("Sanal Arşiv", "Kurgusal teknoloji laboratuvarı", "araştırma dosyası", "yetkisiz olarak değiştirildi"),
        new("Silinen Tasarım", "Kurgusal tasarım stüdyosu", "tasarım kaydı", "arşivden kayboldu")
    };
    private static readonly Tema[] Ekonomi =
    {
        new("Sahte Fatura", "Kurgusal ticaret kooperatifi", "ödeme onay kaydı", "yetkisiz olarak değiştirildi"),
        new("Kayıp Sözleşme", "Kurgusal lojistik şirketi", "sözleşme dosyası", "arşivden kayboldu"),
        new("Gölge Hesap", "Kurgusal muhasebe birimi", "hesap özeti", "izinsiz değiştirildi")
    };
    private static readonly Tema[] Kultur =
    {
        new("Kayıp Tablo", "Kurgusal sanat galerisi", "envanterdeki tablo", "koleksiyondan kayboldu"),
        new("Arşivdeki Boşluk", "Kurgusal kütüphane", "nadir eser", "izinsiz çıkarıldı"),
        new("Sahte Sertifika", "Kurgusal sergi salonu", "eser özgünlük belgesi", "yetkisiz olarak değiştirildi")
    };
    private static readonly string[] Kodlar = { "Kuzgun", "Poyraz", "Atlas", "Çınar", "Mercan", "Gece", "Gölge", "Kırlangıç" };
    private static readonly string[] Roller = { "Arşiv sorumlusu", "Envanter görevlisi", "Denetçi", "Teknik görevli", "Araştırmacı", "Danışman" };

    public static VakaModel[] KariyerVakalar() => new[]
    {
        Kariyer(1, "Kayıp Elmas", "Kurgusal Şehir Müzesi'nde Kraliyet Elması kayboldu.",
            new[]{"Bekçi Kemal","Küratör Selin","Temizlikçi Murat"}, 1,
            "Bağımsız görüntü incelemesi Selin'in elması vitrinden alıp kendisine ait çantaya koyduğunu doğruladı."),
        Kariyer(2, "Gece Yarısı Cinayeti", "Tamamen kurgusal bir malikanede bir ölüm araştırılıyor. İnceleme ölümün kasıtlı olduğunu doğruladı.",
            new[]{"Ortağı Tarık","Asistanı Melis","Aşçı Rüstem","Konuk Ece"}, 1,
            "Bağımsız adli inceleme, birden fazla doğrulanmış kaydı karşılaştırarak Melis'in ölümden sorumlu olduğunu kesinleştirdi."),
        Kariyer(3, "Gizli Dosya 47", "Kurgusal bir araştırma merkezinin gizli belgesi izinsiz dışarı aktarıldı.",
            new[]{"Analist Kerem","Sistem Yöneticisi Bora","Ajan Defne","Denetçi Deniz","Uzman Ada"}, 1,
            "Bağımsız denetim ve doğrulanmış işlem imzası, yetkisiz belge aktarımının Bora tarafından yapıldığını kanıtlıyor.")
    };

    private static VakaModel Kariyer(int seviye, string ad, string ozet, string[] kisi, int suclu, string kesinDelil)
    {
        var rnd = new Random(5432 + seviye);
        return Kur("kariyer-" + seviye, ad, seviye, true, ozet, kisi, suclu, kesinDelil, rnd, null);
    }

    public static VakaModel Uret(int seviye, HaberModel? haber = null)
    {
        seviye = Math.Clamp(seviye, 1, 3);
        string id = haber == null ? "rastgele-" + Guid.NewGuid().ToString("N")
            : "rss-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(haber.Url + "|" + seviye)));
        var rnd = new Random();
        string kategori = haber?.Kategori ?? new[] { "Teknoloji", "Ekonomi", "Kültür ve sanat" }[rnd.Next(3)];
        // Sadece genel tema seçilir; gerçek haber kişileri, yerleri ve iddiaları oyun kurgusuna girmez.
        Tema[] grup = kategori switch { "Ekonomi" => Ekonomi, "Kültür ve sanat" => Kultur, _ => Teknoloji };
        if (haber != null)
        {
            // Başlıktaki genel konu kelimeleri temayı çeşitlendirir; başlık senaryoya kopyalanmaz.
            string b = haber.Baslik.ToLowerInvariant();
            if (b.Contains("müze") || b.Contains("sergi") || b.Contains("sanat")) grup = Kultur;
            else if (b.Contains("ödeme") || b.Contains("banka") || b.Contains("finans")) grup = Ekonomi;
            else if (b.Contains("veri") || b.Contains("yazılım") || b.Contains("dijital")) grup = Teknoloji;
        }
        Tema tema = grup[rnd.Next(grup.Length)];
        string[] kod = Karistir(Kodlar, rnd).Take(seviye + 2).ToArray();
        string[] rol = Karistir(Roller, rnd);
        string[] kisiler = kod.Select((k,i) => $"{rol[i]} {k}").ToArray();
        int suclu = rnd.Next(kisiler.Length);
        string ad = tema.Ad + " #" + id.Substring(id.Length - 6).ToUpperInvariant();
        string ozet = $"{tema.Mekan}: {tema.Nesne} {tema.Olay}. Birim çalışanlarının ifadelerini bağımsız kayıtlarla karşılaştırın.";
        string kesin = $"Bağımsız denetim raporu, {tema.Nesne} üzerindeki yetkisiz işlemin {kisiler[suclu]} tarafından gerçekleştirildiğini doğrulayan iki ayrı kayıt içeriyor.";
        return Kur(id, ad, seviye, false, ozet, kisiler, suclu, kesin, rnd, haber);
    }

    private static VakaModel Kur(string id, string ad, int seviye, bool kariyer, string ozet,
        string[] kisi, int suclu, string kesinDelil, Random rnd, HaberModel? haber)
    {
        string[] yerler = { "toplantı salonu", "dinlenme alanı", "danışma masası", "personel odası", "okuma salonu" };
        yerler = Karistir(yerler, rnd);
        var supheliler = kisi.Select((k, i) => new SupheliModel(k, $"İnceleme sırasında {yerler[i]} konumundaydım; olayla ilgim yok.")).ToArray();
        var metinler = new List<(string Metin, bool Kesin)>();
        for (int i=0; i<kisi.Length; i++)
            metinler.Add((i == suclu
                ? $"Bağımsız konum kaydı: {kisi[i]}, ifade verdiği {yerler[i]} konumunda değil, inceleme konusu alandaydı."
                : $"Bağımsız konum kaydı: {kisi[i]} için {yerler[i]} ifadesi doğrulandı.", false));
        // Kesin kanıt kodu doğrudan kişi adı içermez; eşleştirme delili ayrıca okunur.
        string[] turler = { "kişisel doğrulama kodu", "inceleme referansı", "onay kimliği" };
        string tur = turler[rnd.Next(turler.Length)];
        var kodlar = Enumerable.Range(100, 900).OrderBy(_ => rnd.Next()).Take(kisi.Length)
            .Select(n => $"K-{n}").ToArray();
        metinler.Add(("Doğrulanmış kayıt eşleştirme listesi (" + tur + "): " +
            string.Join("; ", Karistir(kisi.Select((k,i) => $"{kodlar[i]} = {k}"), rnd)), false));
        metinler.Add(($"Bağımsız adli/kurumsal inceleme: olayın sorumlusuna ait {tur} {kodlar[suclu]} olarak kesin doğrulandı; kimlik eşleştirme listesini inceleyin.", true));
        if (seviye >= 2) metinler.Add(("Ön incelemede ortak alanda bulunan bir iz herhangi bir kişiye kesin olarak bağlanamadı.", false));
        if (seviye >= 3) metinler.Add(("İlk tanık anlatımı tutarsız; bağımsız kayıtlarla doğrulanmadığı için tek başına kanıt sayılmaz.", false));

        var karisik = Karistir(metinler, rnd);
        var deliller = karisik.Select((d, i) => new DelilModel($"D{i+1}", d.Metin)).ToArray();
        string dogruDelil = deliller[Array.FindIndex(karisik, d => d.Kesin)].Kod;
        string[] celiskiler = kisi.Select(k => $"{k}: konum ifadesi ile bağımsız kayıt çelişiyor.").ToArray();
        string dogruCeliski = celiskiler[suclu];
        return new(id, ad, seviye, kariyer, ozet, Karistir(supheliler,rnd), deliller,
            Karistir(celiskiler,rnd), kisi[suclu], dogruDelil, dogruCeliski,
            "Söylentilere değil, bağımsız doğrulamalara odaklan. İfadesiyle kayıtları uyuşmayan kişiyi araştır.",
            $"{dogruCeliski} {kesinDelil}", haber);
    }

    private static T[] Karistir<T>(IEnumerable<T> kaynak, Random rnd)
    {
        T[] a = kaynak.ToArray();
        for (int i=a.Length-1; i>0; i--) { int j=rnd.Next(i+1); (a[i],a[j])=(a[j],a[i]); }
        return a;
    }
}
