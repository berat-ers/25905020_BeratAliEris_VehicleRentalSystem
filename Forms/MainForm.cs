using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

/// <summary>Ana pencere: sol menü + sağda modül (UserControl) alanı.</summary>
public class MainForm : Form
{
    private readonly RentalService _service = new();
    private readonly Panel _content = new() { Dock = DockStyle.Fill };

    public MainForm()
    {
        Text = "Alers - Araç Kiralama Yönetim Sistemi";
        Width = 1100; Height = 680;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);

        _service.SeedData();

        var menu = new Panel { Dock = DockStyle.Left, Width = 190, BackColor = Color.FromArgb(30, 41, 59) };
        var brand = new Label
        {
            Text = "ALERS", ForeColor = Color.White, Dock = DockStyle.Top, Height = 70,
            TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 20, FontStyle.Bold)
        };

        // Dock=Top olduğu için ters sırayla ekliyoruz.
        AddMenuButton(menu, "Araç İade", () => new ReturnView(_service));
        AddMenuButton(menu, "Araç Kiralama", () => new RentView(_service));
        AddMenuButton(menu, "Müşteri Yönetimi", () => new CustomerView(_service));
        AddMenuButton(menu, "Araç Yönetimi", () => new VehicleView(_service));
        AddMenuButton(menu, "Ana Sayfa", () => new DashboardView(_service));
        menu.Controls.Add(brand);

        Controls.Add(_content);
        Controls.Add(menu);
        ShowView(new DashboardView(_service));
    }

    private void AddMenuButton(Panel menu, string text, Func<UserControl> factory)
    {
        var b = new Button
        {
            Text = text, Dock = DockStyle.Top, Height = 50, FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White, BackColor = Color.FromArgb(30, 41, 59)
        };
        b.FlatAppearance.BorderSize = 0;
        b.Click += (s, e) => ShowView(factory()); // her tıklamada güncel veriyle yeni görünüm
        menu.Controls.Add(b);
    }

    private void ShowView(UserControl view)
    {
        foreach (Control old in _content.Controls) old.Dispose();
        _content.Controls.Clear();
        view.Dock = DockStyle.Fill;
        _content.Controls.Add(view);
    }
}
