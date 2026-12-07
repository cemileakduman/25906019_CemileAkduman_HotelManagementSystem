namespace HotelManagementSystem.Models;

/// <summary>
/// Ortak kişi özellikleri. Müşteri/çalışan için temel sınıf (kalıtım + soyutlama).
/// </summary>
public abstract class Person
{
    private int _id;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _phone = string.Empty;
    private string _email = string.Empty;

    protected Person(int id, string firstName, string lastName, string phone, string email)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Email = email;
    }

    public int Id
    {
        get => _id;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Id), "Id negatif olamaz.");
            _id = value;
        }
    }

    public string FirstName
    {
        get => _firstName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ad boş olamaz.", nameof(FirstName));
            _firstName = value.Trim();
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Soyad boş olamaz.", nameof(LastName));
            _lastName = value.Trim();
        }
    }

    public string Phone
    {
        get => _phone;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Telefon boş olamaz.", nameof(Phone));
            _phone = value.Trim();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("E-posta boş olamaz.", nameof(Email));
            _email = value.Trim();
        }
    }

    /// <summary>
    /// Polimorfik görüntü metni (ör. müşteri combo/grid).
    /// </summary>
    public abstract string GetDisplayInfo();
}
