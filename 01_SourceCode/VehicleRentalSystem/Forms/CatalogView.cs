using VehicleRentalSystem.Helpers;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

/// <summary>Araç kataloğu: fotoğraflı kartlar, arama kutusu ve LINQ tabanlı filtreleme/sıralama.</summary>
public class CatalogView : UserControl
{
    private readonly RentalService _s;
    private readonly Action<Vehicle> _onRent;
    private readonly TextBox txtSearch;
    private readonly ComboBox cmbType, cmbFuel, cmbTransmission, cmbSort;
    private readonly ComboBox cmbPrice;
    // 0 = fiyat sınırı yok. Seçenekler sabit olduğu için geçersiz değer girilemez.
    private static readonly decimal[] PriceLimits = { 0m, 1500m, 2000m, 2500m, 3000m };
    private readonly CheckBox chkAvailable;
    private readonly Label lblCount;
    private readonly FlowLayoutPanel flow;

    public CatalogView(RentalService service, Action<Vehicle> onRent)
    {
        _s = service;
        _onRent = onRent;
        Ui.Init(this);
        Ui.Title(this, "Araç Kataloğu");

        // 1. satır: arama + tür + yakıt
        Ui.Lbl(this, "Ara", 20, 58);
        txtSearch = Ui.Add(this, new TextBox { MaxLength = 30, PlaceholderText = "plaka, marka, model" }, 70, 55, 200);
        Ui.Lbl(this, "Tür", 290, 58);
        cmbType = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 340, 55, 110);
        cmbType.Items.AddRange(new object[] { "Tümü", "Sedan", "Hatchback", "SUV", "Ticari" });
        Ui.Lbl(this, "Yakıt", 470, 58);
        cmbFuel = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 520, 55, 110);
        cmbFuel.Items.Add("Tümü");
        foreach (FuelType f in Enum.GetValues<FuelType>()) cmbFuel.Items.Add(f);

        // 2. satır: vites + en yüksek ücret + sadece müsait + sıralama
        Ui.Lbl(this, "Vites", 20, 93);
        cmbTransmission = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 70, 90, 110);
        cmbTransmission.Items.Add("Tümü");
        foreach (TransmissionType t in Enum.GetValues<TransmissionType>()) cmbTransmission.Items.Add(t);
        Ui.Lbl(this, "Günlük fiyat", 200, 93);
        cmbPrice = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 290, 90, 150);
        cmbPrice.Items.AddRange(new object[] { "Sınırsız", "1.500 TL'ye kadar", "2.000 TL'ye kadar", "2.500 TL'ye kadar", "3.000 TL'ye kadar" });
        chkAvailable = Ui.Add(this, new CheckBox { Text = "Sadece müsait" }, 460, 91, 130);
        Ui.Lbl(this, "Sırala", 600, 93);
        cmbSort = Ui.Add(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 660, 90, 150);
        cmbSort.Items.AddRange(new object[] { "Varsayılan", "Fiyat (artan)", "Fiyat (azalan)", "Marka - Model" });

        lblCount = Ui.Lbl(this, "", 20, 128);
        flow = new FlowLayoutPanel
        {
            Left = 20, Top = 155, Width = 900, Height = 440, AutoScroll = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };
        Controls.Add(flow);

        cmbType.SelectedIndex = 0;
        cmbFuel.SelectedIndex = 0;
        cmbTransmission.SelectedIndex = 0;
        cmbPrice.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
        Reload();

        // Olaylar ilk yüklemeden sonra bağlanır; her değişiklikte liste yenilenir.
        txtSearch.TextChanged += (s, e) => Reload();
        cmbType.SelectedIndexChanged += (s, e) => Reload();
        cmbFuel.SelectedIndexChanged += (s, e) => Reload();
        cmbTransmission.SelectedIndexChanged += (s, e) => Reload();
        cmbSort.SelectedIndexChanged += (s, e) => Reload();
        cmbPrice.SelectedIndexChanged += (s, e) => Reload();
        chkAvailable.CheckedChanged += (s, e) => Reload();
    }

    private void Reload()
    {
        string type = cmbType.SelectedIndex > 0 ? cmbType.Text : null;
        FuelType? fuel = cmbFuel.SelectedItem is FuelType f ? (FuelType?)f : null;
        TransmissionType? trans = cmbTransmission.SelectedItem is TransmissionType t ? (TransmissionType?)t : null;
        var sort = (VehicleSort)Math.Max(0, cmbSort.SelectedIndex);

        decimal maxPrice = PriceLimits[Math.Clamp(cmbPrice.SelectedIndex, 0, PriceLimits.Length - 1)];
        var list = _s.SearchVehicles(txtSearch.Text, type, fuel, trans, maxPrice, chkAvailable.Checked, sort);

        flow.SuspendLayout();
        try
        {
            var old = flow.Controls.Cast<Control>().ToList();
            flow.Controls.Clear();
            foreach (Control c in old) c.Dispose();
            foreach (Vehicle v in list) flow.Controls.Add(BuildCard(v));
        }
        finally
        {
            flow.ResumeLayout();
        }
        lblCount.Text = list.Count == 0 ? "Kriterlere uyan araç bulunamadı." : $"{list.Count} araç listeleniyor";
    }

    private Control BuildCard(Vehicle v)
    {
        var card = new Panel
        {
            Width = 270, Height = 290, Margin = new Padding(6),
            BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White
        };

        var pic = new PictureBox
        {
            Left = 6, Top = 6, Width = 256, Height = 160, SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(241, 245, 249), Image = VehicleImages.Get(v.ImageKey)
        };
        if (pic.Image == null)
            pic.Controls.Add(new Label { Text = "Fotoğraf yok", AutoSize = true, Left = 85, Top = 70 });
        card.Controls.Add(pic);

        card.Controls.Add(new Label
        {
            Text = $"{v.Brand} {v.Model}", Left = 8, Top = 172, Width = 256, Height = 24,
            AutoEllipsis = true, Font = new Font("Segoe UI", 11, FontStyle.Bold)
        });
        card.Controls.Add(new Label
        {
            Text = $"{v.VehicleType} · {v.Year} · {v.Fuel} · {v.Transmission}",
            Left = 8, Top = 198, Width = 256, Height = 20, AutoEllipsis = true, ForeColor = Color.DimGray,
            Font = new Font("Segoe UI", 9)
        });
        card.Controls.Add(new Label
        {
            Text = $"{v.Plate}  |  {v.ExtraInfo}", Left = 8, Top = 218, Width = 256, Height = 20,
            AutoEllipsis = true, ForeColor = Color.DimGray, Font = new Font("Segoe UI", 9)
        });
        card.Controls.Add(new Label
        {
            Text = $"{v.DailyPrice:N0} TL / gün", Left = 8, Top = 242, Width = 140, Height = 22,
            ForeColor = Color.SteelBlue, Font = new Font("Segoe UI", 11, FontStyle.Bold)
        });
        card.Controls.Add(new Label
        {
            Text = v.StatusText, Left = 8, Top = 264, Width = 90, Height = 20,
            ForeColor = v.IsAvailable ? Color.SeaGreen : Color.Firebrick, Font = new Font("Segoe UI", 9, FontStyle.Bold)
        });

        var btn = new Button
        {
            Text = v.IsAvailable ? "Kirala" : "Kirada", Left = 152, Top = 242, Width = 108, Height = 32,
            Enabled = v.IsAvailable
        };
        btn.Click += (s, e) => _onRent?.Invoke(v);
        card.Controls.Add(btn);
        return card;
    }
}
