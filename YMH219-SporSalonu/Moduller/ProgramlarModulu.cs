using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Items;
using YMH219_SporSalonu.Arayuz;
using YMH219_SporSalonu.Servisler;

namespace YMH219_SporSalonu.Moduller;

/// <summary>
/// Antrenman programları: yapay zekâyla hazırlanan programların HTML kart listesi ve yeni program düğmesi.
/// </summary>
/// <remarks>
/// Yönetici bütün programları, antrenör yalnız kendine bağlı üyelerinkini görür (ProgramServisi süzer).
/// Onay değişince yalnız o kart yenilenir (RefreshRow); yeni program listenin başına girdiği için liste
/// baştan bağlanır (program hazırlamak dakikalar sürdüğünden bu seyrek olur).
/// </remarks>
public class ProgramlarModulu : ModulTemeli
{
    private readonly ProgramServisi servis = new ProgramServisi();
    private readonly GridControl grid = new GridControl();
    private readonly ItemsView liste = new ItemsView();
    private readonly PanelControl ustSerit = new PanelControl();
    private readonly LabelControl ozet = new LabelControl();
    private readonly SimpleButton yeniDugmesi = new SimpleButton();

    private List<ProgramKarti> kartlar = new List<ProgramKarti>();

    public ProgramlarModulu()
    {
        UstSeridiKur();

        grid.Dock = DockStyle.Fill;
        grid.MainView = liste;
        liste.GridControl = grid;
        Sablon.Yukle(liste.HtmlTemplate, "ProgramListesi");
        liste.CustomizeItem += Liste_CustomizeItem;
        liste.ElementMouseClick += Liste_ElementMouseClick;
        liste.DoubleClick += (s, e) =>
        {
            if (liste.GetFocusedRow() is ProgramKarti kart)
                ProgramiAc(kart.Id);
        };

        Controls.Add(grid);
        Controls.Add(ustSerit);
    }

    public override string Baslik => "Antrenman programları";

    public override string Aciklama =>
        Yetki.AntrenorSuzgeci != null
            ? "Size bağlı üyelerin yapay zekâyla hazırlanan programları"
            : "Yapay zekâyla hazırlanan programlar";

    public override void Yenile()
    {
        kartlar = servis.KartlariGetir();
        grid.DataSource = kartlar;
        int onayli = kartlar.Count(k => k.Onaylandi);
        ozet.Text =
            kartlar.Count == 0
                ? "Henüz program yok. Sağdaki düğmeyle ilk programı hazırlayın."
                : $"{kartlar.Count} program · {onayli} onaylı · {kartlar.Count - onayli} taslak";
    }

    private void UstSeridiKur()
    {
        ustSerit.Dock = DockStyle.Top;
        ustSerit.Height = DenetimOlcekli(60);
        ustSerit.BorderStyle = BorderStyles.NoBorder;

        ozet.Location = Konum(16, 20);
        SayacBicimle(ozet);

        yeniDugmesi.Text = "+  Program hazırla";
        yeniDugmesi.Size = Boyut(150, 32);
        yeniDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        yeniDugmesi.Location = SagKonum(ustSerit, 166, 14);
        SayaciSigdir(ozet, yeniDugmesi);
        Vurgu.DugmeyiBoya(yeniDugmesi);
        yeniDugmesi.Click += (s, e) => ProgramiAc(null);

        ustSerit.Controls.Add(yeniDugmesi);
        ustSerit.Controls.Add(ozet);
    }

    /// <summary>
    /// Program penceresini açar; yeni program kaydedildiyse liste baştan, yalnız onay değiştiyse o kart yenilenir.
    /// </summary>
    private void ProgramiAc(int? programId)
    {
        using ProgramFormu form = new ProgramFormu(programId);
        form.ShowDialog(FindForm());
        if (!form.Degisti)
            return;
        if (programId == null)
        {
            Yenile();
            return;
        }
        ProgramKarti? yeni = servis.KartlariGetir().FirstOrDefault(k => k.Id == programId);
        int indeks = kartlar.FindIndex(k => k.Id == programId);
        if (yeni == null || indeks < 0)
            return;
        kartlar[indeks] = yeni;
        liste.RefreshRow(liste.GetRowHandle(indeks));
        int onayli = kartlar.Count(k => k.Onaylandi);
        ozet.Text = $"{kartlar.Count} program · {onayli} onaylı · {kartlar.Count - onayli} taslak";
    }

    private void Liste_ElementMouseClick(object? sender, ItemsViewHtmlElementMouseEventArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not ProgramKarti kart)
            return;
        if (e.ElementId == "ac")
            ProgramiAc(kart.Id);
        else if (e.ElementId == "yazdir")
            ProgramYazdirici.OnizlemeAc(kart.Id, FindForm()!);
    }

    /// <summary>
    /// Onaylı programda durum noktası yeşil, taslakta turuncu.
    /// </summary>
    private void Liste_CustomizeItem(object? sender, CustomizeItemArgs e)
    {
        if (liste.GetRow(e.RowHandle) is not ProgramKarti kart)
            return;
        var rozet = e.Element.FindElementById("rozet");
        if (rozet != null)
            rozet.ClassName = kart.Onaylandi ? "nokta-yesil" : "nokta-turuncu";
    }
}
