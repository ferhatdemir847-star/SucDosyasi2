using System.Text;

namespace SucDosyasi;

public class FrmResult : Form
{
    readonly string raporMetni;
    public FrmResult(VakaModel vaka, KararSonucu sonuc, string kisi,string delil,string celiski,string notlar,bool ipucu)
    {
        Tema.FormKur(this,"Soruşturma sonuç raporu",715,505);
        string sonucText=sonuc.Basarili?"VAKA ÇÖZÜLDÜ":"VAKA ÇÖZÜLEMEDİ";
        var baslik=Tema.Etiket(sonucText,25,20,665,40,true);
        baslik.ForeColor=sonuc.Basarili?Color.LightGreen:Color.Salmon;
        raporMetni=$"""
            SUÇ DOSYASI: KAYIP GERÇEK — KURGUSAL OYUN RAPORU
            Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}
            Dedektif: {Veritabani.AktifKullaniciAdi}
            Vaka: {vaka.Ad} (Level {vaka.Seviye})
            Sonuç: {sonucText}

            Seçilen kişi: {kisi}
            Doğru kişi: {vaka.DogruSupheli}
            Seçilen delil: {delil}
            Doğru delil: {vaka.DogruDelil}
            Seçilen çelişki: {celiski}
            Doğru çelişki: {vaka.DogruCeliski}
            Açıklama: {vaka.Cozum}

            İpucu kullanıldı: {(ipucu?"Evet":"Hayır")}
            Ham oyun puanı: {sonuc.HamPuan} XP
            Hesaba işlenen puan: {sonuc.EklenenPuan} XP
            Toplam puan: {Veritabani.ToplamPuan} XP
            Rütbe: {Veritabani.RutbeGetir(Veritabani.ToplamPuan)}
            {(sonuc.Tekrar?"Bu vaka daha önce çözüldü; XP değişmedi.":"")}
            {(sonuc.SeviyeAcildi?"Yeni kariyer seviyesi açıldı!":"")}
            {(vaka.Haber==null?"":"Tema kaynağı (gerçek olayın çözümü değildir): "+vaka.Haber.Kaynak+" — "+vaka.Haber.Url)}

            Dedektif notları:
            {notlar}
            """;
        var rapor=Tema.Kutu(25,70,665,350,true);rapor.ReadOnly=true;rapor.Text=raporMetni.ReplaceLineEndings("\r\n");
        var kaydet=Tema.Buton("RAPORU TXT OLARAK KAYDET",25,433,325,48);
        var kapat=Tema.Buton("KARARGÂHA DÖN",365,433,325,48,false);
        kaydet.Click+=(s,e)=>{
            using var dlg=new SaveFileDialog{Filter="Metin dosyası (*.txt)|*.txt",FileName="Vaka_Raporu.txt",DefaultExt="txt",AddExtension=true};
            if(dlg.ShowDialog(this)!=DialogResult.OK)return;
            try{File.WriteAllText(dlg.FileName,raporMetni,new UTF8Encoding(true));MessageBox.Show("Rapor kaydedildi.");}
            catch(Exception ex){Tema.Hata(ex);}
        };
        kapat.Click+=(s,e)=>Close();
        Controls.AddRange(new Control[]{baslik,rapor,kaydet,kapat});
    }
}
