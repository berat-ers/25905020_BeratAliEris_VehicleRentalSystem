namespace VehicleRentalSystem.Models;

/// <summary>Kiralamaya eklenebilen ekstra hizmetler için ortak sözleşme (interface).</summary>
public interface IExtraService
{
    string Name { get; }
    decimal UnitPrice { get; }
    string PriceInfo { get; }                 // ekranda gösterilen fiyat açıklaması
    decimal CalculateCost(int days);          // kiralama süresine göre hizmet bedeli
}
