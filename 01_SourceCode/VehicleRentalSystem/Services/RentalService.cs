using System.Text;
using VehicleRentalSystem.Helpers;
using VehicleRentalSystem.Models;

namespace VehicleRentalSystem.Services;

/// <summary>Tüm iş mantığı burada; formlar sadece bu sınıfı çağırır.</summary>
public class RentalService
{
    private readonly List<Vehicle> _vehicles = new();
    private readonly List<Customer> _customers = new();
    private readonly List<Rental> _rentals = new();
    // Ekstra hizmetler ve promosyon kodları (kataloğu servis tutar).
    private readonly List<IExtraService> _extras = new() { new ChildSeat(), new AdditionalDriver(), new FullInsurance(), new GpsNavigation() };
    private readonly List<PromoCode> _promos = new()
    {
        new PromoCode("ALERS10", 0.10m, "Genel %10 indirim"),
        new PromoCode("HOSGELDIN", 0.15m, "Hoş geldin %15 indirim"),
        new PromoCode("OGRENCI", 0.05m, "Öğrenci %5 indirim")
    };
    private int _nextVehicleId = 1, _nextCustomerId = 1, _nextRentalId = 1;

    public IReadOnlyList<Vehicle> Vehicles => _vehicles;
    public IReadOnlyList<Customer> Customers => _customers;
    public IReadOnlyList<Rental> Rentals => _rentals;
    public IReadOnlyList<IExtraService> AvailableExtras => _extras;

    /// <summary>Kodu bulur; boşsa null (kod yok), listede yoksa hata fırlatır.</summary>
    public PromoCode FindPromo(string code)
    {
        string c = (code ?? "").Trim();
        if (c.Length == 0) return null;
        PromoCode p = _promos.FirstOrDefault(x => string.Equals(x.Code, c, StringComparison.OrdinalIgnoreCase));
        if (p == null) throw new ArgumentException("Geçersiz promosyon kodu.");
        return p;
    }

    // ---- Dashboard (koleksiyonlardan hesaplanır) ----
    public int TotalVehicles => _vehicles.Count;
    public int AvailableVehicles => _vehicles.Count(v => v.IsAvailable);
    public int RentedVehicles => _vehicles.Count(v => !v.IsAvailable);
    public int TotalCustomers => _customers.Count;
    /// <summary>Gelir: tamamlanan kiralamaların (gecikme ücreti dahil) ödenen toplamı.</summary>
    public decimal TotalRevenue => _rentals.Where(r => r.Status == RentalStatus.Tamamlandi).Sum(r => r.GrandTotal);
    public int ActiveRentals => _rentals.Count(r => r.Status == RentalStatus.Aktif);

    public IEnumerable<Vehicle> GetAvailableVehicles() => _vehicles.Where(v => v.IsAvailable);
    public IEnumerable<Rental> GetActiveRentals() => _rentals.Where(r => r.Status == RentalStatus.Aktif);

