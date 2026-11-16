using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

/// <summary>Kiralama geçmişi: tüm (aktif + tamamlanan) kiralamalar; arama ve durum filtresi LINQ ile yapılır.</summary>
public class HistoryView : UserControl
{
    private readonly RentalService _s;
    private readonly TextBox txtSearch;
    private readonly ComboBox cmbStatus;
    private readonly Label lblCount;
    private readonly DataGridView grid;

    public HistoryView(RentalService service)
    {
        _s = service;
        Ui.Init(this);
        Ui.Title(this, "Kiralama Geçmişi");

        Ui.Lbl(this, "Ara", 20, 58);
        txtSearch = Ui.Add(this, new TextBox { MaxLength = 30, PlaceholderText = "müşteri, plaka veya araç" }, 70, 55, 240);
        Ui.Lbl(this, "Durum", 330, 58);
        cmbStatus = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 390, 55, 140);
        cmbStatus.Items.AddRange(new object[] { "Tümü", "Aktif", "Tamamlandı" });
        cmbStatus.SelectedIndex = 0;
        lblCount = Ui.Lbl(this, "", 560, 58);

        grid = Ui.Grid(this, 20, 100, 900, 490);
        Reload();

        txtSearch.TextChanged += (s, e) => Reload();
        cmbStatus.SelectedIndexChanged += (s, e) => Reload();
    }

    private void Reload()
    {
        RentalStatus? status = null;
        if (cmbStatus.SelectedIndex == 1) status = RentalStatus.Aktif;
        else if (cmbStatus.SelectedIndex == 2) status = RentalStatus.Tamamlandi;

        var list = _s.SearchRentals(txtSearch.Text, status);
        grid.DataSource = list.Select(r => new
        {
            ID = r.Id, Müşteri = r.Customer.FullName, Plaka = r.Vehicle.Plate,
            Araç = $"{r.Vehicle.Brand} {r.Vehicle.Model}",
            Tarih = $"{r.StartDate:dd.MM.yyyy} - {r.EndDate:dd.MM.yyyy}",
            Gün = r.TotalDays,
            Ekstra = r.Extras.Count == 0 ? "-" : string.Join(", ", r.Extras.Select(x => x.Name)),
            Promosyon = r.Promo == null ? "-" : r.Promo.Code,
            Gecikme = r.LateFee.ToString("N2"),
            Toplam = r.GrandTotal.ToString("N2"),
            Durum = r.Status == RentalStatus.Aktif ? "Aktif" : "Tamamlandı"
        }).ToList();
        lblCount.Text = $"{list.Count} kayıt";
    }
}
