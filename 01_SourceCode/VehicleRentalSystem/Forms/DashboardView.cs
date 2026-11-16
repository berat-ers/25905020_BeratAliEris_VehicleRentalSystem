using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class DashboardView : UserControl
{
    public DashboardView(RentalService s)
    {
        Ui.Init(this);
        Ui.Title(this, "Ana Sayfa");
        Ui.Lbl(this, "Alers Araç Kiralama - Genel Durum", 22, 55);

        // Değerler koleksiyonlardan hesaplanır, sabit değildir.
        var cards = new (string Title, string Icon, string Value, Color Color)[]
        {
            ("Toplam Araç", "🚗", s.TotalVehicles.ToString(), Color.SteelBlue),
            ("Müsait Araç", "✅", s.AvailableVehicles.ToString(), Color.SeaGreen),
            ("Kiradaki Araç", "🔑", s.RentedVehicles.ToString(), Color.DarkOrange),
            ("Toplam Müşteri", "👥", s.TotalCustomers.ToString(), Color.SlateBlue),
            ("Aktif Kiralama", "📄", s.ActiveRentals.ToString(), Color.Firebrick),
            ("Toplam Gelir", "💰", $"{s.TotalRevenue:N0} TL", Color.Teal),
        };

        for (int i = 0; i < cards.Length; i++)
        {
            var p = new Panel
            {
                Left = 22 + (i % 3) * 230, Top = 100 + (i / 3) * 140, Width = 210, Height = 120,
                BackColor = cards[i].Color, BorderStyle = BorderStyle.FixedSingle
            };
            p.Controls.Add(new Label { Text = cards[i].Title, ForeColor = Color.White, Left = 12, Top = 10, AutoSize = true });
            p.Controls.Add(new Label
            {
                Text = cards[i].Value, ForeColor = Color.White, Left = 12, Top = 45, AutoSize = true,
                Font = new Font("Segoe UI", cards[i].Value.Length > 6 ? 20 : 28, FontStyle.Bold)
            });
            p.Controls.Add(new Label
            {
                Text = cards[i].Icon, ForeColor = Color.White, Left = 150, Top = 6, AutoSize = true,
                Font = new Font("Segoe UI Emoji", 18)
            });
            Controls.Add(p);
        }
    }
}
