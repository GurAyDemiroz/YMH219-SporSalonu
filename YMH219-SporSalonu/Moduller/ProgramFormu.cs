using DevExpress.XtraEditors;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;
using YMH219_SporSalonu.Varliklar;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Yapay zekâyla antrenman programı hazırlama ve hazır programı gösterme penceresi.
/// </summary>
/// <remarks>
/// Yeni programda solda üye, seviye, gün ve ek istek seçilir; "Programı hazırla" modeli arka planda çağırır
/// (async/await), pencere bu sırada donmaz. Model cevap veremezse hata Türkçe gösterilir, hiçbir şey kaydedilmez.
/// Hazır program açılınca sol taraf salt okunur olur, sağda gün gün egzersizler ve onay kutusu görünür;
/// "Yazdır" programın baskı önizlemesini açar (<see cref="ProgramYazdirici"/>).
/// Yeni programda o anki kaynak (Ollama ya da API) yazar ve "Kaynağı değiştir…" ile değiştirilebilir.
/// </remarks>
public partial class ProgramFormu : XtraForm
{
    private ProgramServisi servis = new ProgramServisi();

    /// <summary>
    /// Sağlık notu olan üyelerin Id'leri: API seçiliyken bu üyelerde uyarı gösterilir.
    /// </summary>
    private readonly HashSet<int> saglikNotuOlanlar = new HashSet<int>();

    /// <summary>
    /// Pencere kapanırsa süren isteği keser.
    /// </summary>
    private readonly CancellationTokenSource iptal = new CancellationTokenSource();

    private int programId;
    private bool yukleniyor;

    /// <param name="acilacakProgramId">Gösterilecek program; yeni program için <see langword="null"/>.</param>
    public ProgramFormu(int? acilacakProgramId)
    {
        InitializeComponent();
        Pencere.Hazirla(this);
        Tema.IkincilYaziyaBoya(bilgiEtiketi);
        Vurgu.DugmeyiBoya(hazirlaDugmesi);
        foreach (string seviye in ProgramServisi.Seviyeler)
            seviyeSecici.Properties.Items.Add(seviye);
        seviyeSecici.SelectedIndex = 0;

        if (acilacakProgramId is int id)
            ProgramiGoster(id);
        else
            UyeleriDoldur();
    }

    /// <summary>
    /// Pencere açıkken program kaydedildi ya da onayı değişti mi; liste buna göre yenilenir.
    /// </summary>
    public bool Degisti { get; private set; }

    private void UyeleriDoldur()
    {
        foreach (Uye uye in servis.UygunUyeler())
        {
            if (!string.IsNullOrWhiteSpace(uye.SaglikNotu))
                saglikNotuOlanlar.Add(uye.Id);
            uyeSecici.Properties.Items.Add(
                new Secenek<int>(
                    uye.Id,
                    $"{uye.AdSoyad} · {uye.UyeNo} · {ProgramServisi.HedefAdi(uye.Hedef)}"
                )
            );
        }
        uyeSecici.SelectedIndexChanged += (_, _) => SaglikUyarisiniGoster();
        KaynagiGoster();
    }

    /// <summary>
    /// Seçili kaynağı ve modele hangi bilgilerin gittiğini yazar.
    /// </summary>
    private void KaynagiGoster()
    {
        bilgiEtiketi.Text =
            $"Kaynak: {MetinUreticiSecici.Tanim(YapayZekaAyari.Oku())}. "
            + (
                servis.Yerel
                    ? "Bilgi bilgisayardan çıkmaz; modele üyenin adı gitmez, yaşı, hedefi, sağlık notu ve son ölçümü gider."
                    : "İstem internete gider; üyenin adı, telefonu ve sağlık notu gönderilmez, yaşı, hedefi ve son ölçümü gider."
            );
        SaglikUyarisiniGoster();
    }

    /// <summary>
    /// API seçiliyken sağlık notu olan üye seçilirse antrenörü uyarır: not modele gitmeyecek.
    /// </summary>
    private void SaglikUyarisiniGoster()
    {
        bool uyar =
            !servis.Yerel
            && uyeSecici.SelectedItem is Secenek<int> uye
            && saglikNotuOlanlar.Contains(uye.Deger);
        durumEtiketi.Text = uyar
            ? "Bu üyenin sağlık notu var ve API'ye gönderilmeyecek. Programı nota göre siz denetleyin; "
                + "gerekirse \"Antrenörün isteği\" kutusuna kişisel bilgi içermeyen bir kısıt yazın."
            : "";
    }

    /// <summary>
    /// Kaynak penceresini açar; değişirse servis yeni kaynakla yeniden kurulur.
    /// </summary>
    private void KaynakBaglantisi_HyperlinkClick(
        object? sender,
        DevExpress.Utils.HyperlinkClickEventArgs e
    )
    {
        using YapayZekaFormu form = new YapayZekaFormu();
        form.ShowDialog(this);
        // Vazgeç'le kapansa da anahtar silinmiş olabilir; servis her durumda kayıtlı ayarla yeniden kurulur.
        servis = new ProgramServisi();
        KaynagiGoster();
    }

