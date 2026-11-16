namespace VehicleRentalSystem.Models;

/// <summary>Kalıtım: Vehicle'dan türeyen otomobil sınıfı. 7+ gün kiralamada %10 indirim uygular.</summary>
public class Car : Vehicle
{
    private int _doorCount;

    public Car(int id, string plate, string brand, string model, int year, decimal dailyPrice, int doorCount)
        : base(id, plate, brand, model, year, dailyPrice)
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

    public override string VehicleType => "Otomobil";

    public override decimal CalculateRentalPrice(int days)
    {
        decimal total = DailyPrice * days;
        return days >= 7 ? total * 0.90m : total;
    }
}
