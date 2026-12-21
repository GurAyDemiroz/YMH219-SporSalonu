using System.Runtime.InteropServices;

namespace YMH219_SporSalonu.Servisler;

/// <summary>
/// .NET'in baskı önizleme penceresine eksik kısayolları ekler: Ctrl+teker ve Ctrl + / Ctrl − ile yakınlaştırma,
/// Ctrl+0 ile sayfa genişliği, teker ile kaydırma; pencere açılınca sayfa genişliğe sığdırılır.
/// </summary>
public static class OnizlemeKolayligi
{
    private const int WM_VSCROLL = 0x0115;
    private const int SB_LINEUP = 0;
    private const int SB_LINEDOWN = 1;
    private const double EnAz = 0.25;
    private const double EnCok = 4.0;

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    /// <summary>
    /// Önizleme penceresine klavye ve teker olaylarını bağlar. <paramref name="sayfaGenisligi"/> 1/100 inç
    /// cinsinden kâğıt genişliğidir (A4 dikey = 827).
    /// </summary>
    public static void Kur(PrintPreviewDialog onizleme, int sayfaGenisligi)
    {
        PrintPreviewControl alan = onizleme.PrintPreviewControl;
        onizleme.KeyPreview = true;

        onizleme.Shown += (s, e) =>
        {
            GenisligeSigdir(alan, sayfaGenisligi);
            alan.Focus();
        };
        onizleme.KeyDown += (s, e) =>
        {
            if (!e.Control)
                return;
            if (e.KeyCode is Keys.Add or Keys.Oemplus)
                Yakinlastir(alan, 1.25);
            else if (e.KeyCode is Keys.Subtract or Keys.OemMinus)
                Yakinlastir(alan, 1 / 1.25);
            else if (e.KeyCode is Keys.D0 or Keys.NumPad0)
                GenisligeSigdir(alan, sayfaGenisligi);
            else
                return;
            e.Handled = true;
            e.SuppressKeyPress = true;
        };
        alan.MouseWheel += (s, e) =>
        {
            if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
            {
                Yakinlastir(alan, e.Delta > 0 ? 1.25 : 1 / 1.25);
                return;
            }
            // Denetimin kendi kaydırma çubuğuna tekerin her çentiği için üç satır gönderilir.
            int satir = Math.Abs(e.Delta) / 120 * SystemInformation.MouseWheelScrollLines;
            IntPtr yon = e.Delta > 0 ? SB_LINEUP : SB_LINEDOWN;
            for (int i = 0; i < Math.Max(1, satir); i++)
                SendMessage(alan.Handle, WM_VSCROLL, yon, IntPtr.Zero);
        };
    }

    private static void Yakinlastir(PrintPreviewControl alan, double kat)
    {
        alan.Zoom = Math.Clamp(alan.Zoom * kat, EnAz, EnCok);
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
