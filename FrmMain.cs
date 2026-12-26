namespace SucDosyasi;

public class FrmMain : Form
{
    readonly Label kimlik;
    private string[]? oturumVakalar;

    public FrmMain()
    {
        Tema.FormKur(this, "Suç Dosyası — Ana Karargâh", 790, 525);
        var menu = new MenuStrip { BackColor = Tema.Panel, ForeColor = Color.White };
        var vakalar = new ToolStripMenuItem("Kariyer dosyaları");
        var canli = new ToolStripMenuItem("Canlı istihbarat");
        var gercekMenu = new ToolStripMenuItem("Gerçek suç arşivi");
        var grafik = new ToolStripMenuItem("Başarı grafikleri");
        var cikis = new ToolStripMenuItem("Oturumu kapat");
        menu.Items.AddRange(new ToolStripItem[] { vakalar, canli, gercekMenu, grafik, cikis });
        MainMenuStrip = menu;

        var icerik = new Panel { Size = new Size(790, 495), BackColor = Tema.Zemin };
        var kart = new Panel { Bounds = new Rectangle(30, 48, 730, 155), BackColor = Tema.Panel };
        kimlik = Tema.Etiket("", 20, 16, 680, 123);
        kimlik.Font = new Font("Consolas", 12, FontStyle.Bold);
        kart.Controls.Add(kimlik);
        var kariyer = Tema.Buton("GERÇEK KARİYER MODU", 30, 225, 350, 65);
        var haber = Tema.Buton("CANLI İSTİHBARAT", 410, 225, 350, 65);
        var rastgele = Tema.Buton("ÇEVRİMDIŞI VAKALAR", 30, 305, 350, 65, false);
        var ist = Tema.Buton("PERFORMANS VE GEÇMİŞ", 410, 305, 350, 65, false);
        var gercek = Tema.Buton("TÜM GERÇEK SUÇ DOSYALARI", 30, 385, 730, 55);

        icerik.Controls.AddRange(new Control[]{
            Tema.Etiket("DEDEKTİF KONTROL PANELİ",30,10,730,34,true),
            kart,kariyer,haber,rastgele,ist,gercek,
            Tema.Etiket("Gerçek kaynakları incele, delilleri değerlendir, raporunu oluştur.",30,450,730,30)
        });
        Controls.Add(icerik);
        Controls.Add(menu);
        menu.Dock = DockStyle.Top;
        menu.BringToFront();
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        void Ortala()
        {
            icerik.Location = new Point(
                Math.Max(0, (ClientSize.Width - icerik.Width) / 2),
                menu.Height + Math.Max(0, (ClientSize.Height - menu.Height - icerik.Height) / 2));
        }
        Resize += (s, e) => Ortala();
        Ortala();

        vakalar.Click += (s, e) => KariyerAc();
        kariyer.Click += (s, e) => KariyerAc();
        canli.Click += (s, e) => Ac(() => new FrmCanliIstihbarat(false));
        haber.Click += (s, e) => Ac(() => new FrmCanliIstihbarat(false));
        rastgele.Click += (s, e) => Ac(() => new FrmGercekVakalar());
        grafik.Click += (s, e) => Ac(() => new FrmStatistics());
        ist.Click += (s, e) => Ac(() => new FrmStatistics());
        cikis.Click += (s, e) => Close();
        gercek.Click += (s, e) => Ac(() => new FrmGercekVakalar());
        gercekMenu.Click += (s, e) => Ac(() => new FrmGercekVakalar());
        Yenile();
    }

    private void KariyerAc()
    {
        Ac(() =>
        {
            oturumVakalar ??= FrmGercekVakalar.KariyerSecimiOlustur();
            return new FrmGercekVakalar(oturumVakalar);
        });
    }

    private void Ac(Func<Form> olustur)
    {
        try { using var f = olustur(); f.ShowDialog(this); }
        catch (Exception ex) { Tema.Hata(ex); }
        Yenile();
    }

    private void Yenile() => kimlik.Text = $"GİZLİ EMNİYET KİMLİK KARTI\r\n\r\nDEDEKTİF : {Veritabani.AktifKullaniciAdi}\r\nRÜTBE    : {Veritabani.RutbeGetir(Veritabani.ToplamPuan)}\r\nPUAN     : {Veritabani.ToplamPuan} XP   |   LEVEL {Veritabani.AcikSeviye}";
}
