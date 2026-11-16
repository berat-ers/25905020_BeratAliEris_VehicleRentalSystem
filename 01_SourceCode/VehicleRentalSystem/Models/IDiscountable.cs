namespace VehicleRentalSystem.Models;

/// <summary>İndirim uygulanabilen nesneler için sözleşme (interface).</summary>
public interface IDiscountable
{
    decimal DiscountRate { get; }              // 0.10 = %10
    decimal ApplyDiscount(decimal amount);     // indirimli tutarı döndürür
}
