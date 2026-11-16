namespace VehicleRentalSystem.Models;

/// <summary>Ek sürücü: kiralama süresinden bağımsız, tek seferlik sabit ücrettir.</summary>
public class AdditionalDriver : ExtraService
{
    public AdditionalDriver() : base("Ek Sürücü", 200m) { }

    public override string PriceInfo => $"{UnitPrice:N0} TL tek sefer";

    public override decimal CalculateCost(int days) => UnitPrice;
}
