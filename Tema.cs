using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SucDosyasi;

internal static class Tema
{
    internal static readonly Color
        Zemin = Color.FromArgb(20, 20, 25),
        Panel = Color.FromArgb(33, 33, 42),
        Vurgu = Color.FromArgb(157, 27, 43),
        Altin = Color.FromArgb(221, 190, 110);

    internal static void FormKur(
        Form f, string baslik, int w, int h)
    {
        f.Text = baslik;
        f.ClientSize = new Size(w, h);
        f.StartPosition = FormStartPosition.CenterScreen;
        f.BackColor = Zemin;
        f.ForeColor = Color.Gainsboro;
        f.Font = new Font("Segoe UI", 10);
        f.AutoScaleMode = AutoScaleMode.Font;

        f.FormBorderStyle = FormBorderStyle.Sizable;
        f.MaximizeBox = true;
        f.MinimizeBox = true;
        f.MinimumSize = f.Size;
        f.AutoScroll = false;

        DinamikBoyutlandirma(f);
    }

    // OTOMATİK BOYUTLANDIRMA SİSTEMİ

    private sealed class KontrolBilgisi
    {
        public Control Kontrol { get; }
        public Rectangle Konum { get; }
        public Font YaziTipi { get; }
        public Font? YeniFont { get; set; }
        public bool AnaKontrol { get; }

        public KontrolBilgisi(Control kontrol, bool ana)
        {
            Kontrol = kontrol;
            Konum = kontrol.Bounds;
            YaziTipi = kontrol.Font;
            AnaKontrol = ana;
        }
    }

    private static void DinamikBoyutlandirma(Form f)
    {
        var kontroller = new List<KontrolBilgisi>();
        Size ilkBoyut = Size.Empty;
        bool hazir = false;

        void KontrolleriKaydet(Control parent, bool ana)
        {
            foreach (Control kontrol in parent.Controls)
            {
                // Menü normal şekilde üst kenarda kalır.
                if (kontrol is MenuStrip ||
                    kontrol.Dock != DockStyle.None)
                    continue;

                kontroller.Add(
                    new KontrolBilgisi(kontrol, ana));

                // Panel içerisindeki kontrolleri de kaydet.
                if (kontrol is System.Windows.Forms.Panel)
                {
                    KontrolleriKaydet(kontrol, false);
                }
            }
        }

        void Boyutlandir()
        {
            if (!hazir ||
                f.WindowState == FormWindowState.Minimized ||
                ilkBoyut.Width == 0 ||
                ilkBoyut.Height == 0)
                return;

            float yatay =
                (float)f.ClientSize.Width / ilkBoyut.Width;

            float dikey =
                (float)f.ClientSize.Height / ilkBoyut.Height;

            float oran = Math.Min(yatay, dikey);

            if (oran <= 0)
                return;

            // İçeriği ekrana ortala.
            int boslukX = (int)(
                (f.ClientSize.Width -
                ilkBoyut.Width * oran) / 2);

            int boslukY = (int)(
                (f.ClientSize.Height -
                ilkBoyut.Height * oran) / 2);

            f.SuspendLayout();

            try
            {
                foreach (var bilgi in kontroller)
                {
                    Control c = bilgi.Kontrol;

                    if (c.IsDisposed)
                        continue;

                    Rectangle r = bilgi.Konum;

                    Font yeniFont = new Font(
                        bilgi.YaziTipi.FontFamily,
                        Math.Max(
                            8f,
                            bilgi.YaziTipi.Size * oran),
                        bilgi.YaziTipi.Style,
                        bilgi.YaziTipi.Unit);

                    Font? eskiFont = bilgi.YeniFont;

                    c.Font = yeniFont;
                    bilgi.YeniFont = yeniFont;
                    eskiFont?.Dispose();

                    c.SetBounds(
                        (int)(r.X * oran) +
                        (bilgi.AnaKontrol ? boslukX : 0),

                        (int)(r.Y * oran) +
                        (bilgi.AnaKontrol ? boslukY : 0),

                        Math.Max(1, (int)(r.Width * oran)),
                        Math.Max(1, (int)(r.Height * oran))
                    );
                }
            }
            finally
            {
                f.ResumeLayout();
            }
        }

        f.Load += (s, e) =>
        {
            ilkBoyut = f.ClientSize;

            KontrolleriKaydet(f, true);

            hazir = true;
        };

        f.Resize += (s, e) =>
        {
            Boyutlandir();
        };

        f.Disposed += (s, e) =>
        {
            foreach (var bilgi in kontroller)
                bilgi.YeniFont?.Dispose();
        };
    }

    // ETİKET

    internal static Label Etiket(
        string metin, int x, int y,
        int w, int h, bool baslik = false)
    {
        return new Label
        {
            Text = metin,
            Bounds = new Rectangle(x, y, w, h),

            ForeColor = baslik
                ? Altin
                : Color.Gainsboro,

            Font = new Font(
                "Segoe UI",
                baslik ? 14 : 10,
                baslik
                    ? FontStyle.Bold
                    : FontStyle.Regular)
        };
    }

    // BUTON

    internal static Button Buton(
        string metin, int x, int y,
        int w, int h, bool ana = true)
    {
        var b = new Button
        {
            Text = metin,
            Bounds = new Rectangle(x, y, w, h),
            FlatStyle = FlatStyle.Flat,
            BackColor = ana ? Vurgu : Panel,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };

        b.FlatAppearance.BorderColor =
            Color.FromArgb(65, 65, 75);

        return b;
    }

    // TEXTBOX

    internal static TextBox Kutu(
        int x, int y, int w,
        int h = 28, bool cokSatir = false)
    {
        return new TextBox
        {
            Bounds = new Rectangle(x, y, w, h),
            Multiline = cokSatir,
            BackColor = Panel,
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,

            ScrollBars = cokSatir
                ? ScrollBars.Vertical
                : ScrollBars.None
        };
    }

    // COMBOBOX

    internal static ComboBox Secim(
        int x, int y, int w)
    {
        return new ComboBox
        {
            Location = new Point(x, y),
            Width = w,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = Panel,
            ForeColor = Color.White,
            DropDownWidth = w
        };
    }

    // LISTBOX

    internal static ListBox Liste(
        int x, int y, int w, int h)
    {
        return new ListBox
        {
            Bounds = new Rectangle(x, y, w, h),
            BackColor = Panel,
            ForeColor = Color.White,
            HorizontalScrollbar = true,
            IntegralHeight = false
        };
    }

    // HATA MESAJI

    internal static void Hata(Exception ex)
    {
        MessageBox.Show(
            "İşlem tamamlanamadı: " + ex.Message,
            "Hata",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}