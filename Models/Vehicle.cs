namespace VehicleRentalSystem.Models;

/// <summary>
/// Soyutlama: Tüm araçların ortak alanlarını tutan abstract sınıf.
/// Kapsülleme: alanlar private, erişim doğrulamalı property'lerle.
/// </summary>
public abstract class Vehicle : IRentable
{
    private string _plate;
    private string _brand;
    private string _model;
    private int _year;
    private decimal _dailyPrice;

    protected Vehicle(int id, string plate, string brand, string model, int year, decimal dailyPrice)
    {
        Id = id;
        Plate = plate;
        Brand = brand;
        Model = model;
        Year = year;
        DailyPrice = dailyPrice;
        Status = VehicleStatus.Musait;
    }

    public int Id { get; }
    public VehicleStatus Status { get; private set; }

    public string Plate
    {
        get => _plate;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Plaka boş olamaz.");
            _plate = value.Trim().ToUpperInvariant();
        }
    }

    public string Brand
    {
        get => _brand;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Marka boş olamaz.");
            _brand = value.Trim();
        }
    }

    public string Model
    {
        get => _model;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Model boş olamaz.");
            _model = value.Trim();
        }
    }

    public int Year
    {
        get => _year;
        set
        {
            if (value < 1980 || value > DateTime.Now.Year + 1)
                throw new ArgumentException("Üretim yılı geçersiz.");
            _year = value;
        }
    }

    public decimal DailyPrice
    {
        get => _dailyPrice;
        set
        {
            if (value <= 0) throw new ArgumentException("Günlük kira ücreti sıfırdan büyük olmalıdır.");
            _dailyPrice = value;
        }
    }

    public bool IsAvailable => Status == VehicleStatus.Musait;
    public string StatusText => Status == VehicleStatus.Musait ? "Müsait" : "Kirada";

    /// <summary>Araç türünün görünen adı (alt sınıf belirler).</summary>
    public abstract string VehicleType { get; }

    /// <summary>Çok biçimlilik: ücret hesabı araç türüne göre değişir.</summary>
    public abstract decimal CalculateRentalPrice(int days);

    public void MarkRented()
    {
        if (!IsAvailable) throw new InvalidOperationException("Araç zaten kirada.");
        Status = VehicleStatus.Kirada;
    }

    public void MarkReturned() => Status = VehicleStatus.Musait;

    public override string ToString() => $"{Plate} - {Brand} {Model} ({DailyPrice:N2} TL/gün)";
}
