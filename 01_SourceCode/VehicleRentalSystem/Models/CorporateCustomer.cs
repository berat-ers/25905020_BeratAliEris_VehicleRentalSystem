using VehicleRentalSystem.Helpers;

namespace VehicleRentalSystem.Models;

/// <summary>Kurumsal müşteri: kiralama ücretinde %10 indirim.</summary>
public class CorporateCustomer : Customer
{
    private string _companyName;

    public CorporateCustomer(int id, string firstName, string lastName, string phone, string licenseNo, string companyName)
        : base(id, firstName, lastName, phone, licenseNo)
    {
        CompanyName = companyName;
    }

    public string CompanyName
    {
        get => _companyName;
        set { Validator.Check(Validator.CompanyError(value)); _companyName = value.Trim(); }
    }

    public override string CustomerType => "Kurumsal";
    public override decimal DiscountRate => 0.10m;

    public override string ToString() => $"{FullName} - {CompanyName} (Kurumsal)";
}
