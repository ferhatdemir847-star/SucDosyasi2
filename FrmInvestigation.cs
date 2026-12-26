namespace SucDosyasi;

public class FrmInvestigation : Form
{
    readonly VakaModel vaka;
    readonly ComboBox cmbSupheli,cmbKritikDelil,cmbCeliski;
    readonly TextBox notlar;
    readonly Button karar;
    bool ipucuKullanildi, tamamlandi;
    public FrmInvestigation(VakaModel vaka)
    {
        this.vaka=vaka;
        if(vaka.Seviye>Veritabani.AcikSeviye)throw new InvalidOperationException("Vaka kilitli.");
        Tema.FormKur(this,"Soruşturma Odası — "+vaka.Ad,970,660);
        var baslik=Tema.Etiket($"LEVEL {vaka.Seviye} • {vaka.Ad}",25,16,920,35,true);
        var ozet=Tema.Etiket(vaka.Ozet,25,56,920,50);
        var kaynak=Tema.Etiket(vaka.Haber==null?"Tamamen kurgusal vaka.":$"Tamamen kurgusal vaka • Tema: {vaka.Haber.Kategori} • RSS: {vaka.Haber.Kaynak}",25,107,920,30);
        var ifade=Tema.Kutu(25,170,440,213,true);ifade.ReadOnly=true;
        ifade.Text=string.Join("\r\n\r\n",vaka.Supheliler.Select(s=>$"{s.Kod}\r\n{s.Ifade}"));
        var delil=Tema.Kutu(480,170,465,213,true);delil.ReadOnly=true;
        delil.Text=string.Join("\r\n\r\n",vaka.Deliller.Select(d=>d.ToString()));
        notlar=Tema.Kutu(25,415,440,91,true);notlar.PlaceholderText="Kendi soruşturma notların…";
        var ipucu=Tema.Buton("EK İPUCU AL (-50 XP)",25,515,440,38,false);
        ipucu.Click+=(s,e)=>{
            ipucuKullanildi=true;ipucu.Enabled=false;ipucu.Text="İPUCU KULLANILDI";
            MessageBox.Show(vaka.Ipucu,"İstihbarat notu");
        };
        cmbSupheli=Tema.Secim(480,415,465);
        cmbSupheli.Items.AddRange(vaka.Supheliler.Select(s=>s.Kod).Cast<object>().ToArray());
        cmbKritikDelil=Tema.Secim(480,477,465);
        cmbKritikDelil.Items.AddRange(vaka.Deliller.Select(d=>d.Kod).Cast<object>().ToArray());
        cmbCeliski=Tema.Secim(480,540,465); cmbCeliski.DropDownWidth=700;
        cmbCeliski.Items.AddRange(vaka.Celiskiler.Cast<object>().ToArray());
        karar=Tema.Buton("KARAR VER VE DOSYAYI KAPAT",25,595,920,45);
        karar.Click+=(s,e)=>KararVer();
        Controls.AddRange(new Control[]{baslik,ozet,kaynak,
            Tema.Etiket("ŞÜPHELİ İFADELERİ",25,140,440,30,true),ifade,
            Tema.Etiket("DELİL PANOSU",480,140,465,30,true),delil,
            Tema.Etiket("DEDEKTİF NOT DEFTERİ",25,385,440,30),notlar,ipucu,
            Tema.Etiket("1. Sorumlu kişi",480,387,465,28),cmbSupheli,
            Tema.Etiket("2. Kesin kanıtın kodu",480,449,465,28),cmbKritikDelil,
            Tema.Etiket("3. İfadelerdeki çelişki",480,512,465,28),cmbCeliski,karar});
        if(vaka.Haber!=null)
        {
            var detay=Tema.Buton("Haber kaynağı",25,556,440,30,false);
            detay.Click+=(s,e)=>MessageBox.Show($"Gerçek haber yalnızca tema kaynağıdır; soruşturma bu haberle ilgili değildir.\r\n\r\n{vaka.Haber.Baslik}\r\n{vaka.Haber.Url}\r\n{vaka.Haber.Tarih}", "RSS kaynağı");
            Controls.Add(detay);
        }
    }
    private void KararVer()
    {
        if(tamamlandi)return;
        if(cmbSupheli.SelectedItem is not string kisi || cmbKritikDelil.SelectedItem is not string delil ||
            cmbCeliski.SelectedItem is not string celiski)
        {MessageBox.Show("Üç karar alanını da doldurun.");return;}
        karar.Enabled=false;
        try
        {
            // Kaydetme tek noktada ve transaction içinde; ikinci tıklamada tekrar kayıt yok.
            var sonuc=Veritabani.SonucKaydet(vaka,kisi,delil,celiski,ipucuKullanildi);
            tamamlandi=true;
            using var f=new FrmResult(vaka,sonuc,kisi,delil,celiski,notlar.Text,ipucuKullanildi);
            f.ShowDialog(this);Close();
        }
        catch(Exception ex){Tema.Hata(ex); if(tamamlandi)Close();else karar.Enabled=true;}
    }
}
