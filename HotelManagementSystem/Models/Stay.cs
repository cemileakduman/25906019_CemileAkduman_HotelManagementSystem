namespace HotelManagementSystem.Models;

public class Stay
{
    private int _stayId;
    private int _reservationId;
    private DateTime _actualCheckIn;
    private DateTime? _actualCheckOut;
    private StayStatus _status;
    private decimal _extraCharges;

    public Stay(
        int stayId,
        int reservationId,
        DateTime actualCheckIn,
        StayStatus status = StayStatus.Active,
        decimal extraCharges = 0m,
        DateTime? actualCheckOut = null)
    {
        StayId = stayId;
        ReservationId = reservationId;
        ActualCheckIn = actualCheckIn;
        ExtraCharges = extraCharges;
        Status = status;
        ActualCheckOut = actualCheckOut;
    }

    public int StayId
    {
        get => _stayId;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(StayId), "Konaklama Id negatif olamaz.");
            _stayId = value;
        }
    }

    public int ReservationId
    {
        get => _reservationId;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(ReservationId), "Rezervasyon Id negatif olamaz.");
            _reservationId = value;
        }
    }

    public DateTime ActualCheckIn
    {
        get => _actualCheckIn;
        set => _actualCheckIn = value;
    }

    public DateTime? ActualCheckOut
    {
        get => _actualCheckOut;
        set
        {
            if (value.HasValue && value.Value < ActualCheckIn)
                throw new ArgumentException("Gerçek çıkış, gerçek girişten önce olamaz.");
            _actualCheckOut = value;
        }
    }

    public StayStatus Status
    {
        get => _status;
        set => _status = value;
    }

    /// <summary>
    /// Minibar, geç çıkış vb. ek ücretler. 0'dan küçük olamaz.
    /// </summary>
    public decimal ExtraCharges
    {
        get => _extraCharges;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(ExtraCharges), "Ek ücret negatif olamaz.");
            _extraCharges = value;
        }
    }

    public bool IsActive => Status == StayStatus.Active && ActualCheckOut is null;
}
