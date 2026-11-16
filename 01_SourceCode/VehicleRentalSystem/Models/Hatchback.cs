namespace VehicleRentalSystem.Models;

/// <summary>Kalıtım: Hatchback. 5 gün ve üzeri kiralamada %5 indirim uygular.</summary>
public class Hatchback : Vehicle
{
    private int _doorCount;

    public Hatchback(int id, string plate, string brand, string model, int year, decimal dailyPrice,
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
            if (value < 3 || value > 5) throw new ArgumentException("Kapı sayısı 3-5 arasında olmalıdır.");
            _doorCount = value;
        }
    }

    public override string VehicleType => "Hatchback";
    public override string ExtraInfo => $"{DoorCount} kapı";

    public override decimal CalculateRentalPrice(int days)
    {
        decimal total = DailyPrice * days;
        return days >= 5 ? total * 0.95m : total;
    }
}
