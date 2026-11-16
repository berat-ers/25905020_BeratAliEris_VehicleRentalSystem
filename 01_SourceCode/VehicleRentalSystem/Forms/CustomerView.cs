using VehicleRentalSystem.Helpers;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class CustomerView : UserControl
{
    private readonly RentalService _s;
    private readonly ErrorProvider ep;
    private readonly ComboBox cmbType;
    private readonly TextBox txtFirst, txtLast, txtPhone, txtLicense, txtCompany;
    private readonly DataGridView grid;
    private List<Customer> _shown = new();

    public CustomerView(RentalService service)
    {
        _s = service;
        ep = new ErrorProvider { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
        Ui.Init(this);
        Ui.Title(this, "Müşteri Yönetimi");

        Ui.Lbl(this, "Müşteri Türü", 20, 60);
        cmbType = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 140, 57, 180);
        cmbType.Items.AddRange(new object[] { "Bireysel", "Kurumsal" });
        Ui.Lbl(this, "Ad", 20, 95);
        txtFirst = Ui.Add(this, new TextBox { MaxLength = 30 }, 140, 92, 180);
        Ui.Watch(ep, txtFirst, v => Validator.NameError(v, "Ad"));
        Ui.Lbl(this, "Soyad", 20, 130);
        txtLast = Ui.Add(this, new TextBox { MaxLength = 30 }, 140, 127, 180);
        Ui.Watch(ep, txtLast, v => Validator.NameError(v, "Soyad"));

        Ui.Lbl(this, "Telefon", 360, 60);
        txtPhone = Ui.Add(this, new TextBox { MaxLength = 15 }, 470, 57, 180);
        Ui.Watch(ep, txtPhone, Validator.PhoneError);
        Ui.Lbl(this, "Ehliyet No", 360, 95);
        txtLicense = Ui.Add(this, new TextBox { MaxLength = 12 }, 470, 92, 180);
        Ui.Watch(ep, txtLicense, Validator.LicenseError);
        Ui.Lbl(this, "Firma Adı", 360, 130);
        txtCompany = Ui.Add(this, new TextBox { MaxLength = 60 }, 470, 127, 180);
        Ui.Watch(ep, txtCompany, v => txtCompany.Enabled ? Validator.CompanyError(v) : null);

        Ui.Btn(this, "Ekle", 700, 55, (s, e) => OnAdd());
        Ui.Btn(this, "Güncelle", 820, 55, (s, e) => OnUpdate());
        Ui.Btn(this, "Sil", 700, 95, (s, e) => OnDelete());
        Ui.Btn(this, "Temizle", 820, 95, (s, e) => ClearForm());

        grid = Ui.Grid(this, 20, 180, 930, 410);
        grid.SelectionChanged += (s, e) => FillFromSelection();

        // Firma adı yalnızca kurumsal müşteride aktiftir.
        cmbType.SelectedIndexChanged += (s, e) =>
        {
            txtCompany.Enabled = cmbType.Text == "Kurumsal";
            if (!txtCompany.Enabled) txtCompany.Clear();
        };
        cmbType.SelectedIndex = 0;
        ReloadGrid();
    }

    private Customer Selected() =>
        grid.CurrentRow != null && grid.CurrentRow.Index < _shown.Count ? _shown[grid.CurrentRow.Index] : null;

    private void ReloadGrid()
    {
        _shown = _s.Customers.ToList();
        grid.DataSource = _shown.Select(c => new
        {
            ID = c.Id, Tür = c.CustomerType, Ad = c.FirstName, Soyad = c.LastName,
            Firma = c is CorporateCustomer cc ? cc.CompanyName : "-",
            Telefon = c.Phone, EhliyetNo = c.LicenseNo, İndirim = $"%{c.DiscountRate * 100:0}"
        }).ToList();
    }

    private void FillFromSelection()
    {
        var c = Selected();
        if (c == null) return;
        cmbType.Text = c.CustomerType;
        txtFirst.Text = c.FirstName; txtLast.Text = c.LastName;
        txtPhone.Text = c.Phone; txtLicense.Text = c.LicenseNo;
        txtCompany.Text = c is CorporateCustomer cc ? cc.CompanyName : "";
    }

    private void ClearForm()
    {
        txtFirst.Clear(); txtLast.Clear(); txtPhone.Clear(); txtLicense.Clear(); txtCompany.Clear();
        grid.CurrentCell = null; // seçili satır kalırsa form tekrar dolardı
        grid.ClearSelection();
    }

    private void OnAdd()
    {
        try
        {
            _s.AddCustomer(cmbType.Text, txtFirst.Text, txtLast.Text, txtPhone.Text, txtLicense.Text, txtCompany.Text);
            ReloadGrid(); ClearForm();
            Ui.Info("Müşteri başarıyla eklendi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }

    private void OnUpdate()
    {
        var c = Selected();
        if (c == null) { Ui.Error("Güncellemek için tablodan müşteri seçiniz."); return; }
        if (cmbType.Text != c.CustomerType) { Ui.Error("Müşteri türü değiştirilemez."); return; }
        try
        {
            _s.UpdateCustomer(c, txtFirst.Text, txtLast.Text, txtPhone.Text, txtLicense.Text, txtCompany.Text);
            ReloadGrid();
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
            ReloadGrid(); ClearForm();
            Ui.Info("Müşteri silindi.");
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }
}
