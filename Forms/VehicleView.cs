using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class VehicleView : UserControl
{
    private readonly RentalService _s;
    private readonly ComboBox cmbType;
    private readonly TextBox txtPlate, txtBrand, txtModel;
    private readonly NumericUpDown numYear, numPrice, numExtra;
    private readonly Label lblExtra;
    private readonly DataGridView grid;
    private List<Vehicle> _shown = new();

    public VehicleView(RentalService service)
    {
        _s = service;
        Ui.Title(this, "Araç Yönetimi");

        Ui.Lbl(this, "Tür", 20, 60);
        cmbType = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 120, 57, 160);
        cmbType.Items.AddRange(new object[] { "Otomobil", "Ticari" });
        cmbType.SelectedIndex = 0;
        cmbType.SelectedIndexChanged += (s, e) => lblExtra.Text = cmbType.Text == "Otomobil" ? "Kapı Sayısı" : "Yük Kapasitesi (kg)";

        Ui.Lbl(this, "Plaka", 20, 95);
        txtPlate = Ui.Add(this, new TextBox(), 120, 92, 160);
        Ui.Lbl(this, "Marka", 20, 130);
        txtBrand = Ui.Add(this, new TextBox(), 120, 127, 160);
        Ui.Lbl(this, "Model", 20, 165);
        txtModel = Ui.Add(this, new TextBox(), 120, 162, 160);

        Ui.Lbl(this, "Üretim Yılı", 320, 60);
        numYear = Ui.Add(this, new NumericUpDown { Minimum = 1980, Maximum = DateTime.Now.Year + 1, Value = DateTime.Now.Year }, 450, 57, 120);
        Ui.Lbl(this, "Günlük Ücret (TL)", 320, 95);
        numPrice = Ui.Add(this, new NumericUpDown { Minimum = 0, Maximum = 1000000, DecimalPlaces = 2, Value = 1000 }, 450, 92, 120);
        lblExtra = Ui.Lbl(this, "Kapı Sayısı", 320, 130);
        numExtra = Ui.Add(this, new NumericUpDown { Minimum = 0, Maximum = 100000, Value = 4 }, 450, 127, 120);

        Ui.Btn(this, "Ekle", 620, 55, (s, e) => OnAdd());
        Ui.Btn(this, "Güncelle", 740, 55, (s, e) => OnUpdate());
        Ui.Btn(this, "Sil", 620, 95, (s, e) => OnDelete());
        Ui.Btn(this, "Temizle", 740, 95, (s, e) => ClearForm());

        grid = Ui.Grid(this, 20, 210, 840, 380);
        grid.SelectionChanged += (s, e) => FillFromSelection();
        Refresh();
    }

    private Vehicle Selected() =>
        grid.CurrentRow != null && grid.CurrentRow.Index < _shown.Count ? _shown[grid.CurrentRow.Index] : null;

    private void Refresh()
    {
        _shown = _s.Vehicles.ToList();
        grid.DataSource = _shown.Select(v => new
        {
            ID = v.Id, Tür = v.VehicleType, Plaka = v.Plate, Marka = v.Brand, Model = v.Model,
            Yıl = v.Year, GünlükÜcret = v.DailyPrice.ToString("N2"), Durum = v.StatusText
        }).ToList();
    }

    private void FillFromSelection()
    {
        var v = Selected();
        if (v == null) return;
        cmbType.Text = v.VehicleType;
        txtPlate.Text = v.Plate; txtBrand.Text = v.Brand; txtModel.Text = v.Model;
        numYear.Value = v.Year; numPrice.Value = v.DailyPrice;
        numExtra.Value = v is Car c ? c.DoorCount : ((Van)v).LoadCapacityKg;
    }

    private void ClearForm()
    {
        txtPlate.Clear(); txtBrand.Clear(); txtModel.Clear();
        numYear.Value = DateTime.Now.Year; numPrice.Value = 1000; numExtra.Value = 4;
        grid.ClearSelection();
    }

    private void OnAdd()
    {
        try
        {
            _s.AddVehicle(cmbType.Text, txtPlate.Text, txtBrand.Text, txtModel.Text,
                (int)numYear.Value, numPrice.Value, (int)numExtra.Value);
            Refresh(); ClearForm();
            Ui.Info("Araç başarıyla eklendi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }

    private void OnUpdate()
    {
        var v = Selected();
        if (v == null) { Ui.Error("Güncellemek için tablodan araç seçiniz."); return; }
        try
        {
            _s.UpdateVehicle(v, txtPlate.Text, txtBrand.Text, txtModel.Text,
                (int)numYear.Value, numPrice.Value, (int)numExtra.Value);
            Refresh();
            Ui.Info("Araç güncellendi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }

    private void OnDelete()
    {
        var v = Selected();
        if (v == null) { Ui.Error("Silmek için tablodan araç seçiniz."); return; }
        if (!Ui.Confirm($"{v.Plate} plakalı araç silinsin mi?")) return;
        try
        {
            _s.DeleteVehicle(v);
            Refresh(); ClearForm();
            Ui.Info("Araç silindi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }
}
