using DevExpress.XtraEditors.Controls;

namespace YMH219_SporSalonu.Arayuz;

/// <summary>
/// DevExpress editörlerinin kendi yazılarını (Evet/Hayır, Bugün…) Türkçe verir.
/// </summary>
/// <remarks>
/// DevExpress'in Türkçe dil paketi yerine yalnız uygulamada görünen yazılar çevrilir; çevrilmeyenler İngilizce kalır.
/// Program.Main'de <c>Localizer.Active</c> olarak atanır.
/// </remarks>
public class TurkceYerellestirici : Localizer
{
    public override string GetLocalizedString(StringId id)
    {
        return id switch
        {
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "Vazgeç",
            StringId.XtraMessageBoxAbortButtonText => "Durdur",
            StringId.XtraMessageBoxRetryButtonText => "Yeniden dene",
            StringId.XtraMessageBoxIgnoreButtonText => "Yok say",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            StringId.TextEditMenuCopy => "Kopyala",
            StringId.TextEditMenuCut => "Kes",
            StringId.TextEditMenuPaste => "Yapıştır",
            StringId.TextEditMenuDelete => "Sil",
            StringId.TextEditMenuSelectAll => "Tümünü seç",
            StringId.TextEditMenuUndo => "Geri al",
            _ => base.GetLocalizedString(id),
        };
    }
}
