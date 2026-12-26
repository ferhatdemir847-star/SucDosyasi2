
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SucDosyasi;

// Gerçek olaylar bu formda kurgusal vakalardan ayrı tutulur.
// Olay metinleri kaynakların Türkçe özetleridir; diyalog uydurulmaz.
public class FrmGercekVakalar : Form
{
    private sealed record Kaynak(string Ad, string Adres)
    {
        public override string ToString() => Ad;
    }

    private sealed record Soru(string Metin, string Dogru, string[] Secenekler);

    private sealed record GercekVaka(
        string Id, string Ad, int Seviye, string Dosya,
        Soru[] Sorular, string Ipucu, string Sonuc, Kaynak[] Kaynaklar)
    {
        public override string ToString() =>
            $"Level {Seviye} | {Ad}" +
            (Seviye > Veritabani.AcikSeviye ? " (Kilitli)" : "");
    }

    // İkinci ve üçüncü yanlış seçenekler, yalnızca öğrenciye sunulan
    // cevap alternatifleridir. Gerçek olayda yaşanmış iddialar değildir.
    private static Soru S(string metin, string dogru, params string[] yanlis)
        => new(metin, dogru, new[] { dogru }.Concat(yanlis).ToArray());

    private static readonly GercekVaka[] Vakalar =
    {
        new(
            "gercek-mona-lisa-1911",
            "Mona Lisa — 1911",
            1,
            """
            OLAY / PARİS, FRANSA
            21 Ağustos 1911'de Leonardo da Vinci'nin Mona Lisa tablosunun Louvre'dan kaybolduğu anlaşıldı. Aramalar ve ödül duyurularına rağmen eser iki yıldan uzun süre bulunamadı. [1]

            SORUŞTURMA KAYITLARI
            Daha önce Louvre'da cam ustası olarak görev yapan Vincenzo Peruggia, İtalya'da bir sanat tacirine tabloyu satmak istedi. Tacir yetkilileri haberdar etti. [1]

            BELGE 1 — İfade özeti
            12 Aralık 1913'te gözaltına alınan Peruggia, hırsızlığı yaptığını ve tek başına hareket ettiğini söyledi. Sonraki sorgulamalarda bu anlatımını sürdürdü. [2]
            
            BELGE 2 — Soruşturmanın sınırları
            Fransız ve İtalyan makamları olası suç ortaklarına ilişkin iddiaları da araştırdı. İsimsiz mektuplardaki söylentileri doğrulanmış kanıt saymadı. [2]

            BELGE 3 — Mahkeme değerlendirmesi
            Mahkeme, Peruggia'nın babasına gönderdiği mektupları ve eseri elden çıkarma girişimlerini değerlendirdi. Bunların maddi kazanç amacına işaret ettiği sonucuna vardı. [3]
            """,
            new Soru[]
            {
                S("1. Eserin yeniden bulunmasına hangi gelişme yol açtı?",
                    "Sanat tacirinin yetkilileri haberdar etmesi",
                    "İsimsiz bir mektubun tek başına doğrulanması",
                    "Louvre'da yeni bir eserin sergilenmesi"),
                S("2. İtalyan arşivindeki ifade özeti neyi destekliyor?",
                    "Peruggia'nın kendi sorumluluğunu kabul ettiğini",
                    "Bütün söylentilerin doğrulandığını",
                    "Soruşturmanın hiç sorgulama içermediğini"),
                S("3. Mahkeme neden yalnızca milliyetçilik iddiasıyla yetinmedi?",
                    "Mektuplar ve satış girişimleri maddi amaca işaret ediyordu",
                    "Tablonun ressamı hakkında yeni bilgi bulundu",
                    "Bütün mektuplar önemsiz sayıldı")
            },
            "Eserin bulunması ile suçun hukuken değerlendirilmesi farklı aşamalardır. Sanat tacirinin ihbarını, ifadeyi ve mahkeme kayıtlarını karşılaştır.",
            """
            GERÇEK SONUÇ
            Mona Lisa geri alındı. Peruggia 1914'te hırsızlıktan mahkûm oldu. İlk ceza daha sonra temyizde yedi ay sekiz güne indirildi; bu süre tutuklulukta geçirilmişti. [3]

            Kamuya açık kayıtlar, tek başına bir söylenti yerine ele geçen eser, ifade ve mahkemenin değerlendirmesinin birlikte okunması gerektiğini gösteriyor.
            """,
            new Kaynak[]
            {
                new("[1] Louvre Müzesi — Mona Lisa", "https://musee.louvre.fr/en/explore/the-palace/from-the-mona-lisa-to-the-wedding-feast-at-cana"),
                new("[2] Floransa Devlet Arşivi — soruşturma", "https://www.archiviodistato.firenze.it/asfi/mostre/io-sono-e-mi-chiamo-peruggia-vincenzo/le-indagini/"),
                new("[3] Floransa Devlet Arşivi — dava", "https://archiviodistatofirenze.cultura.gov.it/asfi/mostre/io-sono-e-mi-chiamo-peruggia-vincenzo/il-processo")
            }
        ),
        new(
            "gercek-lipinski-2014",
            "Kayıp Stradivarius — 2014",
            2,
            """
            OLAY / MILWAUKEE, ABD
            2014 yılında bir konserin ardından kemancı Frank Almond'ın kullandığı Lipinski Stradivarius adlı tarihî keman çalındı. Antonio Stradivari bu enstrümanı 1715'te üretmişti. Olay sırasında değeri beş milyon doların üzerindeydi. [1]

            BELGE 1 — İlk varsayım
            Değerli enstrümanın başka bir ülkeye götürülebileceği ihtimali değerlendirildi. Ancak bu, henüz kanıtlanmış bir sonuç değildi. Eserin korunması soruşturma açısından önemliydi. [1]

            BELGE 2 — Soruşturma gelişmeleri
            Olayla ilgili teknik inceleme Universal Knowledge Allah bağlantısını ortaya çıkardı. Ayrı bir ihbar Salah Salahaydn'a ilişkin bilgi sağladı. İki kişi hakkında işlem başlatıldı. [1]

            BELGE 3 — Eserin bulunması
            Olayın dokuzuncu gününde Salahaydn, görevlilerin kemanın bulunduğu yeri tespit etmesine yardımcı oldu. Keman iki yayla birlikte Milwaukee'de ele geçirildi. [1, 2]

            KAYIT SINIRI
            Oyunda sanıkların kamuya açık olmayan polis sorgu diyalogları yerine FBI'ın soruşturma özeti kullanılıyor.
            """,
            new Soru[]
            {
                S("1. Kemanın bulunduğu yere ulaşılmasını sağlayan gelişme hangisi?",
                    "Salahaydn'ın soruşturmada verdiği yer bilgisi",
                    "Yurt dışına çıkarıldığının kesinleşmesi",
                    "Kemanın kopya olduğunun anlaşılması"),
                S("2. İlk yurt dışı varsayımı nasıl değerlendirilmeli?",
                    "Bir varsayımdı; yerel bulgu ve kayıtlarla sınanması gerekiyordu",
                    "Eserin ülke dışında olduğuna kesin kanıttı",
                    "Maddi bulguların incelenmesini gereksiz kılıyordu"),
                S("3. Sonucun doğrulanmasında en önemli madde nedir?",
                    "Tarihî keman ve yayların ele geçirilmesi",
                    "Eserin ilk başta tahmin edilen fiyatı",
                    "Yalnızca soruşturmanın medya ilgisi")
            },
            "Soruşturmanın başında kurulan tahmin ile sonradan ele geçirilen somut eseri birbirinden ayır.",
            """
            GERÇEK SONUÇ
            Keman ve yaylar bulundu. FBI'ın açıklamasına göre Allah, soygundaki rolüne ilişkin suçu kabul etti ve üç buçuk yıl hapis cezası aldı. Salahaydn da hırsızlıkla ilgili suçunu kabul ettikten sonra yedi yıl hapse mahkûm edildi. [1]
            
            Eser sağlam durumda bulunarak kemancıya geri döndü.
            """,
            new Kaynak[]
            {
                new("[1] FBI — çalınan Lipinski kemanı", "https://www.fbi.gov/news/stories/the-case-of-the-stolen-stradivarius/the-case-of-the-stolen-stradivarius"),
                new("[2] FBI — Stradivarius vakaları", "https://www.fbi.gov/history/cases-and-criminals/stradivarius-violins")
            }
        ),
        new(
            "gercek-bakwin-1978",
            "Kayıp Bakwin koleksiyonu — 1978",
            3,
            """
            OLAY / STOCKBRIDGE, ABD
            1978'de Michael Bakwin'in evinden yedi sanat eseri çalındı. Eserlerin arasında Cézanne ve başka tanınmış sanatçıların tabloları vardı. [1]

            BELGE 1 — Çalıntı eser kaydı
            Eserlerin satışa sunulmaya çalışılması sırasında Art Loss Register adlı çalıntı sanat eserleri kayıt sistemi devreye girdi. İnceleme tabloların çalıntı olduğunu tespit etti ve gerçek eser sahibine bilgi verildi. [1]

            BELGE 2 — 1999 GELİŞMESİ
            Eserlerden biri olan Cézanne tablosu sahibine döndü. Kalan altı eser hakkında yürütülen anlaşmazlık hemen sona ermedi. [1]

            BELGE 3 — YARGILAMA
            ABD Adalet Bakanlığının dava özetinde Robert R. Mardirosian'ın çalındıktan sonra eserleri elinde tuttuğuna ilişkin yargılama kayıtları anlatılıyor. 2008'de hüküm verildi. [1]

            BELGE 4 — İADE
            2010 yılına gelindiğinde, daha önce iade edilen beş eserin ardından son iki tablo da sahibine döndü. [1]
            
            İNCELEME SORUSU
            Bir eseri başlangıçta çalan kişi ile çalıntı eseri sonradan bulundurmaktan hüküm giyen kişi hukuki bakımdan aynı şey midir? Kayıtları değerlendir.
            """,
            new Soru[]
            {
                S("1. Mardirosian hakkında hangi eylem nedeniyle mahkûmiyet verildi?",
                    "Çalıntı malları bulundurma",
                    "Cézanne tablosunu resmetme",
                    "Çalıntı eser veri tabanını oluşturma",
                    "Eserlerin yasal sahibi olma"),
                S("2. Eserlerin kimliğinin doğrulanmasında hangi kayıt önemliydi?",
                    "Art Loss Register tarafından yapılan çalıntı eser incelemesi",
                    "Tabloların yalnızca tahmini piyasa fiyatı",
                    "Eser sahibinin isminin bilinmemesi",
                    "Tabloların sanat müzesinde sergilenmesi"),
                S("3. İadeler 2010 yılında hangi aşamaya ulaştı?",
                    "Son iki eser de döndü; yedi eserin iadesi tamamlandı",
                    "Yedi eserin tamamı ilk kez 1978'de iade edildi",
                    "Eserlerin hiçbirinin gerçek sahibi bulunamadı",
                    "Cézanne tablosu hiçbir zaman geri alınamadı")
            },
            "Çalıntı malın kayıt sistemiyle tanımlanması, ilk hırsızlığın faili hakkında otomatik olarak ayrı bir hüküm oluşturmaz.",
            """
            GERÇEK SONUÇ
            Mardirosian 2008'de çalıntı mal bulundurma suçundan mahkûm edilip yedi yıl hapis cezası aldı. Adalet Bakanlığının 17 Kasım 2010 tarihli açıklamasına göre temyiz sürecinin ardından son iki Jean Jansem tablosu da Bakwin'e iade edildi. [1]

            Mahkûmiyetin kapsamını doğru adlandırmak önemlidir: ilk hırsızlık ile sonradan çalıntı mal bulundurmak aynı suçlama değildir.
            """,
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — eserlerin iadesi", "https://www.justice.gov/archive/usao/ma/news/2010/November/MardirosianReturnPR.html")
            }
        ),
        new(
            "gercek-madoff-2008",
            "Sahte yatırım kayıtları — Madoff",
            3,
            """
            OLAY / NEW YORK, ABD
            Bernard Madoff'un yatırım danışmanlığı faaliyetine ilişkin dolandırıcılık 2008'de ortaya çıktı. Şirketin müşterilerine sunduğu hesap bilgileri, gerçekte gerçekleşmeyen yatırım işlemlerini yansıtıyordu. [1, 2]

            BELGE 1 — İfade özeti
            Madoff, 2009'daki mahkeme ifadesinde müşterilere paralarının menkul kıymetlerde değerlendirileceği konusunda yanlış bilgi verdiğini ve söz verdiği yatırım işlemlerini gerçekleştirmediğini kabul etti. [2]

            BELGE 2 — Birbiriyle uyuşmayan belgeler
            FBI soruşturma tarihçesinde, şirketin hazırladığı yatırım hesap belgelerinin gerçek işlemleri doğrulamadığı anlatılıyor. Belgenin varlığı, işlem gerçekten yapılmış gibi görünmesine rağmen dışarıdan doğrulama gerektirir. [1]

            BELGE 3 — 2008 KRİZİ
            Çok sayıda müşteri parasını çekmek istediğinde şirketin mevcut kaynaklarının istenen tutarı karşılamadığı ortaya çıktı. [1]

            BELGE 4 — RESMÎ DAVA
            Mart 2009'da Madoff hakkındaki on bir ağır suç isnadına ilişkin kabul beyanı mahkemeye sunuldu. [3]
            
            Soruşturmanın konusu görünüşteki hesap kayıtları ile doğrulanabilir gerçek işlemler arasındaki farktır.
            """,
            new Soru[]
            {
                S("1. Yatırım danışmanlığı kayıtlarındaki temel sorun neydi?",
                    "Hesap belgeleri gerçekte yapılmamış yatırımları gösteriyordu",
                    "Bütün müşteriler hesap belgelerini kaybetmişti",
                    "Şirketin yalnızca isim değişikliği yapması",
                    "Her kaydın bağımsız olarak doğrulanmış olması"),
                S("2. Kayıtların doğruluğu hangi yaklaşım ile sınanabilir?",
                    "Bağımsız kayıtlar ile bildirilen işlemleri karşılaştırmak",
                    "Şirketin kendi açıklamasını tek başına kabul etmek",
                    "Yalnızca sunulan belgelerin tasarımına bakmak",
                    "Kârlı ilan edilen hesabı kanıt kabul etmek"),
                S("3. 2008'de artan para çekme talepleri neyi açığa çıkardı?",
                    "Mevcut kaynakların talepleri karşılamadığını",
                    "Her müşterinin yatırım işleminin doğrulandığını",
                    "Şirketin hiçbir hesap belgesi tutmadığını",
                    "2009'daki mahkeme sürecinin gereksiz olduğunu")
            },
            "Bir hesap özeti ile bağımsız biçimde doğrulanmış gerçek yatırım işlemi aynı şey değildir.",
            """
            GERÇEK SONUÇ
            Madoff 12 Mart 2009'da kendisine yöneltilen on bir ağır suçlamanın tamamı için suçunu kabul etti. 29 Haziran 2009'da 150 yıl hapse mahkûm edildi. [3]

            Bu dosyada asıl öğrenme noktası, yanıltıcı belgelerle doğrulanabilir bağımsız kayıtları birbirinden ayırmaktır.
            """,
            new Kaynak[]
            {
                new("[1] FBI — Bernie Madoff soruşturması", "https://www.fbi.gov/history/cases-and-criminals/bernie-madoff"),
                new("[2] Adalet Bakanlığı — mahkeme belgesi", "https://www.justice.gov/usao-sdny/page/file/1258026/dl#page=10"),
                new("[3] Adalet Bakanlığı — dava ve hüküm", "https://www.justice.gov/usao-sdny/programs/victim-witness-services/united-states-v-bernard-l-madoff-and-related-cases")
            }
        ),
        new(
            "gercek-ruby-slippers-2005",
            "Oz Büyücüsü'nün kayıp ayakkabıları", 1,
            """
            OLAY / MINNESOTA, 2005
            Judy Garland'ın 1939 yapımı Oz Büyücüsü filminde giydiği kırmızı ayakkabılardan bir çift, onun adına kurulmuş Grand Rapids müzesinden kayboldu. Eser Amerikan sinema tarihinin tanınmış parçalarından biriydi. [1]

            BELGE 1 — Soruşturma
            FBI Sanat Suçları Ekibi ve yerel polis birlikte çalıştı. Eserin bulunması uzun yıllar sürdü; olay ile geri alınması aynı yıl gerçekleşmedi.

            BELGE 2 — İade ve yargılama
            Temmuz 2018'de ayakkabılar ele geçirildi. Savcılığın 2024 tarihli açıklaması, 2005'teki hırsızlıkla bağlantılı olarak Terry Jon Martin hakkında verilen hükmü belgeliyor.
            """,
            new Soru[]
            {
                S("1. Hangi nesne kaybolmuştu?", "Filmde kullanılan kırmızı ayakkabılar", "Bir Stradivarius keman", "Bir resim koleksiyonu"),
                S("2. Eser hangi yılda ele geçirildi?", "2018", "2005", "2024"),
                S("3. Soruşturmayı hangi kurumlar birlikte yürüttü?", "FBI ve Grand Rapids polisi", "Yalnızca film stüdyosu", "Bir üniversite")
            },
            "Olayın tarihi ile eserin bulunduğu tarihi karıştırma.",
            "29 Ocak 2024'te Martin hakkında tarihî kültür varlığı hırsızlığı nedeniyle hüküm açıklandı. Mahkeme çekilmiş hapis süresini yeterli buldu; bir yıl denetimli serbestlik ve müzeye ödeme kararı verdi. Ayakkabılar 2018'de ele geçirilmişti. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — mahkeme sonucu", "https://www.justice.gov/usao-nd/pr/minnesota-man-sentenced-theft-ruby-slippers-classic-1939-film-wizard-oz")
            }
        ),
        new(
            "gercek-herakles-perge-2017",
            "Türkiye: Kayıp Herakles Lahdi", 1,
            """
            OLAY / ANTALYA – CENEVRE
            İsviçre'nin Cenevre gümrüğünde bir antik lahit ele geçirildi. 2011'de İsviçre Interpol biriminin Türk makamlarına bildirim yapmasıyla araştırma başladı. [1]

            BELGE 1 — Köken incelemesi
            Türkiye Kültür ve Turizm Bakanlığı, yerli ve yabancı arkeologların değerlendirmelerini istedi. İncelemeler lahdin Antalya'nın Perge antik kentinden yasa dışı kazılarla çıkarıldığını ortaya koydu.

            BELGE 2 — Hukuki süreç
            Cenevre Başsavcılığı 2015'te iade yönünde karar verdi. Karara karşı başvurular yapıldı; başvuruların geri çekilmesiyle iade kesinleşti. [1]

            Bu dosya bir eser iadesini inceler. Kamuya açık kaynak bireysel fail hakkında mahkûmiyet bilgisi vermediğinden kimseyi suçlu seçmen istenmez.
            """,
            new Soru[]
            {
                S("1. Lahdin kökeni hangi antik kent olarak belgelendi?", "Perge", "Efes", "Troya"),
                S("2. Köken tespitinde hangi çalışma önemliydi?", "Arkeologların araştırma ve raporları", "Yalnızca satış fiyatı", "Bir ziyaretçi anketi"),
                S("3. 2015 Cenevre kararı neyle ilgiliydi?", "Lahdin Türkiye'ye iadesi", "Lahdin yeniden satışa çıkarılması", "Eserin kopya ilan edilmesi")
            },
            "Arkeolojik köken tespiti ile hukuki iade kararını ayrı ayrı değerlendir.",
            "Herakles Lahdi 13 Eylül 2017'de Türkiye'ye getirildi; 24 Eylül 2017'de Antalya Müzesi'nde sergilenmeye başlandı. Bu sonuç eserin iadesine ilişkindir. [1]",
            new Kaynak[]
            {
                new("[1] T.C. Kültür ve Turizm Bakanlığı — Herakles Lahdi", "https://kvmgm.ktb.gov.tr/TR-190044/96-isvicreden-iadesi-saglanan-herakles-lahdi-1-adet-2017.html")
            }
        ),
        new(
            "gercek-renehen-2008",
            "Kayıp Washington ve Lincoln mektupları", 1,
            """
            OLAY / ABD, 2006
            Theodore Roosevelt Association koleksiyonundaki George Washington ve Abraham Lincoln imzalı tarihî mektuplar çalındı. Bunlar farklı dönemlere ait arşiv belgeleriydi. [1]

            BELGE 1 — Kurumla bağlantı
            Edward J. Renehan Jr. güvene dayalı bir görev yürüttüğü kurumdan belgeleri almıştı. Mektuplar daha sonra bir Manhattan galerisi aracılığıyla satıldı.

            BELGE 2 — Mahkeme dosyası
            20 Mayıs 2008'de Renehan, çalınmış malların eyaletler arası taşınmasına ilişkin suçunu kabul etti. Mahkeme karar verirken kurumun kendisine duyduğu güveni de değerlendirdi. [1]
            """,
            new Soru[]
            {
                S("1. Kaybolan varlıklar neydi?", "Tarihî mektuplar", "Antik fosiller", "Spor kupaları"),
                S("2. Belge satışları hangi kanalla bağlantılıydı?", "Manhattan'daki bir galeri", "Kütüphane ödünç verme masası", "Üniversite sınav sistemi"),
                S("3. Mahkeme için hangi ek husus önemliydi?", "Kurum içindeki güven ilişkisi", "Mektupların kâğıt rengi", "Galerinin dekorasyonu")
            },
            "Belgeye erişim yetkisi, onun mülkiyetini sağlamaz.",
            "19 Eylül 2008'de Renehan 18 ay hapis cezasına ve ilgili mali iade yükümlülüklerine mahkûm edildi. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — Renehan karar açıklaması", "https://www.justice.gov/archive/usao/nys/pressreleases/September08/renehansentencingpr.pdf")
            }
        ),
        new(
            "gercek-landau-2012",
            "Arşivden kaybolan tarihî belgeler", 1,
            """
            OLAY / ABD, 2010–2011
            Aralarında tarihî imzalar ve başkanlık belgeleri bulunan eserlerin çeşitli müze ve tarih kurumlarından kaybolduğu bir soruşturma yürütüldü. [1, 2]

            BELGE 1 — İfade özeti
            Barry Landau, farklı kurumlara ait belgelerin bir başka kişiyle birlikte yasa dışı biçimde elde edilmesi ve bazı eserlerin satılmasıyla bağlantılı suçunu kabul etti.

            BELGE 2 — Eser incelemesi
            Soruşturma sırasında Landau'nun evinde ele geçirilen çok sayıda parça kurumların kayıtlarıyla karşılaştırıldı. Yaklaşık altı bin parça çalıntı olarak belirlendi. Bunların ilgili kurumlara iade edilmesi planlandı.

            BELGE 3 — Dava
            Savcılık ve Ulusal Arşivler birimi, yerel polis ve FBI'ın birlikte yürüttüğü çalışmayı açıkladı.
            """,
            new Soru[]
            {
                S("1. Ele geçirilen parçaların çalıntı olup olmadığı nasıl belirlendi?", "Kurum kayıtlarıyla karşılaştırılarak", "Yalnızca yaşlarına göre", "Sadece satış fiyatlarına göre"),
                S("2. Kabul edilen suçun konusu neydi?", "Tarihî belgelerin çalınması ve ilgili iş birliği", "Bir dijital bankanın yönetimi", "Yeni bir arşiv kurulması"),
                S("3. Eserler belirlenince amaç neydi?", "İlgili kurumlara ve sahiplerine iade", "Hepsini yeniden satmak", "Sahiplik kayıtlarını silmek")
            },
            "Bir arşiv eserinin geçmişine ait kurum kayıtlarına bak.",
            "27 Haziran 2012'de Barry Landau yedi yıl hapse mahkûm edildi. Mahkeme ayrıca tazminat ve denetim yükümlülükleri belirledi. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — karar", "https://www.justice.gov/archive/usao/md/news/2012/BarryLandauSentencedto7YearsinPrisonforStealingValuableHistoricalDocuments.html"),
                new("[2] ABD Adalet Bakanlığı — suç kabulü", "https://www.justice.gov/archive/usao/md/news/2012/BarryLandauPleadsGuiltytoStealingValuableHistoricalDocuments.html")
            }
        ),
        new(
            "gercek-waffen-2012",
            "Kayıp tarihî ses kayıtları", 1,
            """
            OLAY / ABD ULUSAL ARŞİVLERİ
            Ulusal Arşivler'e ait tarihî ses kayıtları yıllar içinde kurumdan yasa dışı biçimde alınarak satışa sunuldu. Bunlar kültürel belleğin önemli parçalarıydı. [1]

            BELGE 1 — Eser türleri
            Kayıtlar arasında tarihî haber olaylarına, spor yayınlarına ve ünlü kişilerle röportajlara ait ses belgeleri bulunuyordu.

            BELGE 2 — Soruşturma
            Kurumda uzun yıllar çalışan Leslie Charles Waffen hakkında kamu malının zimmete geçirilmesine ilişkin dava yürütüldü. Evinde ele geçirilen 4.806 kayıt hakkında müsadere kararı verildi.

            Kayıtların değeri yalnızca satış fiyatı değil, geçmişi belgelemelerinden kaynaklanıyordu.
            """,
            new Soru[]
            {
                S("1. Hangi kültür varlıkları dosyanın konusuydu?", "Tarihî ses kayıtları", "Film ayakkabıları", "Dinozor fosilleri"),
                S("2. Mahkeme kaç kayıt hakkında müsadere kararı verdi?", "4.806", "48", "86"),
                S("3. Dosyanın mahkûmiyet konusu neydi?", "Kamu malını zimmete geçirme", "Bir konser düzenlemek", "Arşiv belgelerini yasal biçimde dinlemek")
            },
            "Ses kaydı da bir kültür varlığıdır; ele geçirilen materyal ile dava kararını eşleştir.",
            "3 Mayıs 2012'de Waffen 18 ay hapis ve iki yıl denetimli serbestlik cezası aldı. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — Ulusal Arşivler dosyası", "https://www.justice.gov/archive/usao/md/news/2012/FormerNationalArchivesEmployeeSentencedforStealingHistoricalRecords.html")
            }
        ),
        new(
            "gercek-prokopi-fossils-2014",
            "Moğolistan'ın kayıp dinozorları", 1,
            """
            OLAY / MOĞOLİSTAN – NEW YORK
            Moğolistan kökenli neredeyse bütün bir Tyrannosaurus bataar iskeleti 2012'de Manhattan'da açık artırmaya çıkarıldı. ABD makamları eserin yasa dışı biçimde ülke dışına götürüldüğünü değerlendirdi. [1, 2]

            BELGE 1 — Hukuki inceleme
            Eserin kökeni ve ithalatına ilişkin soruşturma, iskeletin geri alınmasını amaçlayan bir hukuk davasına dönüştü.

            BELGE 2 — Suç kabulü
            Eric Prokopi Aralık 2012'de kaçak fosillerle ilgili suçları kabul etti ve iskeletler üzerindeki haklarından vazgeçmeyi kabul etti.

            BELGE 3 — İade
            İlk iskelet Mayıs 2013'te Moğolistan'a resmen döndü. Diğer fosiller için de iade işlemleri yürütüldü.
            """,
            new Soru[]
            {
                S("1. İlk iskelet hangi ülkeden yasa dışı çıkarılmıştı?", "Moğolistan", "İtalya", "Kanada"),
                S("2. İnceleme hangi tür malzemeye ilişkindi?", "Dinozor fosilleri", "Nadir el yazmaları", "Eski ses plakları"),
                S("3. İlk iskeletin iadesi ne zaman yapıldı?", "Mayıs 2013", "Aralık 2012", "2019")
            },
            "Suç kabulü ile kültür varlığının iadesi aynı tarihte gerçekleşmek zorunda değildir.",
            "3 Temmuz 2014'te Prokopi üç ay hapse mahkûm edildi. Birçok fosilin Moğolistan'a geri verilmesi sağlandı. [2]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — 2012 suç kabulü", "https://www.justice.gov/archive/usao/nys/pressreleases/December12/ProkopiEricPleaPR.html"),
                new("[2] ABD Adalet Bakanlığı — iade", "https://www.justice.gov/usao-sdny/pr/manhattan-us-attorney-announces-return-mongolia-fossils-over-18-dinosaur-skeletons")
            }
        ),
        new(
            "gercek-bullpen-2003",
            "Sahte sporcu imzaları — Operation Bullpen", 2,
            """
            OLAY / ABD, 1990'LAR
            Şikâyetler ve incelemeler, spor hatırası pazarında orijinal diye satılan imzaların bir bölümünün sahte olduğunu gösterdi. İlk Chicago soruşturması birden fazla eyaleti kapsayan vakalara dönüştü. [1, 2]

            BELGE 1 — Maddi eserler
            Soruşturma kapsamında ünlü sporcuların sahte imzalarını taşıyan toplar ve başka hatıra eşyaları ele geçirildi. FBI arşivinde Babe Ruth imzası taklit edilmiş toplar bulunuyor.

            BELGE 2 — Kayıtlar
            FBI, savcılık ve vergi inceleme birimi birlikte çalıştı. Kayıtlı anlatımlar ile ele geçirilen eşyalar karşılaştırıldı.

            Bir satış belgesinin veya satıcının güvence vermesinin, imzanın gerçekliğini tek başına kanıtlamadığı anlaşıldı.
            """,
            new Soru[]
            {
                S("1. Hangi ürünlerin özgünlüğü soruşturuldu?", "İmzalı spor ve ünlü hatıraları", "Otomobil emisyon raporları", "Dinozor fosilleri"),
                S("2. Soruşturmayı destekleyen maddi bulgu hangisiydi?", "Sahte imzalı topların ele geçirilmesi", "Bir maç sonucunun değişmesi", "Oyuncu transfer listesinin yayınlanması"),
                S("3. Soruşturmanın kapsamı nasıl değişti?", "Yerel vakadan birden fazla eyalete yayıldı", "Yalnızca tek bir maçla sınırlı kaldı", "Hiç başka kurum katılmadı")
            },
            "Özgün imza ile imzanın orijinal olduğunu iddia eden belgeyi ayrı değerlendirmek gerekir.",
            "FBI'ın 2003 açıklamasına göre Operation Bullpen'in ilk aşamasında o tarihe kadar 26 mahkûmiyet elde edildi ve sahte hatıra ürünleri ele geçirildi. Sonraki çalışmalar da pazarı incelemeyi sürdürdü. [2]",
            new Kaynak[]
            {
                new("[1] FBI — Babe Ruth topları", "https://www.fbi.gov/history/artifacts/bullpen-babe-ruth-baseballs"),
                new("[2] FBI arşivi — soruşturma sonucu", "https://archives.fbi.gov/archives/news/stories/2003/october/bullpen_101503")
            }
        ),
        new(
            "gercek-rosales-art-2013",
            "Sahte modern sanat koleksiyonu", 2,
            """
            OLAY / NEW YORK
            Glafira Rosales, 1994–2009 döneminde iki sanat galerisine daha önce kamuoyunda bilinmediğini söylediği modern sanat eserleri sattı. Eserler Pollock ve Rothko gibi sanatçılara atfediliyordu. [1]

            BELGE 1 — Satış iddiası
            Eserlerin kimliğinin, onları ürettiği öne sürülen sanatçıların çalışmalarıyla uyuştuğu savunulmuştu.

            BELGE 2 — Mahkeme beyanı
            Rosales 2013'te eserlerin sahte olduğunu bildiği halde onları gerçek diye sunmaya ilişkin suçları kabul etti. Ayrıca mali suçlamalar da dava kapsamındaydı.

            İnceleme açısından kritik fark, bir eserin ünlü bir sanatçıya atfedilmesi ile özgünlüğünün belgelenmesidir.
            """,
            new Soru[]
            {
                S("1. Satılan eserlerdeki temel yanıltma neydi?", "Sahte eserleri ünlü sanatçılara aitmiş gibi sunmak", "Gerçek eserleri müzede sergilemek", "Bir müze bileti satmak"),
                S("2. Rosales'in rolünü doğrulayan kayıt hangisiydi?", "2013 mahkemesindeki suç kabulü", "Bir galeri reklamı", "Resimlerin çerçeve kalitesi"),
                S("3. Bir eserin sanatçıya atfedilmesi neyi gerektirir?", "Bağımsız özgünlük ve köken incelemesi", "Satıcının sözünün tek başına yeterli olması", "Eserin büyük boyutlu olması")
            },
            "Satış iddiasını mahkeme beyanıyla karşılaştır.",
            "16 Eylül 2013'te Rosales, sahte sanat ticaretiyle ilgili dolandırıcılık ve diğer mali suçlar dahil dokuz suçlamayı kabul etti. [1] Bu dosya suç kabulü tarihindeki kaydı esas alır.",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — Rosales suç kabulü", "https://www.justice.gov/archive/usao/nys/pressreleases/September13/RosalesGlafiraPleaPR.php?print=1")
            }
        ),
        new(
            "gercek-miami-warhol-2026",
            "Miami'deki sahte Warhol tabloları", 2,
            """
            OLAY / MIAMI, 2026 HÜKMÜ
            Miami'de bir sanat galerisi, sanatçı Andy Warhol'a ait olduğu iddia edilen eserler satıyordu. Mahkeme kayıtlarına göre bunların bazıları sahteydi. [1]

            BELGE 1 — Satış anlatımı
            Alıcılara eserlerin güvenilir bir kuruluştan geldiği söylenmiş, bu anlatımı desteklediği öne sürülen belgeler verilmişti.

            BELGE 2 — Belge incelemesi
            Savcılık, faturaların ve özgünlük belgelerinin uydurma olduğunu açıkladı. İncelenen sorun yalnızca eserlerin kendisi değil, sahiplik geçmişini desteklediği söylenen belgelere de ilişkindi.

            BELGE 3 — Dava kaydı
            Galeri sahibi Leslie Roberts hakkında verilen ceza, 15 Ekim 2026 tarihli resmî açıklamada yer aldı.
            """,
            new Soru[]
            {
                S("1. Eserler hangi sanatçıya atfedilmişti?", "Andy Warhol", "Claude Monet", "Leonardo da Vinci"),
                S("2. Yanıltmanın kapsamı neydi?", "Hem eser hem özgünlük belgeleri", "Yalnızca galerinin tabelası", "Yalnızca sergi tarihi"),
                S("3. Belge güvenilirliği nasıl değerlendirilmelidir?", "Belgeyi bağımsız kaynakla doğrulamak", "Ünlü sanatçı adını kesin kanıt saymak", "Satıcının beyanıyla yetinmek")
            },
            "Bir faturanın bulunması, faturadaki iddianın doğru olduğunu tek başına kanıtlamaz.",
            "ABD Adalet Bakanlığının 15 Ekim 2026 açıklamasına göre Leslie Roberts 46 ay federal hapis cezasına mahkûm edildi. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — 15 Ekim 2026 kararı", "https://www.justice.gov/usao-sdfl/pr/miami-art-dealer-sentenced-nearly-four-years-federal-prison-selling-forged-andy-warhol")
            }
        ),
        new(
            "gercek-fyre-2018",
            "Gerçekleşmeyen festival — Fyre", 2,
            """
            OLAY / ABD – BAHAMALAR
            Fyre Festival adıyla duyurulan müzik etkinliği ve ilişkili şirket için yatırımcı ve bilet müşterilerinden para toplandı. Şirketin kurucusu William McFarland hakkında dolandırıcılık soruşturması açıldı. [1]

            BELGE 1 — Vaatler ve gerçek hizmet
            Savcılık kayıtları, yatırımcılara ve bilet alıcılarına yapılan yanıltıcı açıklamaları ele aldı. Sunulan vaatlerin karşılanmaması soruşturmanın önemli bağlamıydı.

            BELGE 2 — Birden fazla dosya
            Soruşturma festival yatırımıyla sınırlı değildi; daha sonra farklı etkinlik biletlerine ilişkin sahte satışlar ile mali suçlar ve federal görevliye yanlış beyan da dava kapsamındaydı.

            BELGE 3 — Mahkeme beyanı
            McFarland 2018'de ilgili suçları kabul etti.
            """,
            new Soru[]
            {
                S("1. Dava yalnızca başarısız etkinlik düzenlenmesiyle mi ilgiliydi?", "Hayır; yatırımcı ve bilet dolandırıcılığı da kapsamdaydı", "Evet, yalnızca hava koşullarıyla ilgiliydi", "Yalnızca müzik telif hakkıyla ilgiliydi"),
                S("2. İncelenen mağdurlar arasında kimler vardı?", "Yatırımcılar ve bilet alıcıları", "Yalnızca festival afişi tasarımcıları", "Sadece arkeologlar"),
                S("3. Suç kabulü ne zaman gerçekleşti?", "2018", "1911", "2005")
            },
            "Bir etkinliğin iptal edilmesiyle yatırımcılara yönelik kanıtlanmış yanıltmayı birbirine karıştırma.",
            "11 Ekim 2018'de McFarland çeşitli dolandırıcılık suçları ve federal görevliye yanlış beyan nedeniyle altı yıl hapis cezasına mahkûm edildi. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — Fyre hükmü", "https://www.justice.gov/usao-sdny/pr/william-mcfarland-sentenced-6-years-prison-manhattan-federal-court-engaging-multiple")
            }
        ),
        new(
            "gercek-volkswagen-2017",
            "Otomobil emisyon testi dosyası", 2,
            """
            OLAY / ABD
            Volkswagen'in bazı dizel araçlarının emisyon standartlarını karşıladığına ilişkin açıklamalar hakkında soruşturma yürütüldü. [1, 2]

            BELGE 1 — Ölçüm ve beyan arasındaki fark
            Dava, emisyon testi sonuçlarının araçların gerçek çevresel durumunu doğru yansıtmaması ve düzenleyici makamlara yanıltıcı bilgi verilmesiyle ilgiliydi.

            BELGE 2 — Suç kabulü
            Volkswagen AG 10 Mart 2017'de ABD'de üç ağır suçlamayı kabul etti. Bunlar yanıltıcı beyanlar ve adalet sürecini engellemeyle bağlantılı suçları kapsıyordu.

            BELGE 3 — Hukuki kapsam
            Şirket hakkındaki ceza davasını, şirketin tüm müşterileri veya bütün çalışanları hakkında otomatik bir suçlama olarak yorumlamak doğru değildir.
            """,
            new Soru[]
            {
                S("1. Temel tutarsızlık hangi alandaydı?", "Emisyon testlerinin gerçek durumu yansıtması", "Spor karşılaşması sonucu", "Müze eserinin kökeni"),
                S("2. 10 Mart 2017'de kim suç kabulünde bulundu?", "Volkswagen AG", "Bütün araç sahipleri", "Emisyon ölçümü yapan her çalışan"),
                S("3. Gerçek emisyon değerlerinin doğrulanması neye dayanmalı?", "Bağımsız ölçüm ve uygunluk incelemesine", "Yalnızca reklam metnine", "Aracın dış görünüşüne")
            },
            "Şirket hakkındaki hükmü tek tek kişilerle ilgili suçlama gibi okumamalısın.",
            "21 Nisan 2017'de şirket hakkındaki ceza kesinleştirildi ve ceza anlaşması çerçevesinde 2,8 milyar dolar ceza öngörüldü. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — hüküm", "https://www.justice.gov/archives/opa/pr/volkswagen-ag-sentenced-connection-conspiracy-cheat-us-emissions-tests"),
                new("[2] ABD Adalet Bakanlığı — suç kabulü", "https://www.justice.gov/archives/opa/pr/volkswagen-ag-pleads-guilty-connection-conspiracy-cheat-us-emissions-tests")
            }
        ),
        new(
            "gercek-kurniawan-2014",
            "Sahte koleksiyon ürünleri — Kurniawan", 2,
            """
            OLAY / NEW YORK
            Nadir ve pahalı şarapların koleksiyonculara sahte ürün olarak satılması üzerine Rudy Kurniawan hakkında soruşturma yürütüldü. [1]

            BELGE 1 — Ürün özgünlüğü
            Davada, özgün ve nadir ürün olduğu iddiasıyla satılan bazı şişelerin bu niteliği taşımadığı belirlendi. Sahiplik geçmişi ve ürün kimliği, incelemenin merkezindeydi.

            BELGE 2 — Mali işlem
            Dava, ayrıca bir finans kuruluşundan yanıltıcı bilgilerle kredi alınmasıyla ilgiliydi. Böylece soruşturma iki ayrı mali davranışı kapsıyordu.

            BELGE 3 — Jüri
            Aralık 2013'te jüri suçluluk kararı verdi.
            """,
            new Soru[]
            {
                S("1. Soruşturmanın başladığı ürün grubu neydi?", "Nadir şarap koleksiyonu", "Dinozor fosilleri", "Otomobil parçaları"),
                S("2. Ek mali suçlama neye ilişkindi?", "Yanıltıcı bilgilerle kredi alınması", "Müze giriş bileti", "Spor kulübü transferi"),
                S("3. Ürünün orijinal olması iddiası nasıl sınanmalıdır?", "Bağımsız özgünlük ve köken incelemesiyle", "Yalnızca satıcının istediği fiyatla", "Sadece şişenin eski görünmesiyle")
            },
            "Ürünün yüksek fiyatı, özgün olduğunun kanıtı değildir.",
            "7 Ağustos 2014'te Kurniawan sahte ürün satışı ve kredi dolandırıcılığı kapsamındaki mahkûmiyeti nedeniyle on yıl hapse mahkûm edildi. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — Kurniawan hükmü", "https://www.justice.gov/usao-sdny/pr/prominent-wine-dealer-rudy-kurniawan-sentenced-manhattan-federal-court-10-years-prison")
            }
        ),
        new(
            "gercek-varsity-blues-2023",
            "Üniversite kabul dolandırıcılığı", 2,
            """
            OLAY / ABD
            Üniversiteye kabul sürecinde sınav dürüstlüğü ve öğrenci adaylarının nitelikleri hakkında yanıltıcı işlemler yapıldığına ilişkin soruşturma 2019'da kamuoyuna duyuruldu. [1, 2]

            BELGE 1 — Aday kayıtları
            Bazı öğrencilerin gerçekte sahip olmadıkları spor nitelikleriyle tanıtıldığı ve başvuru belgelerinin gerçeği yansıtmadığı davada ortaya kondu.

            BELGE 2 — Sınav dürüstlüğü
            Soruşturma, sınav sürecinde hile ve kabul sürecinde uygunsuz çıkar ilişkilerini de kapsıyordu.

            BELGE 3 — Sanık
            William Rick Singer hakkında ayrı bir hüküm verildi. Soruşturmadaki diğer kişiler hakkında verilen farklı kararlar Singer'ın kararıyla karıştırılmamalıdır.
            """,
            new Soru[]
            {
                S("1. Temel inceleme alanı neydi?", "Üniversite kabul kayıtları ve sınav dürüstlüğü", "Sanat eseri iadesi", "Otomobil emisyon ölçümü"),
                S("2. Sahte spor profilleri hangi iddiayı etkiliyordu?", "Adayların gerçek sportif niteliklerini", "Üniversitenin fiziksel adresini", "Diplomanın kâğıt rengini"),
                S("3. Singer'ın davası hangi kurumda sonuçlandı?", "Federal mahkeme", "Bir spor kulübü yönetimi", "Bir müze danışma masası")
            },
            "Bir aday hakkında hazırlanan profil ile doğrulanmış yetenek kayıtlarını karşılaştır.",
            "4 Ocak 2023'te William Rick Singer 42 ay hapse ve çeşitli mali yükümlülüklere mahkûm edildi. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — Singer hükmü", "https://www.justice.gov/usao-ma/pr/architect-nationwide-college-admissions-scheme-sentenced-more-three-years-prison"),
                new("[2] ABD Adalet Bakanlığı — kabul soruşturması", "https://www.justice.gov/usao-ma/investigations-college-admissions-and-testing-bribery-scheme")
            }
        ),
        new(
            "gercek-fifa-napout-2018",
            "Futbolda yayın hakkı yolsuzluğu", 2,
            """
            OLAY / ULUSLARARASI FUTBOL
            Profesyonel futbol organizasyonlarının medya ve pazarlama haklarına ilişkin yolsuzluk soruşturmaları yürütüldü. Juan Ángel Napout, bu soruşturmalarda yargılanan üst düzey futbol yöneticilerinden biriydi. [1]

            BELGE 1 — Ticari haklar
            Dosya, çeşitli Güney Amerika futbol turnuvalarının yayın ve pazarlama haklarını etkileyen rüşvet ilişkileriyle ilgiliydi.

            BELGE 2 — Mahkeme kapsamı
            Napout'un yargılanması kişisel suçlamalar üzerinden yürütüldü. Bir organizasyonda suç saptanması, tüm oyuncuların veya taraftarların suçlu olduğunu göstermez.

            BELGE 3 — Yargılama
            2018 tarihli karar, mahkûmiyet ve mali yaptırımları ilgili kişi bakımından açıkladı.
            """,
            new Soru[]
            {
                S("1. Rüşvet ilişkileri hangi hakları etkiliyordu?", "Turnuvaların medya ve pazarlama haklarını", "Sporcu formalarının rengini", "Stadyumun çim yüksekliğini"),
                S("2. Davanın kapsamındaki yönetici kimdi?", "Juan Ángel Napout", "Tüm futbolcular", "Bütün turnuva seyircileri"),
                S("3. Bir yöneticinin hükmünden hangi sonuç çıkarılmamalıdır?", "Bütün futbolcuların suçlu olduğu", "Kişisel sorumluluk değerlendirilmesi gerektiği", "Rüşvet iddialarının belgelerle incelenmesi gerektiği")
            },
            "Kurumsal bağlam ile kişisel mahkûmiyet kapsamını birbirinden ayır.",
            "29 Ağustos 2018'de Napout, yargılamadaki mahkûmiyetleri nedeniyle dokuz yıl hapis cezası aldı; rüşvet gelirlerine ilişkin müsadere ve para cezası da uygulandı. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — Napout hükmü", "https://www.justice.gov/usao-edny/pr/former-fifa-executive-president-conmebol-and-paraguayan-soccer-official-sentenced-nine")
            }
        ),
        new(
            "gercek-ebay-2022",
            "Dijital taciz ve kurumsal sorumluluk", 2,
            """
            OLAY / MASSACHUSETTS
            eBay hakkında eleştirel yayınlar yapan bir bültenin editörü ve yayıncısı, çevrim içi ve gerçek hayatta taciz ile tehditlerin hedefi oldu. [1]

            BELGE 1 — Olayın niteliği
            Olay, sıradan müşteri eleştirisi değil, korkutma ve yıldırma olarak değerlendirilen bir davranış dizisiyle ilgiliydi.

            BELGE 2 — Yargılanan kişiler
            Şirketin eski güvenlik ve dayanıklılık yöneticileri James Baugh ve David Harville hakkında soruşturma yürütüldü. İki kişi 2022'de hapis cezası aldı.

            BELGE 3 — Hüküm kapsamı
            Mahkeme açıklaması kişilerin bu taciz sürecindeki rolünü belgeliyor. Başka çalışanlar hakkında genelleme yapılmamalıdır.
            """,
            new Soru[]
            {
                S("1. Soruşturmanın konusu neydi?", "Eleştirel bir yayını hedef alan dijital taciz", "Eser özgünlüğü incelemesi", "Bir üniversite sınavı"),
                S("2. Dava hangi kişilerin rolünü inceliyordu?", "Baugh ve Harville'in davranışlarını", "Bütün eBay müşterilerini", "Bültenin tüm okuyucularını"),
                S("3. Bir eleştiriyi değerlendirmek için uygun yaklaşım nedir?", "Hukuka uygun iletişim ve delile dayalı değerlendirme", "Eleştiri sahibini yıldırmak", "Tehditleri sıradan iletişim saymak")
            },
            "Eleştiri hakkı ile hedefli taciz davranışını birbirine karıştırma.",
            "29 Eylül 2022'de James Baugh 57 ay, David Harville iki yıl hapse mahkûm edildi. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — eBay yöneticileri hükmü", "https://www.justice.gov/usao-ma/pr/two-former-ebay-executives-sentenced-prison-cyberstalking")
            }
        ),
        new(
            "gercek-beale-turkiye-2024",
            "Türkiye: 14 tarihî eserin iadesi", 2,
            """
            OLAY / TÜRKİYE – NEW YORK
            Manhattan Bölge Savcılığı 12 Eylül 2024'te Türkiye'ye 14 antik eserin iadesini açıkladı. Dosya farklı kültür varlığı soruşturmalarını bir araya getiriyordu. [1]

            BELGE 1 — Köken
            İncelemelerin bir bölümü, Bubon antik kentinden yağmalanan eserlerin ticaretine ilişkindi. Eserlerin sahiplik geçmişi ve kaçakçılık bağlantıları araştırıldı.

            BELGE 2 — Farklı hukuki süreçler
            Açıklamada, bazı eserlerin Richard Beale hakkındaki soruşturma kapsamında ele geçirildiği de belirtildi. Beale 2023'te çalıntı mal bulundurma ve komplo suçlarından mahkûm olmuştu.

            BELGE 3 — İade
            İade edilen 14 eserin tümünü tek bir kişinin eylemiyle açıklamak doğru değildir; birden fazla soruşturma vardı.
            """,
            new Soru[]
            {
                S("1. 14 eserin nereye iade edildiği açıklandı?", "Türkiye'ye", "Moğolistan'a", "İtalya'ya"),
                S("2. Açıklamaya göre tüm eserler aynı soruşturmadan mı geldi?", "Hayır, birden fazla soruşturmadan", "Evet, hepsi tek bir davadan", "Hiçbir soruşturma yapılmadı"),
                S("3. Beale hakkında kaydı verilen mahkûmiyet neyle ilgiliydi?", "Çalıntı mal bulundurma ve komplo", "Tüm 14 eseri bizzat kazıp çıkarma", "Müze ziyareti")
            },
            "İade töreninin kapsamıyla herhangi bir sanığın kişisel hükmünü birbirinden ayır.",
            "12 Eylül 2024'te 14 antik eserin Türkiye'ye iadesi duyuruldu. Açıklama, Beale hakkındaki Ağustos 2023 mahkûmiyetine de yer veriyor; diğer soruşturmaların tümü hakkında sonuç iddia etmiyor. [1]",
            new Kaynak[]
            {
                new("[1] Manhattan Bölge Savcılığı — Türkiye'ye iade", "https://manhattanda.org/d-a-bragg-announces-return-of-14-antiquities-to-the-people-of-turkiye/")
            }
        ),
        new(
            "gercek-theranos-2022",
            "Theranos — kan testi şirketi", 3,
            """
            OLAY / CALIFORNIA
            Theranos, kan testinde geliştirdiği teknolojiye ilişkin iddialarla yatırım topladı. Şirket hakkında yürütülen dava, yatırımcılara ve hastalara yapılan açıklamaların ayrı ayrı değerlendirilmesini gerektirdi. [1, 2]

            BELGE 1 — Teknik iddia
            Soruşturma, teknolojinin yetenekleriyle ilgili yanıltıcı açıklamaları ve yatırımcıların bunlara dayanarak karar vermesini ele aldı.

            BELGE 2 — Jüri ayrımı
            Elizabeth Holmes için jüri Ocak 2022'de yatırımcılara yönelik bir komplo ve üç dolandırıcılık suçlamasında suçluluk kararı verdi. Hasta dolandırıcılığı kapsamındaki bazı suçlamalarda beraat, bazı yatırımcı suçlamalarında ise karar birliği sağlanamaması söz konusuydu.

            BELGE 3 — Hukuki sınır
            Dava kapsamındaki her suçlama aynı sonuçla bitmedi. Kararın kapsamını doğru okumak önemlidir.
            """,
            new Soru[]
            {
                S("1. Holmes hakkındaki suçluluk kararları hangi gruba ilişkindi?", "Yatırımcılara yönelik belirli dolandırıcılık suçlamalarına", "Bütün hastalara ilişkin tüm suçlamalara", "Hiçbir mali suçlamaya"),
                S("2. Teknolojiye dair iddiaları değerlendirmede ne önem taşır?", "Bağımsız doğrulama ve gerçek performans", "Yalnızca tanıtım metni", "Şirketin logosu"),
                S("3. Jüri bütün suçlamalar hakkında aynı sonucu mu verdi?", "Hayır, farklı sonuçlar ve karar verilemeyen suçlamalar vardı", "Evet, bütün suçlamalarda aynı karar çıktı", "Jüri hiç karar vermedi")
            },
            "İddianame ile jüri tarafından kanıtlanmış suçların kapsamı aynı değildir.",
            "18 Kasım 2022'de Holmes 135 ay hapse mahkûm edildi. Bu sonuç 2022'deki yatırımcı dolandırıcılığı mahkûmiyetiyle ilişkilidir. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — Holmes hükmü", "https://www.justice.gov/usao-ndca/pr/elizabeth-holmes-sentenced-more-11-years-defrauding-theranos-investors-hundreds"),
                new("[2] ABD Adalet Bakanlığı — dava sayfası", "https://www.justice.gov/usao-ndca/us-v-elizabeth-holmes-et-al")
            }
        ),
        new(
            "gercek-enron-2006",
            "Enron — yanıltıcı mali raporlar", 3,
            """
            OLAY / ABD, 2001
            Enron büyük bir enerji şirketiydi. Şirketin finansal durumuna ilişkin açıklamalarla gerçek performansı arasındaki fark, şirketin Aralık 2001'de iflas etmesiyle belirginleşti. [1]

            BELGE 1 — Mali durum
            Savcılığın dava özeti, şirketin gerçek borçlarının ve performans sorunlarının yatırımcılara doğru yansıtılmadığını anlatıyor.

            BELGE 2 — Jüri
            Eski şirket yöneticisi Jeffrey Skilling 2006'da menkul kıymet dolandırıcılığı, komplo ve denetçilere yanlış beyan dahil suçlardan mahkûm oldu.

            BELGE 3 — Temyiz ve ceza
            2009'da mahkûmiyetler onandı ancak hapis cezasının yeniden değerlendirilmesine karar verildi. 2013'te yeni ceza açıklandı.
            """,
            new Soru[]
            {
                S("1. Finansal verilerdeki temel sorun neydi?", "Gerçek şirket performansının yanıltıcı biçimde sunulması", "İflasın ilan edilmemesi", "Hisse işlemlerinin tamamen yasak olması"),
                S("2. 2009 temyizinde ne oldu?", "Mahkûmiyet onandı; ceza yeniden değerlendirildi", "Bütün mahkûmiyetler kaldırıldı", "Şirket yeniden kuruldu"),
                S("3. Şirket hangi yıl iflas etti?", "2001", "2013", "1911")
            },
            "Mahkûmiyetin onanması ile cezanın yeniden hesaplanması farklı kararlardır.",
            "2013'te Skilling için 168 ay hapis cezası belirlendi. Yaklaşık 42 milyon doların mağdur tazminine ayrılması da karar sürecinin parçasıydı. [1]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — Skilling dosyası", "https://www.justice.gov/criminal/criminal-vns/case/united-states-v-jeffrey-k-skilling")
            }
        ),
        new(
            "gercek-ftx-2024",
            "FTX — müşteri fonları soruşturması", 3,
            """
            OLAY / ABD
            Kripto varlık platformu FTX'in kurucusu Samuel Bankman-Fried hakkında müşteri fonlarının kullanımı ve yatırımcılara verilen bilgilerle ilgili ceza davası yürütüldü. [1, 2]

            BELGE 1 — Beyan
            Adalet Bakanlığının dava açıklamasına göre müşterilere fonların güvende ve şirket varlıklarından ayrı tutulduğu yönünde bilgi verilmişti.

            BELGE 2 — Mahkeme bulguları
            Yargılama, müşteri fonlarının gerçekte verilen güvenceye uygun biçimde tutulmadığını ve yatırımcılar ile kredi verenlerin de yanıltıldığını ortaya koydu.

            BELGE 3 — Karar kapsamı
            Jüri birden fazla dolandırıcılık ve komplo suçunda suçluluk kararı verdi. 2024'te hapis cezası açıklandı.
            """,
            new Soru[]
            {
                S("1. Temel beyan-kayıt çelişkisi neydi?", "Müşteri fonlarının güvende ve ayrı olduğu iddiası", "Platformun logosu", "Şirket adının yazımı"),
                S("2. Dava hangi gruplara yönelik mali yanıltmayı kapsıyordu?", "Müşteriler, yatırımcılar ve kredi verenler", "Yalnızca şirketin reklam ajansı", "Sadece üniversite adayları"),
                S("3. Bu dosyadan alınabilecek temel inceleme dersi nedir?", "Müşteri fonlarıyla ilgili beyanı bağımsız kayıtla karşılaştırmak", "Yüksek kâr vaadini doğrulama saymak", "Şirketin büyüklüğünü teminat kabul etmek")
            },
            "Bir fonun korunacağına ilişkin açıklama ile fonların gerçek kullanımına dair kayıt ayrıdır.",
            "28 Mart 2024'te Bankman-Fried 25 yıl hapse, üç yıl denetime ve mali yaptırıma mahkûm edildi. Bu dosya o tarihli resmî hükmü esas alır. [1, 2]",
            new Kaynak[]
            {
                new("[1] ABD Adalet Bakanlığı — FTX hükmü", "https://www.justice.gov/usao-sdny/pr/samuel-bankman-fried-sentenced-25-years-prison"),
                new("[2] ABD Adalet Bakanlığı — olay ve karar", "https://www.justice.gov/archives/opa/pr/samuel-bankman-fried-sentenced-25-years-his-orchestration-multiple-fraudulent-schemes")
            }
        ),
        new(
            "gercek-hanssen-2002",
            "Robert Hanssen — kurum içi casusluk", 3,
            """
            OLAY / ABD
            FBI'ın eski ajanı Robert Hanssen hakkında gizli bilgilerin yabancı bir devlete verilmesiyle ilgili casusluk soruşturması yürütüldü. [1]

            BELGE 1 — İlk odak
            FBI ve CIA soruşturmanın ilk aşamalarında farklı bir görevli üzerinde yoğunlaşmıştı. Bu odak daha sonra yanlış olduğu anlaşılan bir varsayımdı.

            BELGE 2 — Belgesel dönüm noktası
            2000'de elde edilen orijinal yabancı kaynak belgeleri, gerçek bilgi sızıntısıyla Hanssen arasında bağlantı kurulmasını sağladı.

            BELGE 3 — Yargılama
            Hanssen 2001'de casusluk suçlamalarıyla karşılaştı. Daha sonra hakkında hüküm verildi. Bu özet, soruşturma teknikleri değil, varsayımın doğrulanmış belgeyle sınanması üzerinde durur.
            """,
            new Soru[]
            {
                S("1. Soruşturmada önemli dönüm noktası hangisiydi?", "Orijinal belgelerin elde edilip değerlendirilmesi", "İlk varsayımın sorgulanmadan kabul edilmesi", "Bir sanat tacirinin tablo satması"),
                S("2. İlk soruşturma odağı neden önemlidir?", "Yanlış kişiye odaklanmanın düzeltilebileceğini gösterir", "Tüm şüphelerin kesin kanıt olduğunu gösterir", "Belge incelemesini gereksiz kılar"),
                S("3. Dava hangi suç türüyle ilişkiliydi?", "Casusluk", "Sahte sporcu imzası", "Eser iadesi")
            },
            "İlk teoriye bağlanmak yerine yeni ve doğrulanabilir belgeleri incelemek gerekir.",
            "FBI'ın dava tarihçesine göre Hanssen 10 Mayıs 2002'de şartlı tahliye olmaksızın ömür boyu hapis cezası aldı. [1]",
            new Kaynak[]
            {
                new("[1] FBI — Robert Hanssen dava tarihçesi", "https://www.fbi.gov/history/cases-and-criminals/robert-hanssen")
            }
        )
    };

    private readonly ListBox vakaListesi, kaynakListesi;
    private readonly TextBox dosyaMetni;
    private readonly Label bilgi, durum;
    private readonly Label[] soruEtiketleri = new Label[3];
    private readonly ComboBox[] cevaplar = new ComboBox[3];
    private readonly Button cevapla, ipucu, rapor, kaynakAc, dosyaAc;

    private GercekVaka? aktif;
    private bool ipucuKullanildi, tamamlandi;
    private string raporMetni = "";

    private readonly bool kariyerModu;

    public static string[] KariyerSecimiOlustur() =>
        Vakalar.GroupBy(v => v.Seviye)
            .SelectMany(g => Veritabani.KariyerDosyalariSec(
                g.Select(v => v.Id), 2)).ToArray();

    public static (string Id, string Ad, int Seviye)[] ArsivDosyalari(int seviye) =>
        Vakalar.Where(v => v.Seviye <= Veritabani.AcikSeviye &&
                           (seviye == 0 || v.Seviye == seviye))
            .Select(v => (v.Id, v.Ad, v.Seviye)).ToArray();

    public FrmGercekVakalar(string[]? kariyerIds = null, bool kariyerPuani = true)
    {
        kariyerModu = kariyerIds != null && kariyerPuani;
        var gorunenVakalar = kariyerIds != null
            ? Vakalar.Where(v => kariyerIds!.Contains(v.Id)).ToArray()
            : Vakalar;
        Tema.FormKur(this, kariyerModu ? "Gerçek Kariyer Dosyaları" : "Gerçek Suç Dosyaları", 1000, 680);

        var canli = Tema.Buton("CANLI HABER DOSYALARI", 735, 18, 240, 35, false);
        canli.Click += (s, e) =>
        {
            using var f = new FrmCanliIstihbarat(false, Veritabani.AcikSeviye);
            f.ShowDialog(this);
        };

        Controls.Add(Tema.Etiket(kariyerModu ? "GERÇEK KARİYER DOSYALARI" : "GERÇEK SUÇ DOSYALARI", 25, 18, 690, 38, true));
        Controls.Add(canli);
        Controls.Add(Tema.Etiket($"LEVEL {Veritabani.AcikSeviye} • DOSYALAR ({gorunenVakalar.Length})", 25, 59, 290, 28, true));
        Controls.Add(Tema.Etiket("OLAY VE BELGE ÖZETLERİ", 335, 59, 640, 28, true));

        var arama = Tema.Kutu(25, 91, 176, 28);
        arama.PlaceholderText = "Vaka adı ara...";
        var seviyeFiltre = Tema.Secim(207, 91, 108);
        seviyeFiltre.Items.AddRange(new object[] { "Tümü", "Level 1", "Level 2", "Level 3" });
        seviyeFiltre.SelectedIndex = 0;
        vakaListesi = Tema.Liste(25, 128, 290, 128);
        Controls.AddRange(new Control[] { arama, seviyeFiltre });
        dosyaAc = Tema.Buton("DOSYAYI AÇ", 25, 266, 290, 42);
        bilgi = Tema.Etiket("Arşivden bir vaka seç. Zorluklar kariyer seviyene bağlıdır.", 25, 319, 290, 65);

        kaynakListesi = Tema.Liste(25, 416, 290, 105);
        kaynakAc = Tema.Buton("KAYNAĞI TARAYICIDA AÇ", 25, 530, 290, 36, false);
        ipucu = Tema.Buton("İPUCU AL (-50 XP)", 25, 574, 290, 38, false);
        rapor = Tema.Buton("GERÇEK VAKA RAPORU (TXT)", 25, 620, 290, 38, false);

        dosyaMetni = Tema.Kutu(335, 91, 640, 246, true);
        dosyaMetni.ReadOnly = true;
        dosyaMetni.Text =
            "Bu arşiv gerçek ve sonuçlanmış olayların yayımlanmış kayıtlarından hazırlanmıştır.\r\n\r\n" +
            "Metinler Türkçe özetlerdir, özgün polis tutanaklarının tamamı değildir. " +
            "Yanlış cevap seçenekleri yalnızca oyun amacıyla oluşturulmuştur.\r\n\r\n" +
            "Her vakada kaynakları tarayıcıda açabilir ve doğrulanmış bilgiyi inceleyebilirsin.";

        for (int i = 0; i < 3; i++)
        {
            int y = 348 + 74 * i;
            soruEtiketleri[i] = Tema.Etiket($"Soru {i + 1}", 335, y, 640, 45);
            cevaplar[i] = Tema.Secim(335, y + 45, 640);
            cevaplar[i].DropDownWidth = 850;
            cevaplar[i].Enabled = false;

            Controls.Add(soruEtiketleri[i]);
            Controls.Add(cevaplar[i]);
        }

        cevapla = Tema.Buton("İNCELEMEYİ TAMAMLA", 335, 578, 640, 42);
        durum = Tema.Etiket("Dosyayı açarak başlayabilirsin.", 335, 628, 640, 36);

        Controls.AddRange(new Control[]
        {
            vakaListesi, dosyaAc, bilgi, kaynakListesi, kaynakAc, ipucu, rapor,
            dosyaMetni, cevapla, durum,
            Tema.Etiket("DOĞRULANABİLİR KAYNAKLAR", 25, 389, 290, 28)
        });

        cevapla.Enabled = false;
        ipucu.Enabled = false;
        rapor.Enabled = false;
        kaynakAc.Enabled = false;

        dosyaAc.Click += (s, e) => DosyaAc();
        vakaListesi.DoubleClick += (s, e) => DosyaAc();
        kaynakAc.Click += (s, e) => KaynakGoster();
        kaynakListesi.DoubleClick += (s, e) => KaynakGoster();
        ipucu.Click += (s, e) => IpucuGoster();
        cevapla.Click += (s, e) => Sonuclandir();
        rapor.Click += (s, e) => RaporKaydet();

        vakaListesi.SelectedIndexChanged += (s, e) =>
        {
            if (vakaListesi.SelectedItem is GercekVaka v)
            {
                dosyaAc.Enabled = v.Seviye <= Veritabani.AcikSeviye;
                bilgi.Text = dosyaAc.Enabled
                    ? $"Seviye {v.Seviye} • Dosya açık"
                    : $"Önce kariyer modunda Level {v.Seviye} seviyesini aç.";
            }
        };
        void AramayiYenile()
        {
            int secilenSeviye = Math.Max(0, seviyeFiltre.SelectedIndex);
            string sorgu = arama.Text.Trim();
            var kultur = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
            var onceki = vakaListesi.SelectedItem as GercekVaka;
            var sonuc = gorunenVakalar.Where(v =>
                (secilenSeviye == 0 || v.Seviye == secilenSeviye) &&
                kultur.CompareInfo.IndexOf(v.Ad, sorgu,
                    System.Globalization.CompareOptions.IgnoreCase) >= 0)
                .OrderBy(v => v.Seviye).ToArray();

            vakaListesi.BeginUpdate();
            try
            {
                vakaListesi.Items.Clear();
                vakaListesi.Items.AddRange(sonuc.Cast<object>().ToArray());
                int index = onceki == null ? -1 : Array.FindIndex(sonuc, v => v.Id == onceki.Id);
                if (sonuc.Length > 0)
                    vakaListesi.SelectedIndex = index >= 0 ? index : 0;
                else
                {
                    dosyaAc.Enabled = false;
                    bilgi.Text = "Aramaya uygun vaka bulunamadı.";
                }
            }
            finally { vakaListesi.EndUpdate(); }
        }

        arama.TextChanged += (s, e) => AramayiYenile();
        seviyeFiltre.SelectedIndexChanged += (s, e) => AramayiYenile();
        AramayiYenile();
    }

    private void DosyaAc()
    {
        if (vakaListesi.SelectedItem is not GercekVaka vaka) return;
        if (vaka.Seviye > Veritabani.AcikSeviye)
        {
            MessageBox.Show("Bu vaka için önce kariyer seviyesini açmalısın.");
            return;
        }

        aktif = vaka;
        tamamlandi = false;
        ipucuKullanildi = false;
        raporMetni = "";

        dosyaMetni.Text = vaka.Dosya.ReplaceLineEndings("\r\n");
        dosyaMetni.SelectionStart = 0;
        dosyaMetni.ScrollToCaret();

        kaynakListesi.Items.Clear();
        kaynakListesi.Items.AddRange(vaka.Kaynaklar.Cast<object>().ToArray());
        kaynakListesi.SelectedIndex = 0;

        for (int i = 0; i < 3; i++)
        {
            soruEtiketleri[i].Text = vaka.Sorular[i].Metin;
            cevaplar[i].Items.Clear();
            string[] secenekler = vaka.Sorular[i].Secenekler.ToArray();
            Karistir(secenekler);
            cevaplar[i].Items.AddRange(secenekler.Cast<object>().ToArray());
            cevaplar[i].SelectedIndex = -1;
            cevaplar[i].Enabled = true;
        }

        kaynakAc.Enabled = true;
        cevapla.Enabled = true;
        ipucu.Enabled = true;
        ipucu.Text = "İPUCU AL (-50 XP)";
        rapor.Enabled = false;
        durum.ForeColor = Color.Gainsboro;
        durum.Text = $"{vaka.Ad} • Belgeleri incele ve üç soruyu yanıtla.";
    }

    private static void Karistir(string[] dizi)
    {
        for (int i = dizi.Length - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (dizi[i], dizi[j]) = (dizi[j], dizi[i]);
        }
    }

    private void IpucuGoster()
    {
        if (aktif == null || tamamlandi || ipucuKullanildi) return;
        ipucuKullanildi = true;
        ipucu.Enabled = false;
        ipucu.Text = "İPUCU KULLANILDI";
        MessageBox.Show(aktif.Ipucu, "Arşiv inceleme notu");
    }

    private void KaynakGoster()
    {
        if (kaynakListesi.SelectedItem is not Kaynak kaynak)
        {
            MessageBox.Show("Önce bir kaynak seç.");
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo(kaynak.Adres) { UseShellExecute = true });
        }
        catch (Exception ex) { Tema.Hata(ex); }
    }

    private void Sonuclandir()
    {
        if (aktif == null || tamamlandi) return;
        if (cevaplar.Any(c => c.SelectedItem == null))
        {
            MessageBox.Show("Üç sorunun da cevabını seç.");
            return;
        }

        GercekVaka vaka = aktif;
        string[] secilen = cevaplar.Select(c => (string)c.SelectedItem!).ToArray();

        // Mevcut kayıt yöntemi ilk iki doğru cevabı başarı,
        // üçüncü doğru cevabı bonus olarak kabul eder.
        // Aşağıdaki VakaModel yalnızca sonuç kaydı için bir adaptördür.
        // Gerçek kişileri kurgusal şüpheli olarak göstermez.
        var model = new VakaModel(
            vaka.Id, "Gerçek: " + vaka.Ad, vaka.Seviye, kariyerModu, vaka.Dosya,
            Array.Empty<SupheliModel>(),
            Array.Empty<DelilModel>(),
            vaka.Sorular[2].Secenekler,
            vaka.Sorular[0].Dogru,
            vaka.Sorular[1].Dogru,
            vaka.Sorular[2].Dogru,
            vaka.Ipucu, vaka.Sonuc,
            null);

        cevapla.Enabled = false;

        try
        {
            KararSonucu sonuc = Veritabani.SonucKaydet(
                model, secilen[0], secilen[1], secilen[2], ipucuKullanildi);

            tamamlandi = true;
            ipucu.Enabled = false;

            int dogruSayisi = 0;
            var sb = new StringBuilder();

            sb.AppendLine("SUÇ DOSYASI — GERÇEK VAKA İNCELEME RAPORU");
            sb.AppendLine($"Vaka: {vaka.Ad}");
            sb.AppendLine($"Oyuncu: {Veritabani.AktifKullaniciAdi}");
            sb.AppendLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine();
            sb.AppendLine("OYUN CEVAPLARI");

            for (int i = 0; i < 3; i++)
            {
                bool dogru = secilen[i] == vaka.Sorular[i].Dogru;
                if (dogru) dogruSayisi++;

                sb.AppendLine(vaka.Sorular[i].Metin);
                sb.AppendLine($"Cevabın: {secilen[i]} ({(dogru ? "Doğru" : "Yanlış")})");
                sb.AppendLine("Doğru cevap: " + vaka.Sorular[i].Dogru);
                sb.AppendLine();
                cevaplar[i].Enabled = false;
            }

            sb.AppendLine($"Doğru: {dogruSayisi}/3");
            sb.AppendLine($"Oyun sonucu: {(sonuc.Basarili ? "Başarılı" : "Başarısız")}");
            sb.AppendLine($"Ham XP: {sonuc.HamPuan}");
            sb.AppendLine($"Hesaba işlenen XP: {sonuc.EklenenPuan}");
            sb.AppendLine($"Toplam XP: {Veritabani.ToplamPuan}");
            sb.AppendLine($"İpucu: {(ipucuKullanildi ? "Kullanıldı" : "Kullanılmadı")}");
            if (sonuc.Tekrar) sb.AppendLine("Bu vaka daha önce çözüldü; ek XP yok.");
            sb.AppendLine();

            sb.AppendLine(vaka.Sonuc);
            sb.AppendLine();
            sb.AppendLine("KAYNAKLAR");
            foreach (var k in vaka.Kaynaklar)
            {
                sb.AppendLine(k.Ad);
                sb.AppendLine(k.Adres);
            }
            sb.AppendLine();
            sb.AppendLine("Not: Bu bir eğitim amaçlı kaynak incelemesidir. Oyun cevapları bir yargı kararı değildir.");

            raporMetni = sb.ToString();
            dosyaMetni.Text = raporMetni.ReplaceLineEndings("\r\n");
            dosyaMetni.SelectionStart = 0;
            dosyaMetni.ScrollToCaret();

            durum.Text = $"{dogruSayisi}/3 doğru • Hesaba işlenen: {sonuc.EklenenPuan} XP";
            if (sonuc.SeviyeAcildi)
                durum.Text += $" • Level {Veritabani.AcikSeviye} açıldı!";
            durum.ForeColor = sonuc.Basarili ? Color.LightGreen : Color.Salmon;
            vakaListesi.Refresh();
            if (vakaListesi.SelectedItem is GercekVaka secili)
                dosyaAc.Enabled = secili.Seviye <= Veritabani.AcikSeviye;
            rapor.Enabled = true;
        }
        catch (Exception ex)
        {
            if (!tamamlandi) cevapla.Enabled = true;
            Tema.Hata(ex);
        }
    }

    private void RaporKaydet()
    {
        if (string.IsNullOrWhiteSpace(raporMetni)) return;
        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = "Gercek_Vaka_Raporu.txt",
            DefaultExt = "txt",
            AddExtension = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            File.WriteAllText(dialog.FileName, raporMetni, new UTF8Encoding(true));
            MessageBox.Show("Gerçek vaka raporu kaydedildi.");
        }
        catch (Exception ex) { Tema.Hata(ex); }
    }
}



