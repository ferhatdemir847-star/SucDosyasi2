using System.Text.Json;
using System.Xml.Linq;

namespace SucDosyasi;

// Test modu gerçek kullanıcı veritabanına dokunmaz ve internet gerektirmez.
internal static class OzTest
{
    public static void Calistir()
    {
        void Bekle(bool kosul, string ad)
        { if(!kosul)throw new InvalidOperationException("Test başarısız: "+ad); }

        var hash=SifreGuvenligi.Ozetle("Dedektif-Test-123!");
        Bekle(hash!="Dedektif-Test-123!","Şifre düz metin değil");
        Bekle(SifreGuvenligi.Dogrula("Dedektif-Test-123!",hash),"Doğru şifre");
        Bekle(!SifreGuvenligi.Dogrula("yanlis",hash),"Yanlış şifre");
        Bekle(hash!=SifreGuvenligi.Ozetle("Dedektif-Test-123!"),"Rastgele salt");

        var xml=XDocument.Parse("""
            <rss><channel>
              <item><title>Örnek teknoloji haberi</title><link>https://www.trthaber.com/haber/ornek.html</link></item>
              <item><title>Geçersiz adres</title><link>https://example.com/</link></item>
            </channel></rss>
            """);
        var haberler=HaberServisi.Ayikla(xml,"Teknoloji");
        Bekle(haberler.Count==1,"RSS XML ve kaynak filtreleme");
        Bekle(VakaUretici.Uret(1,haberler[0]).Id==VakaUretici.Uret(1,haberler[0]).Id,"RSS vaka kimliği sabit");
        Bekle(VakaUretici.Uret(1).Id!=VakaUretici.Uret(1).Id,"Çevrimdışı kimlikler benzersiz");

        var vakalar=VakaUretici.KariyerVakalar().ToList();
        for(int level=1;level<=3;level++)
            for(int i=0;i<30;i++)vakalar.Add(VakaUretici.Uret(level));
        foreach(var v in vakalar)
        {
            Bekle(v.Supheliler.Length==v.Seviye+2,"Seviyeye göre şüpheli sayısı");
            Bekle(v.Supheliler.Count(s=>s.Kod==v.DogruSupheli)==1,"Tek doğru şüpheli");
            Bekle(v.Deliller.Count(d=>d.Kod==v.DogruDelil)==1,"Tek kritik delil");
            Bekle(v.Celiskiler.Count(c=>c==v.DogruCeliski)==1,"Tek doğru çelişki");
            var k=JsonSerializer.Deserialize<VakaModel>(JsonSerializer.Serialize(v));
            Bekle(k?.DogruSupheli==v.DogruSupheli && k?.DogruDelil==v.DogruDelil,"SQLite JSON turu");
        }
    }
}
