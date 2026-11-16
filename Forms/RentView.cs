using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class RentView : UserControl
{
    private readonly RentalService _s;
    private readonly ComboBox cmbCustomer, cmbVehicle;
    private readonly DateTimePicker dtpStart, dtpEnd;
    private readonly Label lblDays, lblPrice;

    public RentView(RentalService service)
    {
        _s = service;
        Ui.Title(this, "Araç Kiralama");

        Ui.Lbl(this, "Müşteri", 20, 70);
        cmbCustomer = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 170, 67, 400);
        Ui.Lbl(this, "Müsait Araç", 20, 115);
        cmbVehicle = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 170, 112, 400);
        Ui.Lbl(this, "Başlangıç Tarihi", 20, 160);
        dtpStart = Ui.Add(this, new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today }, 170, 157, 160);
        Ui.Lbl(this, "Bitiş Tarihi", 20, 205);
        dtpEnd = Ui.Add(this, new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(1) }, 170, 202, 160);

        lblDays = Ui.Lbl(this, "Gün: -", 20, 255);
        lblPrice = Ui.Lbl(this, "Toplam Ücret: -", 20, 285);
        lblPrice.Font = new Font("Segoe UI", 13, FontStyle.Bold);

        Ui.Btn(this, "Kirala", 170, 335, (s, e) => OnRent(), 160);

        LoadData();
        // Olaylar veriler yüklendikten sonra bağlanır.
        cmbVehicle.SelectedIndexChanged += (s, e) => UpdatePreview();
        dtpStart.ValueChanged += (s, e) => UpdatePreview();
        dtpEnd.ValueChanged += (s, e) => UpdatePreview();
        UpdatePreview();
    }

    private void LoadData()
    {
        cmbCustomer.DataSource = _s.Customers.ToList();
        cmbVehicle.DataSource = _s.GetAvailableVehicles().ToList(); // yalnızca müsait araçlar
    }

    /// <summary>Çok biçimlilik: ücret önizlemesi aracın türüne göre değişir.</summary>
    private void UpdatePreview()
    {
        var v = cmbVehicle.SelectedItem as Vehicle;
        if (v == null) { lblDays.Text = "Gün: -"; lblPrice.Text = "Toplam Ücret: -"; return; }
        try
        {
            int days = Rental.CalculateDays(dtpStart.Value, dtpEnd.Value);
            lblDays.Text = $"Gün: {days}";
            lblPrice.Text = $"Toplam Ücret: {v.CalculateRentalPrice(days):N2} TL";
        }
        catch (ArgumentException ex)
        {
            lblDays.Text = "Gün: -";
            lblPrice.Text = ex.Message;
        }
    }

    private void OnRent()
    {
        try
        {
            var r = _s.Rent(cmbCustomer.SelectedItem as Customer, cmbVehicle.SelectedItem as Vehicle,
                dtpStart.Value, dtpEnd.Value);
            Ui.Info($"Kiralama oluşturuldu.\nGün: {r.TotalDays}\nToplam: {r.TotalPrice:N2} TL");
            LoadData();
            UpdatePreview();
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }
}
