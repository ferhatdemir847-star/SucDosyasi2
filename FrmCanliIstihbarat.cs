
using System.Diagnostics;
using System.Globalization;

namespace SucDosyasi;

public class FrmCanliIstihbarat : Form
{
    private readonly ListBox haberler;
    private readonly ComboBox seviyeler;
    private readonly Label durum, profil;
    private readonly Button yenile;
    private readonly TextBox detay;
    private List<HaberModel> tumHaberler = new();
    private readonly CancellationTokenSource iptal = new();
    private bool kapanis, kayitli;
    private int rssGelen;
    private sealed record ArsivSatiri(string Id, string Ad, int Seviye)
    {
        public override string ToString() => $"[ARŞİV • Level {Seviye}] {Ad}";
    }

    public FrmCanliIstihbarat(bool offline = false, int baslangicSeviyesi = 0)
    {
        Tema.FormKur(this, "Suç Dosyası — Canlı İstihbarat", 1000, 680);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimumSize = new Size(780, 530);
        AutoScroll = false;

        var govde = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 2,
            RowCount = 7,
            BackColor = Tema.Zemin
        };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        govde.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        govde.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        govde.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        govde.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        govde.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
        govde.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        govde.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        var baslik = Tema.Etiket("CANLI GERÇEK HABER DOSYALARI", 0, 0, 900, 40, true);
        baslik.Dock = DockStyle.Fill;

        profil = Tema.Etiket("", 0, 0, 900, 32, true);
        profil.Dock = DockStyle.Fill;
        ProfilYenile();

        seviyeler = Tema.Secim(0, 0, 250);
        seviyeler.Items.Add("Tüm haber kategorileri");
        for (int i = 1; i <= Veritabani.AcikSeviye; i++)
            seviyeler.Items.Add("Level " + i);
        seviyeler.SelectedIndex = Math.Clamp(
            baslangicSeviyesi == 0 ? Veritabani.AcikSeviye : baslangicSeviyesi,
            1, seviyeler.Items.Count - 1);
        seviyeler.Dock = DockStyle.Fill;
        yenile = Tema.Buton("HABERLERİ YENİLE", 0, 0, 250, 36);
        yenile.Dock = DockStyle.Fill;
        durum = Tema.Etiket("Haber kaynakları hazırlanıyor...", 0, 0, 920, 50);
        durum.Dock = DockStyle.Fill;

        haberler = Tema.Liste(0, 0, 940, 225);
        haberler.Dock = DockStyle.Fill;
        detay = Tema.Kutu(0, 0, 940, 155, true);
        detay.ReadOnly = true;
        detay.Dock = DockStyle.Fill;

        var kaynak = Tema.Buton("SEÇİLİ DOSYAYI AÇ", 0, 0, 450, 42);
        kaynak.Dock = DockStyle.Fill;
        var arsiv = Tema.Buton("GERÇEK VAKA ARŞİVİ", 0, 0, 470, 42, false);
        arsiv.Dock = DockStyle.Fill;
        govde.Controls.Add(baslik, 0, 0); govde.SetColumnSpan(baslik, 2);
        govde.Controls.Add(profil, 0, 1); govde.SetColumnSpan(profil, 2);
        govde.Controls.Add(seviyeler, 0, 2); govde.Controls.Add(yenile, 1, 2);
        govde.Controls.Add(durum, 0, 3); govde.SetColumnSpan(durum, 2);
        govde.Controls.Add(haberler, 0, 4); govde.SetColumnSpan(haberler, 2);
        govde.Controls.Add(detay, 0, 5); govde.SetColumnSpan(detay, 2);
        govde.Controls.Add(kaynak, 0, 6); govde.Controls.Add(arsiv, 1, 6);
        Controls.Add(govde);

