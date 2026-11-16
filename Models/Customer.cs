namespace VehicleRentalSystem.Models;

public class Customer
{
    private string _firstName, _lastName, _phone, _licenseNo;

    public Customer(int id, string firstName, string lastName, string phone, string licenseNo)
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
        set { _firstName = Require(value, "Ad"); }
    }

    public string LastName
    {
        get => _lastName;
        set { _lastName = Require(value, "Soyad"); }
    }

    public string Phone
    {
        get => _phone;
        set { _phone = Require(value, "Telefon"); }
    }

    public string LicenseNo
    {
        get => _licenseNo;
        set { _licenseNo = Require(value, "Ehliyet numarası"); }
    }

    public string FullName => $"{FirstName} {LastName}";

    private static string Require(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException($"{field} boş bırakılamaz.");
        return value.Trim();
    }

    public override string ToString() => $"{FullName} ({LicenseNo})";
}
