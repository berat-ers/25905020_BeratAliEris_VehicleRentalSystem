using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class ReturnView : UserControl
{
    private readonly RentalService _s;
    private readonly DataGridView grid;
    private readonly DateTimePicker dtpReturn;
    private List<Rental> _shown = new();

    public ReturnView(RentalService service)
    {
        _s = service;
        Ui.Init(this);
        Ui.Title(this, "Araç İade");
        Ui.Btn(this, "İadeyi Tamamla", 20, 55, (s, e) => OnReturn(), 160);
        Ui.Lbl(this, "İade Tarihi", 200, 58);
        dtpReturn = Ui.Add(this, new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today }, 290, 57, 130);
        Ui.Lbl(this, "Bitişten sonra iade: gecikilen gün x günlük ücret x %150 ek ücret", 440, 58).ForeColor = Color.DimGray;
        grid = Ui.Grid(this, 20, 100, 900, 490);
        ReloadGrid();
    }

    private void ReloadGrid()
    {
        _shown = _s.GetActiveRentals().ToList();
        grid.DataSource = _shown.Select(r => new
        {
            ID = r.Id, Müşteri = r.Customer.FullName, Plaka = r.Vehicle.Plate,
            Araç = $"{r.Vehicle.Brand} {r.Vehicle.Model}",
            Başlangıç = r.StartDate.ToString("dd.MM.yyyy"), Bitiş = r.EndDate.ToString("dd.MM.yyyy"),
            Gün = r.TotalDays,
            Ekstra = r.Extras.Count == 0 ? "-" : string.Join(", ", r.Extras.Select(x => x.Name)),
            Ücret = r.TotalPrice.ToString("N2")
        }).ToList();
    }

    private void OnReturn()
    {
        if (grid.CurrentRow == null || grid.CurrentRow.Index >= _shown.Count)
        {
            Ui.Error("İade için listeden bir kiralama seçiniz.");
            return;
        }

        var rental = _shown[grid.CurrentRow.Index];
        DateTime returnDate = dtpReturn.Value.Date;

        string question = $"{rental.Vehicle.Plate} plakalı aracın iadesi tamamlansın mı?";
        int late = rental.GetLateDays(returnDate);
        if (late > 0)
            question += $"\nGecikme: {late} gün - ek ücret: {rental.GetLateFee(returnDate):N2} TL";
        if (!Ui.Confirm(question)) return;

        try
        {
            _s.ReturnVehicle(rental, returnDate);
        }
        catch (Exception ex)
        {
            Ui.Error(ex.Message);
            return;
        }

        string msg = "İade tamamlandı, araç tekrar müsait.";
        if (rental.LateDays > 0)
            msg += $"\nGecikme ücreti: {rental.LateFee:N2} TL\nÖdenecek toplam: {rental.GrandTotal:N2} TL";
        try
        {
            // Makbuz hatası iadeyi geri almaz; sadece kullanıcıya bildirilir.
            msg += $"\nMakbuz kaydedildi:\n{_s.PrintReceipt(rental)}";
        }
        catch (Exception ex)
        {
            msg += $"\nMakbuz oluşturulamadı: {ex.Message}";
        }

        ReloadGrid();
        Ui.Info(msg);
    }
}
