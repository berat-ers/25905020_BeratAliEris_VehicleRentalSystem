using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class CustomerView : UserControl
{
    private readonly RentalService _s;
    private readonly TextBox txtFirst, txtLast, txtPhone, txtLicense;
    private readonly DataGridView grid;
    private List<Customer> _shown = new();

    public CustomerView(RentalService service)
    {
        _s = service;
        Ui.Title(this, "Müşteri Yönetimi");

        Ui.Lbl(this, "Ad", 20, 60);
        txtFirst = Ui.Add(this, new TextBox(), 140, 57, 180);
        Ui.Lbl(this, "Soyad", 20, 95);
        txtLast = Ui.Add(this, new TextBox(), 140, 92, 180);
        Ui.Lbl(this, "Telefon", 360, 60);
        txtPhone = Ui.Add(this, new TextBox(), 470, 57, 180);
        Ui.Lbl(this, "Ehliyet No", 360, 95);
        txtLicense = Ui.Add(this, new TextBox(), 470, 92, 180);

        Ui.Btn(this, "Ekle", 700, 55, (s, e) => OnAdd());
        Ui.Btn(this, "Güncelle", 820, 55, (s, e) => OnUpdate());
        Ui.Btn(this, "Sil", 700, 95, (s, e) => OnDelete());
        Ui.Btn(this, "Temizle", 820, 95, (s, e) => ClearForm());

        grid = Ui.Grid(this, 20, 150, 910, 440);
        grid.SelectionChanged += (s, e) => FillFromSelection();
        Refresh();
    }

    private Customer Selected() =>
        grid.CurrentRow != null && grid.CurrentRow.Index < _shown.Count ? _shown[grid.CurrentRow.Index] : null;

    private void Refresh()
    {
        _shown = _s.Customers.ToList();
        grid.DataSource = _shown.Select(c => new
        {
            ID = c.Id, Ad = c.FirstName, Soyad = c.LastName, Telefon = c.Phone, EhliyetNo = c.LicenseNo
        }).ToList();
    }

    private void FillFromSelection()
    {
        var c = Selected();
        if (c == null) return;
        txtFirst.Text = c.FirstName; txtLast.Text = c.LastName;
        txtPhone.Text = c.Phone; txtLicense.Text = c.LicenseNo;
    }

    private void ClearForm()
    {
        txtFirst.Clear(); txtLast.Clear(); txtPhone.Clear(); txtLicense.Clear();
        grid.ClearSelection();
    }

    private void OnAdd()
    {
        try
        {
            _s.AddCustomer(txtFirst.Text, txtLast.Text, txtPhone.Text, txtLicense.Text);
            Refresh(); ClearForm();
            Ui.Info("Müşteri başarıyla eklendi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }

    private void OnUpdate()
    {
        var c = Selected();
        if (c == null) { Ui.Error("Güncellemek için tablodan müşteri seçiniz."); return; }
        try
        {
            _s.UpdateCustomer(c, txtFirst.Text, txtLast.Text, txtPhone.Text, txtLicense.Text);
            Refresh();
            Ui.Info("Müşteri güncellendi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }

    private void OnDelete()
    {
        var c = Selected();
        if (c == null) { Ui.Error("Silmek için tablodan müşteri seçiniz."); return; }
        if (!Ui.Confirm($"{c.FullName} silinsin mi?")) return;
        try
        {
            _s.DeleteCustomer(c);
            Refresh(); ClearForm();
            Ui.Info("Müşteri silindi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }
}