    /// <summary>
    /// LINQ ile arama + filtreleme + sıralama (katalog ve araç yönetimi ekranları kullanır).
    /// Boş/null parametre "filtre yok" demektir.
    /// </summary>
    public List<Vehicle> SearchVehicles(string text, string type, FuelType? fuel, TransmissionType? transmission,
                                        decimal maxPrice, bool onlyAvailable, VehicleSort sort)
    {
        string t = (text ?? "").Trim();
        IEnumerable<Vehicle> q = _vehicles;

        if (t.Length > 0)
            q = q.Where(v => v.Plate.Contains(t, StringComparison.OrdinalIgnoreCase)
                          || v.Brand.Contains(t, StringComparison.OrdinalIgnoreCase)
                          || v.Model.Contains(t, StringComparison.OrdinalIgnoreCase)
                          || v.VehicleType.Contains(t, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(type)) q = q.Where(v => v.VehicleType == type);
        if (fuel.HasValue) q = q.Where(v => v.Fuel == fuel.Value);
        if (transmission.HasValue) q = q.Where(v => v.Transmission == transmission.Value);
        if (maxPrice > 0) q = q.Where(v => v.DailyPrice <= maxPrice);
        if (onlyAvailable) q = q.Where(v => v.IsAvailable);

        switch (sort)
        {
            case VehicleSort.PriceAsc: return q.OrderBy(v => v.DailyPrice).ToList();
            case VehicleSort.PriceDesc: return q.OrderByDescending(v => v.DailyPrice).ToList();
            case VehicleSort.Name: return q.OrderBy(v => v.Brand).ThenBy(v => v.Model).ToList();
            default: return q.ToList();
        }
    }

    // ---- Araç ----
    /// <param name="extra">Sedan: kapı, SUV: koltuk, Ticari: yük kapasitesi (kg)</param>
    public void AddVehicle(string type, string plate, string brand, string model, int year,
                           decimal price, FuelType fuel, TransmissionType transmission, int extra,
                           string imageKey = null)
    {
        EnsurePlateUnique(plate, null);
        Vehicle v = type switch
        {
            "Sedan" => new Sedan(_nextVehicleId, plate, brand, model, year, price, fuel, transmission, extra),
            "Hatchback" => new Hatchback(_nextVehicleId, plate, brand, model, year, price, fuel, transmission, extra),
            "SUV" => new Suv(_nextVehicleId, plate, brand, model, year, price, fuel, transmission, extra),
            "Ticari" => new CommercialVehicle(_nextVehicleId, plate, brand, model, year, price, fuel, transmission, extra),
            _ => throw new ArgumentException("Geçersiz araç türü.")
        };
        v.ImageKey = imageKey;
        _nextVehicleId++;
        _vehicles.Add(v);
    }

    public void UpdateVehicle(Vehicle v, string plate, string brand, string model, int year,
                              decimal price, FuelType fuel, TransmissionType transmission, int extra,
                              string imageKey = null)
    {
        if (v == null) throw new InvalidOperationException("Güncellenecek araç seçiniz.");
        // Önce hepsini doğrula; hata varsa kayıt yarım güncellenmez.
        Validator.Check(Validator.PlateError(plate));
        Validator.Check(Validator.TextError(brand, "Marka", true));
        Validator.Check(Validator.TextError(model, "Model"));
        Validator.Check(Validator.YearError(year));
        Validator.Check(Validator.PriceError(price));
        Validator.Check(VehicleImages.IsValidKey(imageKey) ? null : "Geçersiz araç fotoğrafı.");
        EnsurePlateUnique(plate, v);
        v.ImageKey = imageKey;
        v.Plate = plate; v.Brand = brand; v.Model = model; v.Year = year; v.DailyPrice = price;
        v.Fuel = fuel; v.Transmission = transmission;
        switch (v)
        {
            case Sedan s: s.DoorCount = extra; break;
            case Hatchback h: h.DoorCount = extra; break;
            case Suv u: u.SeatCount = extra; break;
            case CommercialVehicle c: c.LoadCapacityKg = extra; break;
        }
    }

    public void DeleteVehicle(Vehicle v)
    {
        if (_rentals.Any(r => r.Vehicle == v))
            throw new InvalidOperationException("Kiralama kaydı bulunan araç silinemez.");
        _vehicles.Remove(v);
    }

    private void EnsurePlateUnique(string plate, Vehicle self)
    {
        Validator.Check(Validator.PlateError(plate));
        string p = Validator.NormalizePlate(plate);
        if (_vehicles.Any(x => x != self && x.Plate == p))
            throw new InvalidOperationException("Bu plaka zaten kayıtlı.");
    }

    // ---- Müşteri ----
    public void AddCustomer(string type, string first, string last, string phone, string license, string company)
    {
        Customer c = type switch
        {
            "Bireysel" => new IndividualCustomer(_nextCustomerId, first, last, phone, license),
            "Kurumsal" => new CorporateCustomer(_nextCustomerId, first, last, phone, license, company),
            _ => throw new ArgumentException("Geçersiz müşteri türü.")
        };
        EnsureLicenseUnique(c.LicenseNo, null);
        _nextCustomerId++;
        _customers.Add(c);
    }

    public void UpdateCustomer(Customer c, string first, string last, string phone, string license, string company)
    {
        // Önce hepsini doğrula; hata varsa kayıt yarım güncellenmez.
        Validator.Check(Validator.NameError(first, "Ad"));
        Validator.Check(Validator.NameError(last, "Soyad"));
        Validator.Check(Validator.PhoneError(phone));
        Validator.Check(Validator.LicenseError(license));
        if (c is CorporateCustomer) Validator.Check(Validator.CompanyError(company));
        EnsureLicenseUnique(license, c);

        c.FirstName = first; c.LastName = last; c.Phone = phone; c.LicenseNo = license;
        if (c is CorporateCustomer corp) corp.CompanyName = company;
    }

    public void DeleteCustomer(Customer c)
    {
        if (_rentals.Any(r => r.Customer == c && r.Status == RentalStatus.Aktif))
            throw new InvalidOperationException("Aktif kiralaması bulunan müşteri silinemez.");
        _customers.Remove(c);
    }

    private void EnsureLicenseUnique(string license, Customer self)
    {
        string l = (license ?? "").Trim().ToUpperInvariant();
        if (_customers.Any(x => x != self && x.LicenseNo == l))
            throw new InvalidOperationException("Bu ehliyet numarası başka bir müşteriye ait.");
    }

    // ---- Kiralama / İade ----
    public Rental Rent(Customer customer, Vehicle vehicle, DateTime start, DateTime end,
                       IEnumerable<IExtraService> extras = null, string promoCode = null)
    {
        if (customer == null) throw new InvalidOperationException("Müşteri seçiniz.");
        if (vehicle == null) throw new InvalidOperationException("Müsait bir araç seçiniz.");
        if (!vehicle.IsAvailable) throw new InvalidOperationException("Seçilen araç şu an kirada.");
        if (start.Date < DateTime.Today) throw new InvalidOperationException("Başlangıç tarihi bugünden önce olamaz.");

        PromoCode promo = FindPromo(promoCode);
        var rental = new Rental(_nextRentalId, customer, vehicle, start, end, extras, promo);
        _nextRentalId++;
        vehicle.MarkRented();
        _rentals.Add(rental);
        return rental;
    }

    public void ReturnVehicle(Rental rental, DateTime returnDate)
    {
        if (rental == null) throw new InvalidOperationException("İade için kiralama seçiniz.");
        if (rental.Status != RentalStatus.Aktif) throw new InvalidOperationException("Bu kiralama zaten tamamlanmış.");
        rental.Complete(returnDate); // gecikme ücreti Rental içinde hesaplanır
    }

    /// <summary>Kiralama geçmişi: metin (müşteri/plaka/marka/model) ve duruma göre LINQ ile süzme, yeniden eskiye.</summary>
    public List<Rental> SearchRentals(string text, RentalStatus? status)
    {
        string t = (text ?? "").Trim();
        IEnumerable<Rental> q = _rentals;
        if (t.Length > 0)
            q = q.Where(r => r.Customer.FullName.Contains(t, StringComparison.OrdinalIgnoreCase)
                          || r.Vehicle.Plate.Contains(t, StringComparison.OrdinalIgnoreCase)
                          || r.Vehicle.Brand.Contains(t, StringComparison.OrdinalIgnoreCase)
                          || r.Vehicle.Model.Contains(t, StringComparison.OrdinalIgnoreCase));
        if (status.HasValue) q = q.Where(r => r.Status == status.Value);
        return q.OrderByDescending(r => r.Id).ToList();
    }

    /// <summary>İade sonrası .txt makbuz üretir (System.IO). Dosya yolunu döndürür.</summary>
    public string PrintReceipt(Rental r)
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Receipts");
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, $"Makbuz_{r.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

        var sb = new StringBuilder();
        sb.AppendLine("=========== ALERS ARAÇ KİRALAMA ===========");
        sb.AppendLine($"Makbuz Tarihi : {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Kiralama No   : {r.Id}");
        sb.AppendLine($"Müşteri       : {r.Customer.FullName} ({r.Customer.CustomerType})");
        sb.AppendLine($"Araç          : {r.Vehicle.Plate} - {r.Vehicle.Brand} {r.Vehicle.Model}");
        sb.AppendLine($"Tarih Aralığı : {r.StartDate:dd.MM.yyyy} - {r.EndDate:dd.MM.yyyy}");
        sb.AppendLine($"Toplam Gün    : {r.TotalDays}");
        sb.AppendLine($"Günlük x Gün  : {r.Vehicle.DailyPrice:N2} TL x {r.TotalDays} = {r.DailyTotal:N2} TL");
        sb.AppendLine($"Tür Farkı     : {r.TypeAdjustment:N2} TL ({r.Vehicle.VehicleType})");
        sb.AppendLine($"Müşt. İndirimi: -{r.CustomerDiscount:N2} TL");
        foreach (IExtraService x in r.Extras)
            sb.AppendLine($"Ekstra        : {x.Name} {x.CalculateCost(r.TotalDays):N2} TL");
        if (r.Promo != null)
            sb.AppendLine($"Promosyon     : {r.Promo.Code} -{r.PromoDiscount:N2} TL");
        sb.AppendLine($"Kira Toplamı  : {r.TotalPrice:N2} TL");
        string returned = r.ReturnDate.HasValue ? r.ReturnDate.Value.ToString("dd.MM.yyyy") : "-";
        sb.AppendLine($"İade Tarihi   : {returned}");
        if (r.LateDays > 0)
            sb.AppendLine($"Gecikme       : {r.LateDays} gün, +{r.LateFee:N2} TL");
        sb.AppendLine($"ÖDENEN TUTAR  : {r.GrandTotal:N2} TL");
        sb.AppendLine("===========================================");

        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        return path;
    }

