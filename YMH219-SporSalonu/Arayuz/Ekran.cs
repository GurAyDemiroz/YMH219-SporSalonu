using System.Runtime.InteropServices;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// Monitörün çalışma alanını mantıksal piksel olarak verir: otomatik yazı boyutunun ölçütü.
/// </summary>
/// <remarks>
/// DPI duyarlı uygulamada <see cref="Screen.WorkingArea"/> fiziksel pikseldir; 32 inç 4K ekranda Windows %150
/// ölçekteyse 3840 px aslında 2560 mantıksal px'lik yer demektir. Alan uygulamanın o ekranda kullandığı DPI'a
/// bölünür: monitör başına duyarlı kipte (PerMonitor/V2) monitörün kendi DPI'ı (<c>GetDpiForMonitor</c>),
/// sistem duyarlı kipte (WinForms varsayılanı; Windows öbür monitörleri o DPI'a göre sanallaştırır) sistem DPI'ı.
/// Okunamazsa 96 sayılır.
/// </remarks>
public static class Ekran
{
    private const int EtkinDpi = 0; // MDT_EFFECTIVE_DPI
    private const int EnYakinMonitor = 2; // MONITOR_DEFAULTTONEAREST

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromPoint(Point nokta, int bayrak);

    [DllImport("shcore.dll")]
    private static extern int GetDpiForMonitor(
        IntPtr monitor,
        int tur,
        out uint dpiX,
        out uint dpiY
    );

    /// <summary>
    /// Verilen ekranın çalışma alanı (görev çubuğu hariç), mantıksal piksel.
    /// </summary>
    public static Size MantiksalAlan(Screen ekran)
    {
        Rectangle alan = ekran.WorkingArea;
        float olcek = Dpi(ekran) / 96f;
        return new Size((int)Math.Round(alan.Width / olcek), (int)Math.Round(alan.Height / olcek));
    }

    /// <summary>
    /// Ekranın etkin DPI'ı (Windows ölçeği × 96); okunamazsa 96.
    /// </summary>
    public static int Dpi(Screen ekran)
    {
        if (Application.HighDpiMode is not (HighDpiMode.PerMonitorV2 or HighDpiMode.PerMonitor))
        {
            using Graphics g = Graphics.FromHwnd(IntPtr.Zero);
            return (int)Math.Max(96, Math.Round(g.DpiX));
        }
        try
        {
            Point orta = new Point(
                ekran.Bounds.Left + ekran.Bounds.Width / 2,
                ekran.Bounds.Top + ekran.Bounds.Height / 2
            );
            IntPtr monitor = MonitorFromPoint(orta, EnYakinMonitor);
            if (GetDpiForMonitor(monitor, EtkinDpi, out uint dpiX, out _) == 0 && dpiX > 0)
                return (int)dpiX;
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Eski Windows: ölçek bilinmiyor, fiziksel alan kullanılır.
        }
        return 96;
    }
}
