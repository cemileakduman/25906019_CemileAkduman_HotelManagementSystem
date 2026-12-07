namespace HotelManagementSystem.Models;

public class Reservation
{
    private int _reservationId;
    private int _customerId;
    private int _roomId;
    private DateTime _checkInDate;
    private DateTime _checkOutDate;
    private int _guestCount;
    private decimal _totalAmount;
    private ReservationStatus _status;

    public Reservation(
        int reservationId,
        int customerId,
        int roomId,
        DateTime checkInDate,
        DateTime checkOutDate,
        int guestCount,
        decimal totalAmount,
        ReservationStatus status = ReservationStatus.Confirmed)
    {
        ReservationId = reservationId;
        CustomerId = customerId;
        RoomId = roomId;
        SetDates(checkInDate, checkOutDate);
        GuestCount = guestCount;
        TotalAmount = totalAmount;
        Status = status;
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

    public int CustomerId
    {
        get => _customerId;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(CustomerId), "Müşteri Id negatif olamaz.");
            _customerId = value;
        }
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

    public DateTime CheckInDate
    {
        get => _checkInDate;
        set => SetDates(value, _checkOutDate == default ? value.AddDays(1) : _checkOutDate);
    }

    public DateTime CheckOutDate
    {
        get => _checkOutDate;
        set => SetDates(_checkInDate == default ? value.AddDays(-1) : _checkInDate, value);
    }

    public int GuestCount
    {
        get => _guestCount;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(GuestCount), "Konuk sayısı 0'dan büyük olmalıdır.");
            _guestCount = value;
        }
    }

    public decimal TotalAmount
    {
        get => _totalAmount;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(TotalAmount), "Toplam tutar negatif olamaz.");
            _totalAmount = value;
        }
    }

    public ReservationStatus Status
    {
        get => _status;
        set => _status = value;
    }

    public int NightCount => Math.Max(0, (CheckOutDate.Date - CheckInDate.Date).Days);

    private void SetDates(DateTime checkIn, DateTime checkOut)
    {
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

        _checkInDate = checkIn.Date;
        _checkOutDate = checkOut.Date;
    }
}