        yenile.Click += async (s, e) => await HaberYukle();
        seviyeler.SelectedIndexChanged += (s, e) => Filtrele();
        haberler.SelectedIndexChanged += (s, e) => DetayGoster();
        kaynak.Click += (s, e) => KaynakAc();
        haberler.DoubleClick += (s, e) => KaynakAc();
        arsiv.Click += (s, e) =>
        {
            using var form = new FrmGercekVakalar();
            form.ShowDialog(this);
            ProfilYenile();
        };
        FormClosed += (s, e) => { kapanis = true; iptal.Cancel(); };
        Shown += async (s, e) =>
        {
            if (!offline) await HaberYukle();
            else KayitliHaberleriAc();
        };
    }

    private async Task HaberYukle()
    {
        yenile.Enabled = false;
        rssGelen = 0;
        durum.Text = "Güncel haber kaynakları taranıyor...";
        try
        {
            var gelenler = await HaberServisi.HaberleriGetirAsync(iptal.Token);
            if (kapanis) return;
            // Yalnızca bu oyunun şiddet içermeyen suç kategorilerine
            // ilişkin başlıkları göster ve yerel önbelleğe kaydet.
            rssGelen = gelenler.Count;
            tumHaberler = gelenler.Where(h => HaberSeviyesi(h) > 0).ToList();
            if (tumHaberler.Count == 0)
            {
                KayitliHaberleriAc();
                return;
            }
            kayitli = false;
            Veritabani.CanliHaberleriKaydet(tumHaberler);
            Filtrele();
        }
        catch (OperationCanceledException)
        {
            if (!kapanis) KayitliHaberleriAc();
        }
        catch (Exception ex)
        {
            if (!kapanis)
            {
                KayitliHaberleriAc();
                durum.Text += " | " + ex.Message;
            }
        }
        finally { if (!kapanis) yenile.Enabled = true; }
    }

    private void KayitliHaberleriAc()
    {
        kayitli = true;
        try { tumHaberler = Veritabani.KayitliCanliHaberler(); }
        catch (Exception ex) { tumHaberler = new(); Tema.Hata(ex); }
        Filtrele();
    }

    private static int HaberSeviyesi(HaberModel haber)
    {
        string metin = haber.Baslik.ToLower(CultureInfo.GetCultureInfo("tr-TR"));
        string[] haric = {"katliam","silahlı","cinayet","saldırı","terör","patlama",
            "yaralandı","öldürüldü","öldü","savaş","silah"};
        if (haric.Any(k => metin.Contains(k))) return 0;
        string[] ileri = { "yolsuz", "kara para", "casusluk", "mali suç", "vergi kaçak", "rüşvet", "suç geliri", "aklama", "usulsüzlük", "ihaleye fesat" };
        string[] orta = { "dolandır", "sahte", "kaçakç", "zimmet", "vurgun", "siber suç", "kaçak ürün", "taklit ürün", "kaçak tütün", "kaçak sigara" };
        string[] basit = { "hırsız", "çalın", "çalıntı", "tarihî eser", "tarihi eser", "soyuldu", "soygun", "gasp", "yankesic", "kapkaç" };
        if (ileri.Any(k => metin.Contains(k))) return 3;
        if (orta.Any(k => metin.Contains(k))) return 2;
        if (basit.Any(k => metin.Contains(k))) return 1;
        return 0;
    }

    private void ProfilYenile()
    {
        profil.Text = $"SENİN SEVİYEN: LEVEL {Veritabani.AcikSeviye}  |  " +
            $"{Veritabani.ToplamPuan} XP  |  " +
            Veritabani.RutbeGetir(Veritabani.ToplamPuan);
    }

    private void Filtrele()
    {
        int seviye = seviyeler.SelectedIndex;
        if (seviye < 0) return;
        var liste = tumHaberler.Where(h => HaberSeviyesi(h) > 0 &&
                (seviye == 0 || HaberSeviyesi(h) == seviye))
            .OrderByDescending(h => h.Tarih).ToArray();
        haberler.Items.Clear();
        haberler.Items.AddRange(liste.Cast<object>().ToArray());
        detay.Clear();
        string mod = kayitli ? "Kayıtlı haberler (güncel olmayabilir)" : "Canlı RSS";
        string kapsam = seviye == 0 ? "Tüm kategoriler" : $"Level {seviye}";
        if (liste.Length == 0)
        {
            var arsivler = FrmGercekVakalar.ArsivDosyalari(seviye);
            haberler.Items.AddRange(arsivler.Select(v =>
                (object)new ArsivSatiri(v.Id, v.Ad, v.Seviye)).ToArray());
            durum.Text = $"{kapsam} | RSS: {rssGelen} başlık; uygun haber yok. " +
                $"{arsivler.Length} gerçek arşiv dosyası gösteriliyor (canlı haber değil).";
        }
        else
        {
            durum.Text = $"{kapsam} | {mod}: {liste.Length} haber. " +
                $"RSS: {rssGelen} başlık tarandı. Bunlar kaynak incelemesidir.";
        }
        if (haberler.Items.Count > 0) haberler.SelectedIndex = 0;
    }

    private void DetayGoster()
    {
        if (haberler.SelectedItem is ArsivSatiri a)
        {
            detay.Text = $"ARŞİV DOSYASI: {a.Ad}\r\nLEVEL {a.Seviye}\r\n\r\n" +
                "Bu kayıt önceden hazırlanmış gerçek olay arşivindendir, güncel haber değildir. " +
                "Seçili dosyayı açarak kaynakları ve soruları inceleyebilirsin.";
            return;
        }
        if (haberler.SelectedItem is not HaberModel haber) return;
        detay.Text =
            $"HABER: {haber.Baslik}\r\n\r\n" +
            $"KAYNAK: {haber.Kaynak}\r\nKATEGORİ: {haber.Kategori}\r\nTARİH: {haber.Tarih}\r\n\r\n" +
            "Ayrıntılar için orijinal haberi aç. Haber başlığı tek başına delil veya kesinleşmiş mahkeme kararı değildir.";
    }

    private void KaynakAc()
    {
        if (haberler.SelectedItem is ArsivSatiri a)
        {
            try
            {
                using var f = new FrmGercekVakalar(new[] { a.Id }, false);
                f.ShowDialog(this);
                ProfilYenile();
            }
            catch (Exception ex) { Tema.Hata(ex); }
            return;
        }
        if (haberler.SelectedItem is not HaberModel haber)
        {
            MessageBox.Show("Önce bir haber seç.");
            return;
        }
        if (!Uri.TryCreate(haber.Url, UriKind.Absolute, out var uri)
            || uri.Scheme != "https"
            || !(uri.Host == "trthaber.com" || uri.Host.EndsWith(".trthaber.com", StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Geçerli TRT Haber bağlantısı değil.");
            return;
        }
        try { Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true }); }
        catch (Exception ex) { Tema.Hata(ex); }
    }
}



