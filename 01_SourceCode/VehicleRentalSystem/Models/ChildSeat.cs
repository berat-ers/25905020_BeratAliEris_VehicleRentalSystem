namespace VehicleRentalSystem.Models;

/// <summary>Çocuk koltuğu: günlük ücretlidir (gün sayısı x günlük ücret).</summary>
public class ChildSeat : ExtraService
{
    public ChildSeat() : base("Çocuk Koltuğu", 100m) { }

    public override decimal CalculateCost(int days) => UnitPrice * days;
}
