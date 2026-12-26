namespace SucDosyasi;

public sealed record HaberModel(string Baslik, string Url, string Kategori, string Kaynak, string Tarih)
{
    public override string ToString() => $"[{Kategori}] {Baslik}";
}

public sealed record SupheliModel(string Kod, string Ifade);
public sealed record DelilModel(string Kod, string Metin)
{
    public override string ToString() => $"{Kod}: {Metin}";
}

public sealed record VakaModel(
    string Id, string Ad, int Seviye, bool Kariyer,
    string Ozet, SupheliModel[] Supheliler, DelilModel[] Deliller,
    string[] Celiskiler, string DogruSupheli, string DogruDelil,
    string DogruCeliski, string Ipucu, string Cozum,
    HaberModel? Haber = null)
{
    public override string ToString() => $"Level {Seviye} • {Ad}";
}

public sealed record KararSonucu(bool Basarili, int HamPuan, int EklenenPuan, bool Tekrar, bool SeviyeAcildi);
public sealed record GecmisSonuc(string VakaAdi, int Puan, bool Basarili, string Tarih);
