namespace VehicleRentalSystem.Models;

/// <summary>Promosyon kodu. IDiscountable arayüzünü uygular; indirim oranı kod tarafından belirlenir.</summary>
public class PromoCode : IDiscountable
{
    public PromoCode(string code, decimal rate, string description)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Promosyon kodu boş olamaz.");
        if (rate <= 0 || rate > 0.5m) throw new ArgumentException("İndirim oranı %0 ile %50 arasında olmalıdır.");
        Code = code.Trim().ToUpperInvariant();
        DiscountRate = rate;
        Description = description ?? "";
    }

    public string Code { get; }
    public string Description { get; }
    public decimal DiscountRate { get; }

    public decimal ApplyDiscount(decimal amount) => amount * (1 - DiscountRate);
}