    /// <summary>
    /// Kayıtlı programı okur; sol tarafı salt okunur yapar, sağa programın metnini yazar.
    /// </summary>
    private void ProgramiGoster(int id)
    {
        AntrenmanProgrami? program = servis.Getir(id);
        if (program == null)
            return;
        programId = program.Id;
        Text = $"Antrenman programı · {program.Uye.AdSoyad}";

        uyeSecici.Properties.Items.Clear();
        uyeSecici.Properties.Items.Add(
            new Secenek<int>(program.UyeId, $"{program.Uye.AdSoyad} · {program.Uye.UyeNo}")
        );
        uyeSecici.SelectedIndex = 0;
        seviyeSecici.SelectedItem = program.Seviye;
        gunSecici.Value = program.HaftalikGun;
        foreach (Control denetim in new Control[] { uyeSecici, seviyeSecici, gunSecici, notKutusu })
            denetim.Enabled = false;
        hazirlaDugmesi.Visible = false;
        kaynakBaglantisi.Visible = false;
        bilgiEtiketi.Text =
            $"{ProgramServisi.HedefAdi(program.Hedef)} hedefiyle {program.OlusturmaTarihi:dd.MM.yyyy HH:mm}'de "
            + $"{program.Model} modeliyle hazırlandı."
            + (
                program.Satirlar.Count == 0
                    ? " Cevap egzersiz tablosuna ayrılamadı, modelin metni olduğu gibi gösteriliyor."
                    : $" {program.Satirlar.Count} egzersiz satırı kaydedildi."
            );

        programKutusu.Text = ProgramServisi.Metin(program);
        yukleniyor = true;
        onayKutusu.Checked = program.Onaylandi;
        yukleniyor = false;
        onayKutusu.Enabled = Yetki.ProgramIsleri;
        yazdirDugmesi.Enabled = true;
    }

    /// <summary>
    /// Seçilen üye için programı modele hazırlatır; bitince kaydedilen programı gösterir.
    /// </summary>
    private async void HazirlaDugmesi_Click(object? sender, EventArgs e)
    {
        if (uyeSecici.SelectedItem is not Secenek<int> uye)
        {
            durumEtiketi.Text = "Önce üyeyi seçin.";
            uyeSecici.Focus();
            return;
        }

        DurumuAyarla(calisiyor: true);
        durumEtiketi.Text =
            $"{servis.ModelAdi} programı yazıyor… Ekran kartı olmayan bilgisayarda birkaç dakika sürebilir.";
        try
        {
            int id = await servis.UretAsync(
                uye.Deger,
                (string)seviyeSecici.SelectedItem,
                (int)gunSecici.Value,
                notKutusu.Text,
                iptal.Token
            );
            Degisti = true;
            DurumuAyarla(calisiyor: false);
            ProgramiGoster(id);
            // ProgramiGoster üye listesini yeniden kurduğu için mesaj ondan sonra yazılır.
            durumEtiketi.Text =
                !servis.Yerel && saglikNotuOlanlar.Contains(uye.Deger)
                    ? "Program kaydedildi. Sağlık notu API'ye gönderilmedi: programı nota göre denetleyin."
                    : "Program kaydedildi.";
        }
        catch (OperationCanceledException)
        {
            // Pencere kapatıldı; yapılacak bir şey yok.
        }
        catch (Exception hata)
            when (hata is MetinUretilemediException or UnauthorizedAccessException)
        {
            DurumuAyarla(calisiyor: false);
            durumEtiketi.Text = hata.Message;
            XtraMessageBox.Show(
                this,
                hata.Message,
                "Program hazırlanamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    /// <summary>
    /// İstek sürerken seçimleri ve düğmeyi kapatır, ilerleme çubuğunu gösterir.
    /// </summary>
    private void DurumuAyarla(bool calisiyor)
    {
        foreach (
            Control denetim in new Control[]
            {
                uyeSecici,
                seviyeSecici,
                gunSecici,
                notKutusu,
                hazirlaDugmesi,
                kaynakBaglantisi,
            }
        )
            denetim.Enabled = !calisiyor;
        ilerleme.Visible = calisiyor;
        UseWaitCursor = calisiyor;
    }

    private void OnayKutusu_CheckedChanged(object? sender, EventArgs e)
    {
        if (yukleniyor || programId == 0)
            return;
        try
        {
            servis.OnayDegistir(programId, onayKutusu.Checked);
            Degisti = true;
        }
        catch (UnauthorizedAccessException hata)
        {
            XtraMessageBox.Show(
                this,
                hata.Message,
                "Onay",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    /// <summary>
    /// Kayıtlı programın baskı önizlemesini açar; düğme yalnız program gösterilirken açıktır.
    /// </summary>
    private void YazdirDugmesi_Click(object? sender, EventArgs e)
    {
        if (programId != 0)
            ProgramYazdirici.OnizlemeAc(programId, this);
    }

    private void ProgramFormu_FormClosing(object? sender, FormClosingEventArgs e)
    {
        iptal.Cancel();
    }
}
