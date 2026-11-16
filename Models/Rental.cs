namespace VehicleRentalSystem.Models;

/// <summary>Bir müşterinin bir aracı belirli tarihler arasında kiralama kaydı.</summary>
public class Rental
{
    public Rental(int id, Customer customer, Vehicle vehicle, DateTime startDate, DateTime endDate)
    {
        Id = id;
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
        StartDate = startDate.Date;
        EndDate = endDate.Date;
        TotalDays = CalculateDays(StartDate, EndDate);
        TotalPrice = vehicle.CalculateRentalPrice(TotalDays); // polimorfik çağrı
        Status = RentalStatus.Aktif;
    }

    public int Id { get; }
    public Customer Customer { get; }
    public Vehicle Vehicle { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public int TotalDays { get; }
    public decimal TotalPrice { get; }
    public RentalStatus Status { get; private set; }

    /// <summary>Gün sayısı; aynı gün alıp bırakma 1 gün sayılır.</summary>
    public static int CalculateDays(DateTime start, DateTime end)
    {
        if (end.Date < start.Date) throw new ArgumentException("Bitiş tarihi başlangıç tarihinden önce olamaz.");
        return Math.Max(1, (end.Date - start.Date).Days);
    }

    public void Complete()
    {
        Status = RentalStatus.Tamamlandi;
        Vehicle.MarkReturned();
    }
}
