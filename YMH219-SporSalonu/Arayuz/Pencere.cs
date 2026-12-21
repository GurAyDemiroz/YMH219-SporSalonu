namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// İletişim pencerelerinin (üye, ödeme, program formu …) yazı boyutunu uygular ve ekrana sığmasını sağlar.
/// </summary>
/// <remarks>
/// Formlar yazıya göre ölçeklenir (AutoScaleMode.Font); büyük yazı boyutunda ve Windows %125 ölçekte
/// en uzun formlar (üye, program) ekranın çalışma alanından uzun olabiliyor. Öyleyse pencere çalışma
/// alanına kısaltılır ve içerik kaydırma çubuğuyla gezilir; alttaki Kaydet/Vazgeç düğmeleri kaybolmaz.
/// </remarks>
public static class Pencere
{
    /// <summary>
    /// Form açılırken düğme ve kutularına seçili yazı boyutunu verir; boyutunu ekranın çalışma alanıyla
    /// karşılaştırır, taşıyorsa kısaltıp ortalar.
    /// </summary>
    /// <param name="form">Kurucusunda çağıran iletişim penceresi.</param>
    public static void Hazirla(Form form)
    {
        form.Load += (s, e) =>
        {
            YaziBoyutu.DenetimlereUygula(form);
            Rectangle alan = Screen.FromControl(form.Owner ?? form).WorkingArea;
            if (form.Width <= alan.Width && form.Height <= alan.Height)
                return;
            form.AutoScroll = true;
            form.StartPosition = FormStartPosition.Manual;
            form.Size = new Size(
                Math.Min(form.Width, alan.Width),
                Math.Min(form.Height, alan.Height)
            );
            form.Location = new Point(
                alan.Left + (alan.Width - form.Width) / 2,
                alan.Top + (alan.Height - form.Height) / 2
            );
        };
    }
}
