
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace SucDosyasi;

public static class HaberServisi
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(12) };
    private static readonly (string Url, string Kategori)[] Akislar =
    {
        ("https://www.trthaber.com/manset_articles.rss", "Manşet"),
        ("https://www.trthaber.com/sondakika_articles.rss", "Son dakika"),
        ("https://www.trthaber.com/guncel_articles.rss", "Güncel"),
        ("https://www.trthaber.com/dosya_haber_articles.rss", "Dosya haber"),
        ("https://www.trthaber.com/gundem_articles.rss", "Gündem"),
        ("https://www.trthaber.com/turkiye_articles.rss", "Türkiye"),
        ("https://www.trthaber.com/dunya_articles.rss", "Dünya"),
        ("https://www.trthaber.com/bilim_teknoloji_articles.rss", "Teknoloji"),
        ("https://www.trthaber.com/ekonomi_articles.rss", "Ekonomi"),
        ("https://www.trthaber.com/kultur_sanat_articles.rss", "Kültür ve sanat")
    };

    public static async Task<List<HaberModel>> HaberleriGetirAsync(CancellationToken token)
    {
        var gorevler = Akislar.Select(a => OkuAsync(a.Url, a.Kategori, token));
        var cevaplar = await Task.WhenAll(gorevler);
        return cevaplar.SelectMany(a => a).DistinctBy(a => a.Url).ToList();
    }

    private static async Task<List<HaberModel>> OkuAsync(string adres, string kategori, CancellationToken token)
    {
        try
        {
            // XML boyutu sınırlı; harici XML varlıkları ve DTD kapalı.
            using var cevap = await Http.GetAsync(adres, HttpCompletionOption.ResponseHeadersRead, token);
            cevap.EnsureSuccessStatusCode();
            using var sure = CancellationTokenSource.CreateLinkedTokenSource(token);
            sure.CancelAfter(TimeSpan.FromSeconds(12));
            using var akis = await cevap.Content.ReadAsStreamAsync(sure.Token);
            using var bellek = new MemoryStream();
            byte[] tampon = new byte[8192];
            int n;
            while ((n = await akis.ReadAsync(tampon.AsMemory(), sure.Token)) > 0)
            {
                if (bellek.Length + n > 2_000_000) throw new InvalidDataException("RSS çok büyük.");
                bellek.Write(tampon, 0, n);
            }
            bellek.Position = 0;
            using var okuyucu = XmlReader.Create(bellek, new XmlReaderSettings
            { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 2_000_000 });
            var xml = XDocument.Load(okuyucu);
            return Ayikla(xml, kategori);
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is IOException || ex is XmlException || ex is InvalidDataException || ex is OperationCanceledException)
        {
            token.ThrowIfCancellationRequested();
            return new();
        }
    }

    public static List<HaberModel> Ayikla(XDocument xml, string kategori)
    {
        var liste = new List<HaberModel>();
        foreach (var item in xml.Descendants().Where(x => x.Name.LocalName == "item"))
        {
            string Al(string ad) => item.Elements().FirstOrDefault(e => e.Name.LocalName == ad)?.Value.Trim() ?? "";
            string baslik = Al("title"), link = Al("link");
            if (baslik.Length == 0 || baslik.Length > 500 ||
                !Uri.TryCreate(link, UriKind.Absolute, out var uri) || (uri.Scheme != "https" && uri.Scheme != "http") ||
                !(uri.Host == "trthaber.com" || uri.Host.EndsWith(".trthaber.com", StringComparison.OrdinalIgnoreCase)))
                continue;
            string tarih = DateTimeOffset.TryParse(Al("pubDate"), CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces, out var dt) ? dt.ToString("O") : "";
            if (tarih != "" && dt < DateTimeOffset.UtcNow.AddDays(-30)) continue;
            liste.Add(new(baslik, new UriBuilder(uri) { Scheme = "https", Port = -1, Query = "", Fragment = "" }.Uri.AbsoluteUri, kategori, "TRT Haber", tarih));
            if (liste.Count == 60) break;
        }
        return liste;
    }
}



