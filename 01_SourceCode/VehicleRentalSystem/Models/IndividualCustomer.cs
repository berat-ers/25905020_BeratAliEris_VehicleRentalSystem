namespace VehicleRentalSystem.Models;

/// <summary>Bireysel müşteri: indirim yok.</summary>
public class IndividualCustomer : Customer
{
    public IndividualCustomer(int id, string firstName, string lastName, string phone, string licenseNo)
        : base(id, firstName, lastName, phone, licenseNo) { }

    public override string CustomerType => "Bireysel";
    public override decimal DiscountRate => 0m;
}
