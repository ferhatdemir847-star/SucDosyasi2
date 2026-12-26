namespace SucDosyasi;

public class FrmCases : Form
{
    public FrmCases()
    {
        Tema.FormKur(this,"Vaka dosyaları",780,330);
        Controls.Add(Tema.Etiket("KARİYER DOSYALARI",25,20,730,35,true));
        foreach(var v in VakaUretici.KariyerVakalar())
        {
            int x=25+(v.Seviye-1)*250;
            var p=new Panel{Bounds=new Rectangle(x,70,230,225),BackColor=Tema.Panel};
            bool acik=v.Seviye<=Veritabani.AcikSeviye;
            var b=Tema.Buton(acik?"DOSYAYI AÇ":"KİLİTLİ",12,170,206,40);b.Enabled=acik;
            p.Controls.AddRange(new Control[]{Tema.Etiket($"LEVEL {v.Seviye}\n{v.Ad}",12,12,206,65,true),
                Tema.Etiket(v.Ozet,12,85,206,79),b});Controls.Add(p);
            b.Click+=(s,e)=>{try{using var f=new FrmInvestigation(v);f.ShowDialog(this);Close();}catch(Exception ex){Tema.Hata(ex);}};
        }
    }
}
