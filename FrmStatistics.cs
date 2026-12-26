using System.Data;
using System.Windows.Forms.DataVisualization.Charting;

namespace SucDosyasi;

public class FrmStatistics : Form
{
    public FrmStatistics()
    {
        Tema.FormKur(this,"Dedektif performansı ve vaka geçmişi",900,590);
        var gecmis=Veritabani.Gecmis();
        int basari=gecmis.Count(g=>g.Basarili);
        var baslik=Tema.Etiket("DEDEKTİF PERFORMANSI",25,15,850,38,true);
        var info=Tema.Etiket($"Toplam XP: {Veritabani.ToplamPuan}  |  Oyun: {gecmis.Count}  |  Başarı: {(gecmis.Count==0?0:100.0*basari/gecmis.Count):0.#}%  |  Rütbe: {Veritabani.RutbeGetir(Veritabani.ToplamPuan)}",25,57,850,35);
        var chart=new Chart {Bounds=new Rectangle(25,100,850,235),BackColor=Tema.Panel};
        var area=new ChartArea("MainArea"){BackColor=Tema.Panel};
        area.AxisX.LabelStyle.ForeColor=Color.White;area.AxisY.LabelStyle.ForeColor=Color.White;
        area.AxisX.LineColor=Color.Gray;area.AxisY.LineColor=Color.Gray;
        area.AxisX.MajorGrid.Enabled=false;area.AxisY.MajorGrid.LineColor=Color.FromArgb(65,65,75);
        area.AxisX.Title="Son 20 oyun";area.AxisY.Title="Hesaba işlenen XP";
        area.AxisX.TitleForeColor=Color.White;area.AxisY.TitleForeColor=Color.White;
        chart.ChartAreas.Add(area);
        var seri=new Series("Puan"){ChartType=SeriesChartType.Column,ChartArea="MainArea",Color=Color.Crimson};
        chart.Series.Add(seri);
        int sayac=Math.Max(0,gecmis.Count-20);
        foreach(var g in gecmis.Skip(sayac))
        {
            int index=seri.Points.AddXY(++sayac,g.Puan);seri.Points[index].Color=g.Puan>0?Color.SeaGreen:g.Puan<0?Color.IndianRed:Color.Gray;
            seri.Points[index].ToolTip=$"{g.VakaAdi}: {g.Puan} XP";
        }
        var dt=new DataTable();dt.Columns.Add("Vaka Adı");dt.Columns.Add("XP",typeof(int));dt.Columns.Add("Durum");dt.Columns.Add("Tarih");
        foreach(var g in gecmis)dt.Rows.Add(g.VakaAdi,g.Puan,g.Basarili?"Çözüldü":"Başarısız",g.Tarih);
        var tablo=new DataGridView{Bounds=new Rectangle(25,349,850,210),BackgroundColor=Tema.Panel,
            AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,ReadOnly=true,AllowUserToAddRows=false,
            AllowUserToDeleteRows=false,RowHeadersVisible=false,DataSource=dt,EnableHeadersVisualStyles=false};
        tablo.DefaultCellStyle.BackColor=Tema.Panel;tablo.DefaultCellStyle.ForeColor=Color.White;
        tablo.ColumnHeadersDefaultCellStyle.BackColor=Tema.Vurgu;tablo.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        Controls.AddRange(new Control[]{baslik,info,chart,tablo});
        if(gecmis.Count==0)Controls.Add(Tema.Etiket("Henüz vaka sonucu yok. Bir vaka oynadığında grafik oluşacak.",25,561,850,27));
    }
}
