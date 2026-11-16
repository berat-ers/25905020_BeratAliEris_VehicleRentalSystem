namespace VehicleRentalSystem.Models;

/// <summary>Navigasyon cihazı: günlük ücretlidir.</summary>
public class GpsNavigation : ExtraService
{
    public GpsNavigation() : base("Navigasyon", 60m) { }

    public override decimal CalculateCost(int days) => UnitPrice * days;
}
