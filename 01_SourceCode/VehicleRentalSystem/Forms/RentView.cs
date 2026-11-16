using VehicleRentalSystem.Helpers;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class RentView : UserControl
{
    private readonly RentalService _s;
    private readonly ComboBox cmbCustomer, cmbVehicle;
    private readonly DateTimePicker dtpStart, dtpEnd;
    private readonly TextBox txtPromo;
    private readonly CheckedListBox clbExtras;
    private readonly Label lblDays, lblDaily, lblAdjust, lblCustDiscount, lblExtras, lblPromo, lblPrice;
    private readonly PictureBox picVehicle;

    /// <param name="preselect">Katalogdan gelindiyse önceden seçili gelecek araç (müsaitse).</param>
    public RentView(RentalService service, Vehicle preselect = null)
    {
        _s = service;
        Ui.Init(this);
        Ui.Title(this, "Araç Kiralama");

        Ui.Lbl(this, "Müşteri", 20, 70);
        cmbCustomer = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 170, 67, 420);
        Ui.Lbl(this, "Müsait Araç", 20, 115);
        cmbVehicle = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 170, 112, 420);
        Ui.Lbl(this, "Başlangıç Tarihi", 20, 160);
        dtpStart = Ui.Add(this, new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today }, 170, 157, 160);
        Ui.Lbl(this, "Bitiş Tarihi", 20, 205);
        dtpEnd = Ui.Add(this, new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(1) }, 170, 202, 160);
        Ui.Lbl(this, "Promosyon Kodu", 20, 250);
        txtPromo = Ui.Add(this, new TextBox { MaxLength = 20, CharacterCasing = CharacterCasing.Upper }, 170, 247, 160);
        Ui.Lbl(this, "(örn. ALERS10)", 340, 250).ForeColor = Color.DimGray;

        picVehicle = Ui.Add(this, new PictureBox
        {
            Height = 173, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(241, 245, 249)
        }, 620, 67, 260);

        Ui.Lbl(this, "Ekstra Hizmetler", 620, 250);
        clbExtras = Ui.Add(this, new CheckedListBox { CheckOnClick = true, Height = 100 }, 620, 278, 260);
        foreach (IExtraService x in _s.AvailableExtras) clbExtras.Items.Add(x);

        lblDays = Ui.Lbl(this, "Gün: -", 20, 295);
        lblDaily = Ui.Lbl(this, "Günlük ücret x gün: -", 20, 320);
        lblAdjust = Ui.Lbl(this, "Araç türü farkı: -", 20, 345);
        lblCustDiscount = Ui.Lbl(this, "Müşteri indirimi: -", 20, 370);
        lblExtras = Ui.Lbl(this, "Ekstra hizmetler: -", 20, 395);
        lblPromo = Ui.Lbl(this, "Promosyon: -", 20, 420);
        lblPrice = Ui.Lbl(this, "Toplam Ücret: -", 20, 455);
        lblPrice.Font = new Font("Segoe UI", 13, FontStyle.Bold);

        Ui.Btn(this, "Kirala", 170, 510, (s, e) => OnRent(), 160);

        LoadData();
        if (preselect != null && preselect.IsAvailable) cmbVehicle.SelectedItem = preselect;
        // Olaylar veriler yüklendikten sonra bağlanır.
        cmbCustomer.SelectedIndexChanged += (s, e) => UpdatePreview();
        cmbVehicle.SelectedIndexChanged += (s, e) => UpdatePreview();
        dtpStart.ValueChanged += (s, e) => UpdatePreview();
        dtpEnd.ValueChanged += (s, e) => UpdatePreview();
        txtPromo.TextChanged += (s, e) => UpdatePreview();
        // ItemCheck, işaret değişmeden önce tetiklenir; hesaplama bu yüzden olay bittikten sonra yapılır.
        clbExtras.ItemCheck += (s, e) => BeginInvoke(new Action(UpdatePreview));
        UpdatePreview();
    }

    private void LoadData()
    {
        cmbCustomer.DataSource = _s.Customers.ToList();
        cmbVehicle.DataSource = _s.GetAvailableVehicles().ToList(); // yalnızca müsait araçlar
    }

    private List<IExtraService> GetExtras() => clbExtras.CheckedItems.Cast<IExtraService>().ToList();

    private void ResetSummary(string priceText)
    {
        lblDays.Text = "Gün: -"; lblDaily.Text = "Günlük ücret x gün: -"; lblAdjust.Text = "Araç türü farkı: -";
        lblCustDiscount.Text = "Müşteri indirimi: -";
        lblExtras.Text = "Ekstra hizmetler: -"; lblPromo.Text = "Promosyon: -";
        lblPrice.Text = priceText;
    }

    /// <summary>
    /// Fiyat özeti: gerçek kiralama kaydıyla aynı Rental sınıfı kullanılarak hesaplanır, böylece
    /// önizleme ile kayıt arasında fark oluşmaz. Ücret araç türüne (polimorfizm), müşteri türüne,
    /// seçilen ekstralara ve promosyon koduna göre değişir.
    /// </summary>
    private void UpdatePreview()
    {
        if (IsDisposed) return;
        var v = cmbVehicle.SelectedItem as Vehicle;
        var c = cmbCustomer.SelectedItem as Customer;
        picVehicle.Image = v == null ? null : VehicleImages.Get(v.ImageKey);
        if (v == null || c == null)
        {
            ResetSummary("Toplam Ücret: -");
            return;
        }
        try
        {
            if (dtpStart.Value.Date < DateTime.Today) throw new ArgumentException("Başlangıç tarihi bugünden önce olamaz.");
            PromoCode promo = _s.FindPromo(txtPromo.Text);
            var r = new Rental(0, c, v, dtpStart.Value, dtpEnd.Value, GetExtras(), promo);
            lblDays.Text = $"Gün: {r.TotalDays}";
            lblDaily.Text = $"Günlük ücret x gün: {v.DailyPrice:N2} x {r.TotalDays} = {r.DailyTotal:N2} TL";
            lblAdjust.Text = $"Araç türü farkı ({v.VehicleType}): {r.TypeAdjustment:N2} TL";
            lblCustDiscount.Text = $"Müşteri indirimi (%{c.DiscountRate * 100:0}): -{r.CustomerDiscount:N2} TL";
            lblExtras.Text = $"Ekstra hizmetler: +{r.ExtrasTotal:N2} TL";
            lblPromo.Text = promo == null
                ? "Promosyon: -"
                : $"Promosyon {promo.Code} - {promo.Description}: -{r.PromoDiscount:N2} TL";
            lblPrice.Text = $"Toplam Ücret: {r.TotalPrice:N2} TL";
        }
        catch (ArgumentException ex)
        {
            ResetSummary(ex.Message);
        }
    }

    private void OnRent()
    {
        try
        {
            var r = _s.Rent(cmbCustomer.SelectedItem as Customer, cmbVehicle.SelectedItem as Vehicle,
                dtpStart.Value, dtpEnd.Value, GetExtras(), txtPromo.Text);
            Ui.Info($"Kiralama oluşturuldu.\nGün: {r.TotalDays}\nGünlük ücret x gün: {r.DailyTotal:N2} TL\n" +
                    $"Araç türü farkı: {r.TypeAdjustment:N2} TL\n" +
                    $"Müşteri indirimi: -{r.CustomerDiscount:N2} TL\nEkstralar: +{r.ExtrasTotal:N2} TL\n" +
                    $"Promosyon: -{r.PromoDiscount:N2} TL\nToplam: {r.TotalPrice:N2} TL");
            LoadData();
            txtPromo.Clear();
            for (int i = 0; i < clbExtras.Items.Count; i++) clbExtras.SetItemChecked(i, false);
            UpdatePreview();
        }
        catch (Exception ex) { Ui.Error(ex.Message); }
    }
}
