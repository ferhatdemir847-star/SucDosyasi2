namespace SucDosyasi;

public class FrmRegister : Form
{
    public FrmRegister()
    {
        Tema.FormKur(this,"Yeni dedektif kaydı",460,330);
        var k=Tema.Kutu(45,97,370); k.MaxLength=30;
        var s=Tema.Kutu(45,166,370); s.UseSystemPasswordChar=true; s.MaxLength=128;
        var tekrar=Tema.Kutu(45,224,370); tekrar.UseSystemPasswordChar=true; tekrar.MaxLength=128;
        var kaydet=Tema.Buton("KAYDI TAMAMLA",45,269,370,40);
        Controls.AddRange(new Control[]{Tema.Etiket("YENİ DEDEKTİF",45,20,370,35,true),
            Tema.Etiket("Kod adı (3–30 karakter)",45,68,370,25),k,Tema.Etiket("Şifre (en az 8 karakter)",45,136,370,25),
            s,Tema.Etiket("Şifreyi tekrar yaz",45,197,370,25),tekrar,kaydet});
        AcceptButton=kaydet;
        kaydet.Click+=(sender,e)=>{
            if(s.Text!=tekrar.Text){MessageBox.Show("Şifreler eşleşmiyor.");return;}
            try
            {
                if(!Veritabani.Kayit(k.Text,s.Text)){MessageBox.Show("Bu kod adı zaten kullanılıyor.");return;}
                MessageBox.Show("Kayıt oluşturuldu. Giriş yapabilirsiniz.");Close();
            }
            catch(ArgumentException ex){MessageBox.Show(ex.Message);}
            catch(Exception ex){Tema.Hata(ex);}
        };
    }
}
