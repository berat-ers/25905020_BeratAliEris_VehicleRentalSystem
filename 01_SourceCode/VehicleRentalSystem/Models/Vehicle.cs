using VehicleRentalSystem.Helpers;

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
    private string _imageKey;

    protected Vehicle(int id, string plate, string brand, string model, int year,
                      decimal dailyPrice, FuelType fuel, TransmissionType transmission)
    {
        Id = id;
        Plate = plate;
        Brand = brand;
        Model = model;
        Year = year;
        DailyPrice = dailyPrice;
        Fuel = fuel;
        Transmission = transmission;
        Status = VehicleStatus.Musait;
    }

    public int Id { get; }
    public VehicleStatus Status { get; private set; }
    public FuelType Fuel { get; set; }
    public TransmissionType Transmission { get; set; }

    public string Plate
    {
        get => _plate;
        set
        {
            Validator.Check(Validator.PlateError(value));
            _plate = Validator.NormalizePlate(value);
        }
    }

    public string Brand
    {
        get => _brand;
        set
        {
            Validator.Check(Validator.TextError(value, "Marka", true));
            _brand = value.Trim();
        }
    }

    public string Model
    {
        get => _model;
        set
        {
            Validator.Check(Validator.TextError(value, "Model"));
            _model = value.Trim();
        }
    }

    public int Year
    {
        get => _year;
        set
        {
            Validator.Check(Validator.YearError(value));
            _year = value;
        }
    }

    public decimal DailyPrice
    {
        get => _dailyPrice;
        set
        {
            Validator.Check(Validator.PriceError(value));
            _dailyPrice = value;
        }
    }

    /// <summary>Araç fotoğrafının anahtarı (Images klasöründeki dosya adı). Boş olabilir.</summary>
    public string ImageKey
    {
        get => _imageKey;
        set
        {
            string k = (value ?? "").Trim().ToLowerInvariant();
            if (!VehicleImages.IsValidKey(k)) throw new ArgumentException("Geçersiz araç fotoğrafı.");
            _imageKey = k.Length == 0 ? null : k;
        }
    }

    public bool IsAvailable => Status == VehicleStatus.Musait;
    public string StatusText => Status == VehicleStatus.Musait ? "Müsait" : "Kirada";

    /// <summary>Araç türünün görünen adı (alt sınıf belirler).</summary>
    public abstract string VehicleType { get; }

    /// <summary>Türe özgü bilgi metni (ör. "4 kapı"). Alt sınıf belirler.</summary>
    public abstract string ExtraInfo { get; }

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
