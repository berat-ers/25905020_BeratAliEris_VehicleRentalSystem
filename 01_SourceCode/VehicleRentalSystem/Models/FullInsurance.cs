namespace VehicleRentalSystem.Models;

/// <summary>Tam kasko: günlük ücretlidir; 7 gün ve üzeri kiralamada %10 indirim uygulanır.</summary>
public class FullInsurance : ExtraService
{
    public FullInsurance() : base("Tam Kasko", 250m) { }

    public override decimal CalculateCost(int days)
    {
        decimal total = UnitPrice * days;
        return days >= 7 ? total * 0.90m : total;
    }
}
