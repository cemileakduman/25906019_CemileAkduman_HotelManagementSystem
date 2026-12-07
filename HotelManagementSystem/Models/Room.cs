namespace HotelManagementSystem.Models;

public class Room
{
    private int _roomId;
    private string _roomNumber = string.Empty;
    private int _roomTypeId;
    private int _capacity;
    private decimal _nightlyRate;
    private RoomStatus _status;

    public Room(
        int roomId,
        string roomNumber,
        int roomTypeId,
        int capacity,
        decimal nightlyRate,
        RoomStatus status = RoomStatus.Available)
    {
        RoomId = roomId;
        RoomNumber = roomNumber;
        RoomTypeId = roomTypeId;
        Capacity = capacity;
        NightlyRate = nightlyRate;
        Status = status;
    }

    public int RoomId
    {
        get => _roomId;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(RoomId), "Oda Id negatif olamaz.");
            _roomId = value;
        }
    }

    public string RoomNumber
    {
        get => _roomNumber;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Oda numarası boş olamaz.", nameof(RoomNumber));
            _roomNumber = value.Trim();
        }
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

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Capacity), "Kapasite 0'dan büyük olmalıdır.");
            _capacity = value;
        }
    }

    public decimal NightlyRate
    {
        get => _nightlyRate;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(NightlyRate), "Gecelik ücret negatif olamaz.");
            _nightlyRate = value;
        }
    }

    public RoomStatus Status
    {
        get => _status;
        set => _status = value;
    }
}
