namespace VehicleRentalSystem.Models;

/// <summary>Bir müşterinin bir aracı belirli tarihler arasında kiralama kaydı (ekstralar, promosyon ve gecikme dahil).</summary>
public class Rental
{
    public const int MaxDays = 365;
    public const decimal LateFeeRate = 1.5m; // gecikme: gecikilen gün x günlük ücret x %150

    public Rental(int id, Customer customer, Vehicle vehicle, DateTime startDate, DateTime endDate,
                  IEnumerable<IExtraService> extras = null, PromoCode promo = null)
    {
        Id = id;
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
        StartDate = startDate.Date;
        EndDate = endDate.Date;
        TotalDays = CalculateDays(StartDate, EndDate);

        // Fiyat adımları: günlük ücret x gün -> araç türü farkı -> müşteri indirimi -> ekstralar -> promosyon
        DailyTotal = Money(vehicle.DailyPrice * TotalDays);                      // şartname formülü
        BasePrice = Money(vehicle.CalculateRentalPrice(TotalDays));              // polimorfik (araç türüne göre)
        CustomerDiscount = BasePrice - Money(customer.ApplyDiscount(BasePrice)); // müşteri türüne göre indirim
        Extras = (extras ?? Enumerable.Empty<IExtraService>()).Distinct().ToList();
        ExtrasTotal = Money(Extras.Sum(x => x.CalculateCost(TotalDays)));        // polimorfik (hizmet türüne göre)
        decimal subtotal = BasePrice - CustomerDiscount + ExtrasTotal;
        Promo = promo;
        PromoDiscount = promo == null ? 0m : subtotal - Money(promo.ApplyDiscount(subtotal));
        TotalPrice = subtotal - PromoDiscount;
        Status = RentalStatus.Aktif;
    }

    public int Id { get; }
    public Customer Customer { get; }
    public Vehicle Vehicle { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public int TotalDays { get; }
    public decimal DailyTotal { get; }                         // günlük ücret x gün
    public decimal BasePrice { get; }                          // araç türüne göre hesaplanan araç bedeli
    public decimal TypeAdjustment => BasePrice - DailyTotal;   // tür farkı (indirim/sigorta/KDV)
    public decimal CustomerDiscount { get; }
    public IReadOnlyList<IExtraService> Extras { get; }
    public decimal ExtrasTotal { get; }
    public PromoCode Promo { get; }
    public decimal PromoDiscount { get; }
    public decimal TotalPrice { get; }                         // kiralama anındaki toplam
    public RentalStatus Status { get; private set; }

    // İade sonrası dolan alanlar
    public DateTime? ReturnDate { get; private set; }
    public int LateDays { get; private set; }
    public decimal LateFee { get; private set; }
    public decimal GrandTotal => TotalPrice + LateFee;         // ödenecek nihai tutar

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Gün sayısı; aynı gün alıp bırakma 1 gün sayılır.</summary>
    public static int CalculateDays(DateTime start, DateTime end)
    {
        if (end.Date < start.Date) throw new ArgumentException("Bitiş tarihi başlangıç tarihinden önce olamaz.");
        int days = Math.Max(1, (end.Date - start.Date).Days);
        if (days > MaxDays) throw new ArgumentException($"Kiralama süresi en fazla {MaxDays} gün olabilir.");
        return days;
    }

    /// <summary>Bitiş tarihinden sonra geçen gün sayısı (zamanında iadede 0).</summary>
    public int GetLateDays(DateTime returnDate) => Math.Max(0, (returnDate.Date - EndDate).Days);

    public decimal GetLateFee(DateTime returnDate) =>
        Money(Vehicle.DailyPrice * GetLateDays(returnDate) * LateFeeRate);

    /// <summary>İadeyi tamamlar: gecikme ücretini hesaplar, durumu günceller ve aracı müsait yapar.</summary>
    public void Complete(DateTime returnDate)
    {
        if (Status != RentalStatus.Aktif) throw new InvalidOperationException("Bu kiralama zaten tamamlanmış.");
        if (returnDate.Date < StartDate) throw new ArgumentException("İade tarihi kiralama başlangıcından önce olamaz.");
        if (GetLateDays(returnDate) > MaxDays) throw new ArgumentException($"Gecikme en fazla {MaxDays} gün olabilir.");

        ReturnDate = returnDate.Date;
        LateDays = GetLateDays(returnDate);
        LateFee = GetLateFee(returnDate);
        Status = RentalStatus.Tamamlandi;
        Vehicle.MarkReturned();
    }
}
