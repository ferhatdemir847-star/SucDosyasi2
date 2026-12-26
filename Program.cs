namespace SucDosyasi;
internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Contains("--test"))
        {
            try { OzTest.Calistir(); MessageBox.Show("Öz testler başarılı: şifre, RSS ayrıştırma, vaka tutarlılığı ve JSON."); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Öz test hatası"); Environment.ExitCode = 1; }
            return;
        }
        try { Veritabani.VeritabaniOlustur(); }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı açılamadı: " + ex.Message, "Başlatma hatası");
            return;
        }
        Application.Run(new FrmLogin());
    }
}
