namespace VehicleRentalSystem.Models;

/// <summary>Kalıtım: Ticari araç. Ücrete farklı bir KDV oranı (%10) eklenir.</summary>
public class CommercialVehicle : Vehicle
{
    private const decimal VatRate = 0.10m;
    private int _loadCapacityKg;

    public CommercialVehicle(int id, string plate, string brand, string model, int year, decimal dailyPrice,
                             FuelType fuel, TransmissionType transmission, int loadCapacityKg)
        : base(id, plate, brand, model, year, dailyPrice, fuel, transmission)
    {
        LoadCapacityKg = loadCapacityKg;
    }

    public int LoadCapacityKg
    {
        get => _loadCapacityKg;
        set
        {
            if (value < 1 || value > 50000) throw new ArgumentException("Yük kapasitesi 1 ile 50.000 kg arasında olmalıdır.");
            _loadCapacityKg = value;
        }
    }

    public override string VehicleType => "Ticari";
    public override string ExtraInfo => $"{LoadCapacityKg} kg";

    public override decimal CalculateRentalPrice(int days) =>
        DailyPrice * days * (1 + VatRate);
}