    /// <summary>Uygulama açılışında örnek veriler (fotoğraflı 8 araç, 2 müşteri). Plakalar fotoğraflarla aynıdır.</summary>
    public void SeedData()
    {
        AddVehicle("Sedan", "06 ALR 121", "Fiat", "Egea", 2021, 1400m, FuelType.Dizel, TransmissionType.Manuel, 4, "egea");
        AddVehicle("Ticari", "34 ALR 682", "Fiat", "Doblo", 2020, 1800m, FuelType.Dizel, TransmissionType.Manuel, 750, "doblo");
        AddVehicle("SUV", "35 ALR 638", "Nissan", "Qashqai", 2022, 2200m, FuelType.Dizel, TransmissionType.Otomatik, 5, "qashqai");
        AddVehicle("Sedan", "16 ALR 286", "Renault", "Megane", 2020, 1500m, FuelType.Dizel, TransmissionType.Otomatik, 4, "megane");
        AddVehicle("Hatchback", "07 ALR 182", "Renault", "Clio", 2022, 1300m, FuelType.Benzin, TransmissionType.Manuel, 5, "clio");
        AddVehicle("Sedan", "06 ALR 456", "Toyota", "Corolla", 2019, 1600m, FuelType.Benzin, TransmissionType.Otomatik, 4, "corolla");
        AddVehicle("SUV", "16 ALR 111", "Togg", "T10X", 2023, 2600m, FuelType.Elektrik, TransmissionType.Otomatik, 5, "togg");
        AddVehicle("Sedan", "06 ALR 711", "Volkswagen", "Passat", 2019, 2300m, FuelType.Dizel, TransmissionType.Otomatik, 4, "passat");
        AddCustomer("Bireysel", "Ahmet", "Yılmaz", "05301112233", "A1234567", "");
        AddCustomer("Kurumsal", "Ayşe", "Demir", "05324445566", "B7654321", "Demir Lojistik A.Ş.");
    }
}
