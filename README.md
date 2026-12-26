# Suç Dosyası 2.0 — Kayıp Gerçek / Canlı İstihbarat

C# Windows Forms, .NET 8, SQLite. Tamamen kurgusal bir dedektif oyunu; mantıksal çıkarım ve delil değerlendirme becerisini geliştirmeyi amaçlar.

## Kurulum (Windows / Visual Studio)

1. ZIP'i bir klasöre çıkarın. ÖNEMLİ: eski projenizi silmeyin; bu sürümü ayrı klasörde deneyin.
2. Visual Studio 2022 veya daha yeni bir sürümde **.NET desktop development / .NET masaüstü geliştirme** iş yükü ve .NET 8 SDK yüklü olmalı.
3. Çıkardığınız klasördeki `SucDosyasi.csproj` dosyasını Visual Studio ile açın (File > Open > Project/Solution).
4. NuGet paketlerinin otomatik geri yüklenmesini bekleyin. Gerekirse Solution Explorer'da projeye sağ tıklayıp Restore NuGet Packages, ardından Build > Rebuild Solution seçin.
5. F5. İlk açılışta veritabanı otomatik oluşturulur. Önce yeni bir kullanıcı kaydedin, sonra giriş yapın.

Proje dosyası paket sürümlerini zaten içerir. Otomatik restore çalışmazsa Tools > NuGet Package Manager > Package Manager Console üzerinden:

```powershell
Install-Package System.Data.SQLite -Version 2.0.5
Install-Package WinForms.DataVisualization -Version 1.10.2
```

Bu sürüm modern System.Data.SQLite 2.x paketini seçer. Eski System.Data.SQLite.Core / başka Chart paketlerini yeni projeye ayrıca eklemeyin (çakışabilir). 64 bit Windows hedeflenir. Eski proje 32 bit veya farklı .NET sürümündeyse yeni .csproj ile ayrı başlamak daha güvenlidir.

Alternatif, Visual Studio Developer PowerShell:
```powershell
dotnet restore
dotnet build
dotnet run
dotnet run -- --test
```

Son komut uygulamanın ayrı öz test modunu açar (internet ya da veritabanı gerekmez). Test başarı mesajını bekleyin.

### Eski projeye elle aktarım

Klasördeki tüm .cs dosyaları tam sınıf kodlarıdır. Tasarım kodla oluşturulur; Designer'a bileşen eklemek gerekmez. Yeni bir klasörde hazır .csproj'yi açmanız önerilir. Mevcut projeye taşıyacaksanız aynı sınıfların eski kopyalarını ve ilgili eski Designer.cs dosyalarının proje derlemesine dahil edilmesini kaldırın; eski Form1 kullanılmıyor. Namespace SucDosyasi olmalı. Eski Program.cs ile yeni Program.cs aynı anda kalmamalı. Önce yedek alın.

## Oyun

- Kariyer: Kayıp Elmas, Gece Yarısı Cinayeti, Gizli Dosya 47. Başarılı kariyer görevi sonraki seviyeyi açar.
- Canlı istihbarat: TRT Haber'in ekonomi, teknoloji, kültür-sanat RSS kaynaklarından başlık, bağlantı, tarih ve kategori alınır. Kullanıcı haber seçip vaka oluşturur. Kurgusal senaryo genel kategoriden ve konu kelimelerinden ilham alır; gerçek haberin suç çözümü değildir.
- Rastgele vaka: internet olmadan, dokuz tema ve değişken rol/kod/delil kombinasyonlarıyla yeni vakalar üretilir. RSS akışları boş veya erişilemezse çevrimdışı vaka otomatik arşive eklenir.
- Arşiv: üretilen vakalar JSON olarak SQLite'da saklanır. Aynı haber + seviye yeniden seçilirse kayıtlı dosya açılır. Arşiv ortak vaka havuzudur; kullanıcıların sonuçları ayrıdır.
- Zorluk: 3/4/5 şüpheli, artan deliller ve yanıltıcı zayıf deliller. İfadeleri konum kayıtlarıyla ve kişisel doğrulama kodlarını kayıt listesiyle karşılaştırın.
- Puan: doğru kişi VE kritik kanıt = başarı (500+100), doğru çelişki +50, ipucu -50. Yanlış kişi -200, doğru kişi fakat yanlış kesin kanıt 0 (ipucu düşebilir). Toplam XP sıfırın altına inmez. Bir kez başarıyla çözülmüş vaka daha sonra puan değiştirmez. Farklı yeni vakalar XP kazandırabilir. Dinamik vaka kariyer seviyesini açmaz.
- Sonuç: TXT raporu ve veritabanı geçmişi. Chart son 20 oyunun hesaba işlenen XP değişimini gösterir.
- Menü: vaka seçimi, canlı istihbarat, grafikler, oturumu kapatma.

## Veritabanı

