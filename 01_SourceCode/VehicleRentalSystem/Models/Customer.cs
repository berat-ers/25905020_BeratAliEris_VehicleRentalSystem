using VehicleRentalSystem.Helpers;

namespace VehicleRentalSystem.Models;

/// <summary>Soyutlama: Müşteri türleri için ortak taban sınıf. İndirim davranışını alt sınıf belirler.</summary>
public abstract class Customer : IDiscountable
{
    private string _firstName, _lastName, _phone, _licenseNo;

    protected Customer(int id, string firstName, string lastName, string phone, string licenseNo)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        LicenseNo = licenseNo;
    }

    public int Id { get; }

    public string FirstName
    {
        get => _firstName;
        set { Validator.Check(Validator.NameError(value, "Ad")); _firstName = value.Trim(); }
    }

    public string LastName
    {
        get => _lastName;
        set { Validator.Check(Validator.NameError(value, "Soyad")); _lastName = value.Trim(); }
    }

    public string Phone
    {
        get => _phone;
        set { Validator.Check(Validator.PhoneError(value)); _phone = Validator.NormalizePhone(value); }
    }

    public string LicenseNo
    {
        get => _licenseNo;
        set { Validator.Check(Validator.LicenseError(value)); _licenseNo = value.Trim().ToUpperInvariant(); }
    }

    public string FullName => $"{FirstName} {LastName}";

    public abstract string CustomerType { get; }
    public abstract decimal DiscountRate { get; }

    public decimal ApplyDiscount(decimal amount) => amount * (1 - DiscountRate);

    public override string ToString() => $"{FullName} ({CustomerType})";
}
