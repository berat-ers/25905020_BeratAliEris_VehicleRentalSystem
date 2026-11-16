using VehicleRentalSystem.Helpers;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class VehicleView : UserControl
{
    private readonly RentalService _s;
    private readonly ErrorProvider ep;
    private readonly ComboBox cmbType, cmbFuel, cmbTransmission, cmbImage;
    private readonly TextBox txtPlate, txtBrand, txtModel, txtSearch;
    private readonly PictureBox picVehicle;
    private const string NoPhoto = "(fotoğraf yok)";
    private readonly NumericUpDown numYear, numPrice, numExtra;
    private readonly Label lblExtra;
    private readonly DataGridView grid;
    private List<Vehicle> _shown = new();

    public VehicleView(RentalService service)
    {
        _s = service;
        ep = new ErrorProvider { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
        Ui.Init(this);
        Ui.Title(this, "Araç Yönetimi");

        Ui.Lbl(this, "Tür", 20, 60);
        cmbType = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 120, 57, 160);
        cmbType.Items.AddRange(new object[] { "Sedan", "Hatchback", "SUV", "Ticari" });
        Ui.Lbl(this, "Plaka", 20, 95);
        txtPlate = Ui.Add(this, new TextBox { MaxLength = 12 }, 120, 92, 160);
        Ui.Watch(ep, txtPlate, Validator.PlateError);
        Ui.Lbl(this, "Marka", 20, 130);
        txtBrand = Ui.Add(this, new TextBox { MaxLength = 30 }, 120, 127, 160);
        Ui.Watch(ep, txtBrand, v => Validator.TextError(v, "Marka", true));
        Ui.Lbl(this, "Model", 20, 165);
        txtModel = Ui.Add(this, new TextBox { MaxLength = 30 }, 120, 162, 160);
        Ui.Watch(ep, txtModel, v => Validator.TextError(v, "Model"));

        Ui.Lbl(this, "Üretim Yılı", 320, 60);
        numYear = Ui.Add(this, new NumericUpDown { Minimum = 1980, Maximum = DateTime.Now.Year + 1, Value = DateTime.Now.Year }, 450, 57, 120);
        Ui.Lbl(this, "Günlük Ücret (TL)", 320, 95);
        numPrice = Ui.Add(this, new NumericUpDown { Minimum = 0, Maximum = 100000, DecimalPlaces = 2, Value = 1000 }, 450, 92, 120);
        Ui.Lbl(this, "Yakıt Türü", 320, 130);
        cmbFuel = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues<FuelType>() }, 450, 127, 120);
        Ui.Lbl(this, "Vites Türü", 320, 165);
        cmbTransmission = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues<TransmissionType>() }, 450, 162, 120);

        Ui.Lbl(this, "Fotoğraf", 320, 200);
        cmbImage = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 450, 197, 120);
        cmbImage.Items.Add(NoPhoto);
        foreach (string key in VehicleImages.Keys) cmbImage.Items.Add(key);
        cmbImage.SelectedIndex = 0;
        picVehicle = Ui.Add(this, new PictureBox
        {
            Height = 100, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(241, 245, 249)
        }, 620, 135, 150);
        cmbImage.SelectedIndexChanged += (s, e) => ShowPhoto();

        lblExtra = Ui.Lbl(this, "Kapı Sayısı", 20, 200);
        numExtra = Ui.Add(this, new NumericUpDown { Minimum = 0, Maximum = 100000, Value = 4 }, 120, 197, 160);

        Ui.Btn(this, "Ekle", 620, 55, (s, e) => OnAdd());
        Ui.Btn(this, "Güncelle", 740, 55, (s, e) => OnUpdate());
        Ui.Btn(this, "Sil", 620, 95, (s, e) => OnDelete());
        Ui.Btn(this, "Temizle", 740, 95, (s, e) => ClearForm());

        Ui.Lbl(this, "Ara", 20, 250);
        txtSearch = Ui.Add(this, new TextBox { MaxLength = 30, PlaceholderText = "plaka, marka, model veya tür" }, 120, 247, 300);

        grid = Ui.Grid(this, 20, 282, 900, 310);
        Ui.ColorByStatus(grid);
        grid.SelectionChanged += (s, e) => FillFromSelection();

        // Tür değişince etiket, sınırlar ve varsayılan değer güncellenir.
        cmbType.SelectedIndexChanged += (s, e) => ApplyTypeDefaults();
        cmbType.SelectedIndex = 0;
        ReloadGrid();
        txtSearch.TextChanged += (s, e) => ReloadGrid(); // arama kutusu listeyi LINQ ile süzer
    }

    private string SelectedImageKey() => cmbImage.SelectedIndex > 0 ? cmbImage.Text : null;

    private void ShowPhoto() => picVehicle.Image = VehicleImages.Get(SelectedImageKey());

    private void SetRange(int min, int max, int def)
    {
        numExtra.Minimum = min; numExtra.Maximum = max; numExtra.Value = def;
    }

    private void ApplyTypeDefaults()
    {
        switch (cmbType.Text)
        {
            case "Sedan": lblExtra.Text = "Kapı Sayısı"; SetRange(2, 6, 4); break;
            case "Hatchback": lblExtra.Text = "Kapı Sayısı"; SetRange(3, 5, 5); break;
            case "SUV": lblExtra.Text = "Koltuk Sayısı"; SetRange(2, 9, 5); break;
            case "Ticari": lblExtra.Text = "Yük Kapasitesi (kg)"; SetRange(1, 50000, 1000); break;
        }
    }

    private Vehicle Selected() =>
        grid.CurrentRow != null && grid.CurrentRow.Index < _shown.Count ? _shown[grid.CurrentRow.Index] : null;

    private void ReloadGrid()
    {
        _shown = _s.SearchVehicles(txtSearch.Text, null, null, null, 0m, false, VehicleSort.Id);
        grid.DataSource = _shown.Select(v => new
        {
            ID = v.Id, Tür = v.VehicleType, Plaka = v.Plate, Marka = v.Brand, Model = v.Model,
            Yıl = v.Year, Yakıt = v.Fuel, Vites = v.Transmission, Özellik = v.ExtraInfo,
            GünlükÜcret = v.DailyPrice.ToString("N2"), Durum = v.StatusText
        }).ToList();
    }

    private void FillFromSelection()
    {
        var v = Selected();
        if (v == null) return;
        cmbType.Text = v.VehicleType;
        txtPlate.Text = v.Plate; txtBrand.Text = v.Brand; txtModel.Text = v.Model;
        Ui.SetNum(numYear, v.Year); Ui.SetNum(numPrice, v.DailyPrice);
        cmbFuel.SelectedItem = v.Fuel; cmbTransmission.SelectedItem = v.Transmission;
        int imgIndex = cmbImage.Items.IndexOf(string.IsNullOrEmpty(v.ImageKey) ? NoPhoto : v.ImageKey);
        cmbImage.SelectedIndex = imgIndex >= 0 ? imgIndex : 0;
        Ui.SetNum(numExtra, v switch
        {
            Sedan s => s.DoorCount,
            Hatchback h => h.DoorCount,
            Suv u => u.SeatCount,
            CommercialVehicle c => c.LoadCapacityKg,
            _ => 0
        });
    }

    private void ClearForm()
    {
        txtPlate.Clear(); txtBrand.Clear(); txtModel.Clear();
        numYear.Value = DateTime.Now.Year; numPrice.Value = 1000;
        cmbFuel.SelectedIndex = 0; cmbTransmission.SelectedIndex = 0; cmbImage.SelectedIndex = 0;
        ApplyTypeDefaults();
        grid.CurrentCell = null; // seçili satır kalırsa form tekrar dolardı
        grid.ClearSelection();
    }

    private void OnAdd()
    {
        try
        {
            _s.AddVehicle(cmbType.Text, txtPlate.Text, txtBrand.Text, txtModel.Text, (int)numYear.Value,
                numPrice.Value, (FuelType)cmbFuel.SelectedItem, (TransmissionType)cmbTransmission.SelectedItem,
                (int)numExtra.Value, SelectedImageKey());
            ReloadGrid(); ClearForm();
            Ui.Info("Araç başarıyla eklendi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }

    private void OnUpdate()
    {
        var v = Selected();
        if (v == null) { Ui.Error("Güncellemek için tablodan araç seçiniz."); return; }
        if (cmbType.Text != v.VehicleType) { Ui.Error("Araç türü değiştirilemez."); return; }
        try
        {
            _s.UpdateVehicle(v, txtPlate.Text, txtBrand.Text, txtModel.Text, (int)numYear.Value,
                numPrice.Value, (FuelType)cmbFuel.SelectedItem, (TransmissionType)cmbTransmission.SelectedItem,
                (int)numExtra.Value, SelectedImageKey());
            ReloadGrid();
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
            ReloadGrid(); ClearForm();
            Ui.Info("Araç silindi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }
}
