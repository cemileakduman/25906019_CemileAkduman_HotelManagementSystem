namespace HotelManagementSystem.Models;

public class Payment
{
    private int _paymentId;
    private int? _reservationId;
    private int? _stayId;
    private decimal _amount;
    private DateTime _paymentDate;
    private PaymentMethod _method;
    private PaymentStatus _status;

    public Payment(
        int paymentId,
        decimal amount,
        DateTime paymentDate,
        PaymentMethod method,
        PaymentStatus status,
        int? reservationId = null,
        int? stayId = null)
    {
        if (reservationId is null && stayId is null)
            throw new ArgumentException("Payment için ReservationId veya StayId zorunludur.");

        PaymentId = paymentId;
        ReservationId = reservationId;
        StayId = stayId;
        Amount = amount;
        PaymentDate = paymentDate;
        Method = method;
        Status = status;
    }

    public int PaymentId
    {
        get => _paymentId;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(PaymentId), "Ödeme Id negatif olamaz.");
            _paymentId = value;
        }
    }

    public int? ReservationId
    {
        get => _reservationId;
        set
        {
            if (value is < 0)
                throw new ArgumentOutOfRangeException(nameof(ReservationId), "Rezervasyon Id negatif olamaz.");
            _reservationId = value;
        }
    }

    public int? StayId
    {
        get => _stayId;
        set
        {
            if (value is < 0)
                throw new ArgumentOutOfRangeException(nameof(StayId), "Konaklama Id negatif olamaz.");
            _stayId = value;
        }
    }

    public decimal Amount
    {
        get => _amount;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Amount), "Ödeme tutarı negatif olamaz.");
            _amount = value;
        }
    }

    public DateTime PaymentDate
    {
        get => _paymentDate;
        set => _paymentDate = value;
    }

    public PaymentMethod Method
    {
        get => _method;
        set => _method = value;
    }

    public PaymentStatus Status
    {
        get => _status;
        set => _status = value;
    }
}
