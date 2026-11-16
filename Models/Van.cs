namespace VehicleRentalSystem.Models;

/// <summary>Kalıtım: Ticari araç. Günlük ücrete ek olarak sabit temizlik/bakım bedeli ekler.</summary>
public class Van : Vehicle
{
    private const decimal ServiceFee = 500m;
    private int _loadCapacityKg;

    public Van(int id, string plate, string brand, string model, int year, decimal dailyPrice, int loadCapacityKg)
        : base(id, plate, brand, model, year, dailyPrice)
    {
        LoadCapacityKg = loadCapacityKg;
    }

    public int LoadCapacityKg
    {
        get => _loadCapacityKg;
        set
        {
            if (value <= 0) throw new ArgumentException("Yük kapasitesi sıfırdan büyük olmalıdır.");
            _loadCapacityKg = value;
        }
    }

    public override string VehicleType => "Ticari";

    public override decimal CalculateRentalPrice(int days) => DailyPrice * days + ServiceFee;
}
