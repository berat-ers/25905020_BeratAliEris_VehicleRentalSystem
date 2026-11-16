namespace VehicleRentalSystem.Models;

/// <summary>Kalıtım: SUV. Günlük ücrete %20 arazi sigortası eklenir.</summary>
public class Suv : Vehicle
{
    private const decimal InsuranceRate = 0.20m;
    private int _seatCount;

    public Suv(int id, string plate, string brand, string model, int year, decimal dailyPrice,
               FuelType fuel, TransmissionType transmission, int seatCount)
        : base(id, plate, brand, model, year, dailyPrice, fuel, transmission)
    {
        SeatCount = seatCount;
    }

    public int SeatCount
    {
        get => _seatCount;
        set
        {
            if (value < 2 || value > 9) throw new ArgumentException("Koltuk sayısı 2-9 arasında olmalıdır.");
            _seatCount = value;
        }
    }

    public override string VehicleType => "SUV";
    public override string ExtraInfo => $"{SeatCount} koltuk";

    public override decimal CalculateRentalPrice(int days) =>
        DailyPrice * days * (1 + InsuranceRate);
}
