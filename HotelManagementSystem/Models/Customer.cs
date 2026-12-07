namespace HotelManagementSystem.Models;

public class Customer : Person
{
    private string _passportOrIdentityNo = string.Empty;

    public Customer(
        int id,
        string firstName,
        string lastName,
        string phone,
        string email,
        string passportOrIdentityNo)
        : base(id, firstName, lastName, phone, email)
    {
        PassportOrIdentityNo = passportOrIdentityNo;
    }

    public string PassportOrIdentityNo
    {
        get => _passportOrIdentityNo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kimlik/pasaport numarası boş olamaz.", nameof(PassportOrIdentityNo));
            _passportOrIdentityNo = value.Trim();
        }
    }

    public override string GetDisplayInfo()
    {
        return $"{FirstName} {LastName} ({Phone})";
    }
}
