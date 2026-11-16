namespace VehicleRentalSystem.Models;

/// <summary>
/// Soyutlama: Tüm ekstra hizmetlerin ortak taban sınıfı. Bedel hesabını alt sınıf belirler (çok biçimlilik).
/// Kapsülleme: ad ve birim fiyat doğrulamalı property'lerle korunur.
/// </summary>
public abstract class ExtraService : IExtraService
{
    private string _name;
    private decimal _unitPrice;

    protected ExtraService(string name, decimal unitPrice)
    {
        Name = name;
        UnitPrice = unitPrice;
    }

    public string Name
    {
        get => _name;
        private set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Hizmet adı boş olamaz.");
            _name = value.Trim();
        }
    }

    public decimal UnitPrice
    {
        get => _unitPrice;
        private set
        {
            if (value <= 0) throw new ArgumentException("Hizmet ücreti sıfırdan büyük olmalıdır.");
            _unitPrice = value;
        }
    }

    public virtual string PriceInfo => $"{UnitPrice:N0} TL/gün";

    public abstract decimal CalculateCost(int days);

    public override string ToString() => $"{Name}  (+{PriceInfo})";
}
