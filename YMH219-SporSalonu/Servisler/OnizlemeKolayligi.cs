using System.Runtime.InteropServices;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// .NET'in baskı önizleme penceresine eksik kısayolları ekler: Ctrl+teker ve Ctrl + / Ctrl − ile yakınlaştırma,
/// Ctrl+0 ile sayfa genişliği, teker ile kaydırma; pencere açılınca sayfa genişliğe sığdırılır.
/// </summary>
/// <remarks>
/// Önizleme açıkken bir ileti süzgeci (<see cref="IMessageFilter"/>) teker ve tuş iletilerini yakalar: önizleme
/// penceresinin kendi KeyDown/MouseWheel olayları her zaman tetiklenmiyor (odak araç çubuğunda ya da kaydırma
/// çubuğunda kalabiliyor). .NET 10'da önizlemenin kaydırma çubuğu ayrı bir alt denetim (VScrollBar) olduğu için
/// kaydırma, o çubuğun değeri değiştirilerek yapılır.
/// </remarks>
public static class OnizlemeKolayligi
{
    private const int WM_KEYDOWN = 0x0100;
    private const int WM_MOUSEWHEEL = 0x020A;
    private const int WM_VSCROLL = 0x0115;
    private const int SB_LINEUP = 0;
    private const int SB_LINEDOWN = 1;
    private const double EnAz = 0.25;
    private const double EnCok = 4.0;

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    /// <summary>
    /// Önizleme penceresine klavye ve teker kısayollarını bağlar. <paramref name="sayfaGenisligi"/> 1/100 inç
    /// cinsinden kâğıt genişliğidir (A4 dikey = 827).
    /// </summary>
    public static void Kur(PrintPreviewDialog onizleme, int sayfaGenisligi)
    {
        PrintPreviewControl alan = onizleme.PrintPreviewControl;
        Suzgec suzgec = new Suzgec(onizleme, alan, sayfaGenisligi);

        onizleme.Shown += (s, e) =>
        {
            GenisligeSigdir(alan, sayfaGenisligi);
            alan.Focus();
            Application.AddMessageFilter(suzgec);
        };
        onizleme.FormClosed += (s, e) => Application.RemoveMessageFilter(suzgec);
    }

    /// <summary>
    /// Önizleme açıkken uygulamanın ileti döngüsünde teker ve tuşları yakalar.
    /// </summary>
    private sealed class Suzgec(Form pencere, PrintPreviewControl alan, int sayfaGenisligi)
        : IMessageFilter
    {
        public bool PreFilterMessage(ref Message m)
        {
            // Önizleme kipli (ShowDialog) açık: süzgeç yalnız o açıkken takılı, uygulamanın öbür pencereleri girdi almaz.
            if (!pencere.Visible)
                return false;
            bool ctrl = (Control.ModifierKeys & Keys.Control) == Keys.Control;

            if (m.Msg == WM_MOUSEWHEEL)
            {
                // wParam'ın üst 16 biti tekerin dönüşü (120 = bir çentik, artı = yukarı).
                int delta = (short)((long)m.WParam >> 16);
                if (ctrl)
                    Yakinlastir(alan, delta > 0 ? 1.25 : 1 / 1.25);
                else
                    Kaydir(alan, delta);
                return true;
            }

            if (m.Msg == WM_KEYDOWN && ctrl)
            {
                Keys tus = (Keys)(int)m.WParam & Keys.KeyCode;
                if (tus is Keys.Add or Keys.Oemplus)
                    Yakinlastir(alan, 1.25);
                else if (tus is Keys.Subtract or Keys.OemMinus)
                    Yakinlastir(alan, 1 / 1.25);
                else if (tus is Keys.D0 or Keys.NumPad0)
                    GenisligeSigdir(alan, sayfaGenisligi);
                else
                    return false;
                return true;
            }
            return false;
        }
    }

    private static void Yakinlastir(PrintPreviewControl alan, double kat)
    {
        alan.Zoom = Math.Clamp(alan.Zoom * kat, EnAz, EnCok);
    }

    /// <summary>
    /// Sayfayı tekerin dönüşü kadar kaydırır: her çentik görünen yüksekliğin beşte biri.
    /// </summary>
    private static void Kaydir(PrintPreviewControl alan, int delta)
    {
        int centik = Math.Max(1, Math.Abs(delta) / 120);
        VScrollBar? cubuk = alan.Controls.OfType<VScrollBar>().FirstOrDefault();
        if (cubuk == null)
        {
            // Kaydırma çubuğu alt denetim değilse (eski .NET) denetimin kendisine satır kaydırma iletisi gider.
            IntPtr yon = delta > 0 ? SB_LINEUP : SB_LINEDOWN;
            for (int i = 0; i < centik * SystemInformation.MouseWheelScrollLines; i++)
                SendMessage(alan.Handle, WM_VSCROLL, yon, IntPtr.Zero);
            return;
        }
        if (!cubuk.Visible)
            return;
        int adim = Math.Max(cubuk.SmallChange, cubuk.LargeChange / 5) * centik;
        int enCok = Math.Max(cubuk.Minimum, cubuk.Maximum - cubuk.LargeChange + 1);
        cubuk.Value = Math.Clamp(cubuk.Value + (delta > 0 ? -adim : adim), cubuk.Minimum, enCok);
    }

    /// <summary>
    /// Yakınlaştırmayı, sayfa denetimin genişliğini (kaydırma çubuğu ve kenar payı hariç) dolduracak şekilde ayarlar.
    /// </summary>
    private static void GenisligeSigdir(PrintPreviewControl alan, int sayfaGenisligi)
    {
        double sayfaPx = sayfaGenisligi / 100.0 * alan.DeviceDpi;
        int kullanilabilir =
            alan.ClientSize.Width
            - SystemInformation.VerticalScrollBarWidth
            - alan.LogicalToDeviceUnits(40);
        if (sayfaPx > 0 && kullanilabilir > 0)
            alan.Zoom = Math.Clamp(kullanilabilir / sayfaPx, EnAz, EnCok);
    }
}
