using VehicleRentalSystem.Models;

namespace VehicleRentalSystem.Services;

/// <summary>Tüm iş mantığı burada; formlar sadece bu sınıfı çağırır.</summary>
public class RentalService
{
    private readonly List<Vehicle> _vehicles = new();
    private readonly List<Customer> _customers = new();
    private readonly List<Rental> _rentals = new();
    private int _nextVehicleId = 1, _nextCustomerId = 1, _nextRentalId = 1;

    public IReadOnlyList<Vehicle> Vehicles => _vehicles;
    public IReadOnlyList<Customer> Customers => _customers;
    public IReadOnlyList<Rental> Rentals => _rentals;

    // ---- Dashboard (koleksiyonlardan hesaplanır) ----
    public int TotalVehicles => _vehicles.Count;
    public int AvailableVehicles => _vehicles.Count(v => v.IsAvailable);
    public int RentedVehicles => _vehicles.Count(v => !v.IsAvailable);
    public int TotalCustomers => _customers.Count;
    public int ActiveRentals => _rentals.Count(r => r.Status == RentalStatus.Aktif);

    public IEnumerable<Vehicle> GetAvailableVehicles() => _vehicles.Where(v => v.IsAvailable);
    public IEnumerable<Rental> GetActiveRentals() => _rentals.Where(r => r.Status == RentalStatus.Aktif);

    // ---- Araç ----
    public void AddVehicle(string type, string plate, string brand, string model, int year, decimal price, int extra)
    {
        EnsurePlateUnique(plate, null);
        Vehicle v = type switch
        {
            "Otomobil" => new Car(_nextVehicleId, plate, brand, model, year, price, extra),
            "Ticari" => new Van(_nextVehicleId, plate, brand, model, year, price, extra),
            _ => throw new ArgumentException("Geçersiz araç türü.")
        };
        _nextVehicleId++;
        _vehicles.Add(v);
    }

    public void UpdateVehicle(Vehicle v, string plate, string brand, string model, int year, decimal price, int extra)
    {
        EnsurePlateUnique(plate, v);
        v.Plate = plate; v.Brand = brand; v.Model = model; v.Year = year; v.DailyPrice = price;
        if (v is Car c) c.DoorCount = extra;
        else if (v is Van van) van.LoadCapacityKg = extra;
    }

    public void DeleteVehicle(Vehicle v)
    {
        if (_rentals.Any(r => r.Vehicle == v))
            throw new InvalidOperationException("Kiralama kaydı bulunan araç silinemez.");
        _vehicles.Remove(v);
    }

    private void EnsurePlateUnique(string plate, Vehicle self)
    {
        string p = (plate ?? "").Trim().ToUpperInvariant();
        if (_vehicles.Any(x => x != self && x.Plate == p))
            throw new InvalidOperationException("Bu plaka zaten kayıtlı.");
    }

    // ---- Müşteri ----
    public void AddCustomer(string first, string last, string phone, string license)
    {
        _customers.Add(new Customer(_nextCustomerId, first, last, phone, license));
        _nextCustomerId++;
    }

    public void UpdateCustomer(Customer c, string first, string last, string phone, string license)
    {
        c.FirstName = first; c.LastName = last; c.Phone = phone; c.LicenseNo = license;
    }

    public void DeleteCustomer(Customer c)
    {
        if (_rentals.Any(r => r.Customer == c && r.Status == RentalStatus.Aktif))
            throw new InvalidOperationException("Aktif kiralaması bulunan müşteri silinemez.");
        _customers.Remove(c);
    }

    // ---- Kiralama / İade ----
    public Rental Rent(Customer customer, Vehicle vehicle, DateTime start, DateTime end)
    {
        if (customer == null) throw new InvalidOperationException("Müşteri seçiniz.");
        if (vehicle == null) throw new InvalidOperationException("Müsait bir araç seçiniz.");
        if (!vehicle.IsAvailable) throw new InvalidOperationException("Seçilen araç şu an kirada.");

        var rental = new Rental(_nextRentalId, customer, vehicle, start, end);
        _nextRentalId++;
        vehicle.MarkRented();
        _rentals.Add(rental);
        return rental;
    }

    public void ReturnVehicle(Rental rental)
    {
        if (rental == null) throw new InvalidOperationException("İade için kiralama seçiniz.");
        if (rental.Status != RentalStatus.Aktif) throw new InvalidOperationException("Bu kiralama zaten tamamlanmış.");
        rental.Complete();
    }

    /// <summary>Uygulama açılışında örnek veriler.</summary>
    public void SeedData()
    {
        AddVehicle("Otomobil", "34 ALR 001", "Renault", "Clio", 2022, 1200m, 4);
        AddVehicle("Otomobil", "50 ALR 002", "Fiat", "Egea", 2023, 1400m, 4);
        AddVehicle("Otomobil", "38 ALR 003", "Toyota", "Corolla", 2021, 1600m, 4);
        AddVehicle("Ticari", "50 ALR 004", "Ford", "Transit", 2020, 2200m, 1200);
        AddCustomer("Ahmet", "Yılmaz", "05301112233", "A1234567");
        AddCustomer("Ayşe", "Demir", "05324445566", "B7654321");
    }
}
