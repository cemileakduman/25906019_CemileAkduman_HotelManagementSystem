namespace HotelManagementSystem.Models;

public class RoomType
{
    private int _roomTypeId;
    private string _typeName = string.Empty;
    private string _description = string.Empty;
    private decimal _baseRate;

    public RoomType(int roomTypeId, string typeName, string description, decimal baseRate)
    {
        RoomTypeId = roomTypeId;
        TypeName = typeName;
        Description = description;
        BaseRate = baseRate;
    }

    public int RoomTypeId
    {
        get => _roomTypeId;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(RoomTypeId), "Oda türü Id negatif olamaz.");
            _roomTypeId = value;
        }
    }

    public string TypeName
    {
        get => _typeName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Oda türü adı boş olamaz.", nameof(TypeName));
            _typeName = value.Trim();
        }
    }

    public string Description
    {
        get => _description;
        set => _description = value?.Trim() ?? string.Empty;
    }

    public decimal BaseRate
    {
        get => _baseRate;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(BaseRate), "Temel ücret negatif olamaz.");
            _baseRate = value;
        }
    }
}