Konum: `%LOCALAPPDATA%\SucDosyasi2\suc_dosyasi.db` (Windows adres çubuğuna yazabilirsiniz).
Users, CaseResults ve DynamicCases tabloları. Şifreler salt + PBKDF2-SHA256 (600.000 tur) olarak tutulur. SQL parametreleri kullanılır. Puan/seviye ve sonuç kaydı tek transaction içinde güncellenir.

**Eski hesapları taşımak isterseniz:** Uygulamaların ikisini de kapatın. Eski `suc_dosyasi.db` ve varsa SQLite yan dosyalarını güvenli olarak yedekleyin. Eski DB eksiksiz ve kapalı iken bir kopyasını yeni DB konumuna (yeni uygulamayı ilk kez çalıştırmadan) koyun. Bu proje eski Users ve CaseResults şemasına eksik kolonları ekler, eski düz şifreleri bir defa özetler, sabit vaka kimliklerini eski sonuçlara bağlar. Eski klasördeki asıl dosyayı değiştirmez. Eski yedekte açık şifreler bulunabileceğinden paylaşmayın, GitHub'a yüklemeyin. Var olan yeni DB'nin üzerine yazmayın; önce yedekleyin. Başka bir şema/DB adı varsa otomatik aktarım garanti edilmez.

## Sınıf dosyaları

- Program.cs: uygulama başlangıcı
- Veritabani.cs: SQLite, kayıt/giriş, oturum, vaka kaydı, puan, seviye, geçmiş
- SifreGuvenligi.cs: PBKDF2 ve güvenli doğrulama
- VakaModel.cs: vaka, şüpheli, delil, haber ve sonuç veri modelleri
- VakaUretici.cs: kariyer ve dinamik kurgular
- HaberServisi.cs: asenkron RSS, zaman aşımı, XML ayrıştırma, kaynak filtresi
- Tema.cs: koyu polisiye tema ve ortak bileşenler
- FrmLogin.cs, FrmRegister.cs, FrmMain.cs, FrmCases.cs, FrmInvestigation.cs, FrmResult.cs, FrmStatistics.cs: orijinal yedi form
- FrmCanliIstihbarat.cs: sekizinci form, RSS/çevrimdışı vaka ve arşiv
- GlobalUsings.cs: ortak using tanımları
- OzTest.cs: isteğe bağlı mantık testleri

## Teslimden önce test edin

- [ ] F5 ile başlangıç, kayıt, yanlış/doğru giriş, aynı kod adının reddi
- [ ] Level 1'de doğru şüpheli + doğru delil ile Level 2'nin açılması
- [ ] Yanlış kararla yeni seviyenin açılmaması
- [ ] İpucu ve çelişki bonusu; aynı çözülmüş vakayı tekrar oynayınca XP değişmemesi
- [ ] RSS yenile, haber seç, vaka üret, aynı haberi tekrar seç
- [ ] İnternet kesikken RSS fallback ve rastgele vaka; uygulamayı kapatıp arşivi yeniden aç
- [ ] TXT raporunu kaydet, Türkçe karakterleri ve içeriği aç
- [ ] Chart ve geçmiş sonuçları; başka hesapla girişte ayrı geçmiş
- [ ] Oturumu kapat, tekrar giriş; DB değişikliklerinin korunması
- [ ] `dotnet run -- --test` ile öz testleri çalıştır
- [ ] GitHub deposuna kaynakları yükle; bin/obj/.vs/DB/kişisel raporları ekleme.
- [ ] Proje bağlantısını 27.12.2026'ya kadar duyurudaki forma gönder: https://forms.gle/AJwmtcCZN3cDoS1v7

## Doğrulama ve sınırlar

Hazırlama ortamında Windows ve dotnet SDK bulunmadığı için C# derlemesi, WinForms görünümü, native SQLite paketinin yüklenmesi ve canlı ağ bağlantısı uçtan uca denenemedi. SQL şema, eski şema kolon ekleme, kayıt/çakışma, dinamik vaka tekilleştirme sorguları ve rollback Python'un gerçek SQLite motorunda denendi. .csproj XML'i ve sekiz form dosyası kontrol edildi. Öz test kodu Windows'ta çalıştırılmak üzere eklendi ama burada çalıştırılmadı.

RSS akışları sağlayıcı tarafından değiştirilebilir. Haberler harici sitelere gönderilmez; yalnızca herkese açık RSS akışı okunur. Bu sürüm yapay zekâ API'si kullanmaz; dokuz temel kurgusal temayı şablonlar ve rastgeleleştirme ile çeşitlendirir. Haber metnini bire bir vaka yapmaz.

Kaynaklar:
- TRT Haber RSS listesi: https://www.trthaber.com/sitene_ekle.html
- SQLite NuGet: https://www.nuget.org/packages/System.Data.SQLite/2.0.5
- Chart NuGet: https://www.nuget.org/packages/WinForms.DataVisualization/1.10.2
