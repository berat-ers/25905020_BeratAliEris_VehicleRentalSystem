using VehicleRentalSystem.Services;

namespace VehicleRentalSystem.Forms;

public class DashboardView : UserControl
{
    public DashboardView(RentalService s)
    {
        Ui.Title(this, "Ana Sayfa");
        Ui.Lbl(this, "Alers Araç Kiralama - Genel Durum", 22, 55);

        // Değerler koleksiyonlardan hesaplanır, sabit değildir.
        var cards = new (string Title, int Value, Color Color)[]
        {
            ("Toplam Araç", s.TotalVehicles, Color.SteelBlue),
            ("Müsait Araç", s.AvailableVehicles, Color.SeaGreen),
            ("Kiradaki Araç", s.RentedVehicles, Color.DarkOrange),
            ("Toplam Müşteri", s.TotalCustomers, Color.SlateBlue),
            ("Aktif Kiralama", s.ActiveRentals, Color.Firebrick),
        };

        for (int i = 0; i < cards.Length; i++)
        {
            var p = new Panel { Left = 22 + (i % 3) * 230, Top = 100 + (i / 3) * 140, Width = 210, Height = 120, BackColor = cards[i].Color };
            p.Controls.Add(new Label { Text = cards[i].Title, ForeColor = Color.White, Left = 12, Top = 10, AutoSize = true });
            p.Controls.Add(new Label
            {
                Text = cards[i].Value.ToString(), ForeColor = Color.White, Left = 12, Top = 40, AutoSize = true,
                Font = new Font("Segoe UI", 28, FontStyle.Bold)
            });
            Controls.Add(p);
        }
    }
}
