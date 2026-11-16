using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class ReturnView : UserControl
{
    private readonly RentalService _s;
    private readonly DataGridView grid;
    private List<Rental> _shown = new();

    public ReturnView(RentalService service)
    {
        _s = service;
        Ui.Title(this, "Araç İade");
        Ui.Btn(this, "İadeyi Tamamla", 20, 55, (s, e) => OnReturn(), 160);
        grid = Ui.Grid(this, 20, 100, 880, 490);
        Refresh();
    }

    private void Refresh()
    {
        _shown = _s.GetActiveRentals().ToList();
        grid.DataSource = _shown.Select(r => new
        {
            ID = r.Id, Müşteri = r.Customer.FullName, Plaka = r.Vehicle.Plate,
            Araç = $"{r.Vehicle.Brand} {r.Vehicle.Model}",
            Başlangıç = r.StartDate.ToString("dd.MM.yyyy"), Bitiş = r.EndDate.ToString("dd.MM.yyyy"),
            Gün = r.TotalDays, Ücret = r.TotalPrice.ToString("N2")
        }).ToList();
    }

    private void OnReturn()
    {
        if (grid.CurrentRow == null || grid.CurrentRow.Index >= _shown.Count)
        {
            Ui.Error("İade için listeden bir kiralama seçiniz.");
            return;
        }
        try
        {
            _s.ReturnVehicle(_shown[grid.CurrentRow.Index]);
            Refresh();
            Ui.Info("İade tamamlandı, araç tekrar müsait.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }
}
