namespace SucDosyasi;

public class FrmLogin : Form
{
    readonly TextBox txtKullanici, txtSifre;
    public FrmLogin()
    {
        Tema.FormKur(this,"Suç Dosyası: Kayıp Gerçek — Giriş",460,365);
        StartPosition=FormStartPosition.CenterScreen;
        txtKullanici=Tema.Kutu(50,110,360); txtKullanici.MaxLength=30;
        txtSifre=Tema.Kutu(50,180,360); txtSifre.UseSystemPasswordChar=true; txtSifre.MaxLength=128;
        var giris=Tema.Buton("DOSYALARA ERİŞ",50,235,360,44);
        var kayit=Tema.Buton("Yeni dedektif kaydı",50,290,360,36,false);
        Controls.AddRange(new Control[]{Tema.Etiket("SUÇ DOSYASI • KAYIP GERÇEK",50,28,370,38,true),
            Tema.Etiket("Dedektif kod adı",50,83,360,25),txtKullanici,Tema.Etiket("Erişim şifresi",50,153,360,25),
            txtSifre,giris,kayit});
        AcceptButton=giris;
        kayit.Click+=(s,e)=>{using var f=new FrmRegister(); f.ShowDialog(this);};
        giris.Click+=(s,e)=>Giris();
    }
    private void Giris()
    {
        if (string.IsNullOrWhiteSpace(txtKullanici.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
        { MessageBox.Show("Kod adı ve şifreyi yazın."); return; }
        try
        {
            if (!Veritabani.Giris(txtKullanici.Text,txtSifre.Text))
            { MessageBox.Show("Hatalı kod adı veya şifre."); return; }
            txtSifre.Clear();
            Hide();
            try { using var ana = new FrmMain(); ana.ShowDialog(); }
            finally { Veritabani.Cikis(); Show(); Activate(); }
        }
        catch(Exception ex){Tema.Hata(ex);}
    }
}
