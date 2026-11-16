namespace VehicleRentalSystem.Models;

/// <summary>Kalıtım: Sedan. 7 gün ve üzeri kiralamada %10 indirim uygular.</summary>
public class Sedan : Vehicle
{
    private int _doorCount;

    public Sedan(int id, string plate, string brand, string model, int year, decimal dailyPrice,
                 FuelType fuel, TransmissionType transmission, int doorCount)
        : base(id, plate, brand, model, year, dailyPrice, fuel, transmission)
    {
        DoorCount = doorCount;
    }

    public int DoorCount
    {
        get => _doorCount;
        set
        {
            if (value < 2 || value > 6) throw new ArgumentException("Kapı sayısı 2-6 arasında olmalıdır.");
            _doorCount = value;
        }
    }

    public override string VehicleType => "Sedan";
    public override string ExtraInfo => $"{DoorCount} kapı";

    public override decimal CalculateRentalPrice(int days)
    {
        decimal total = DailyPrice * days;
        return days >= 7 ? total * 0.90m : total;
    }
}
