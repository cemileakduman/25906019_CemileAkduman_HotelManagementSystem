using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Data;

/// <summary>
/// Bellek içi koleksiyon deposu. DataChanged kaynağı buradadır; UI IDataChangeNotifier görür.
/// </summary>
public class HotelStore : IDataChangeNotifier
{
    private readonly List<RoomType> _roomTypes = new();
    private readonly List<Room> _rooms = new();
    private readonly List<Customer> _customers = new();
    private readonly List<Reservation> _reservations = new();
    private readonly List<Stay> _stays = new();
    private readonly List<Payment> _payments = new();

    public event EventHandler? DataChanged;

    public IReadOnlyList<RoomType> RoomTypes => _roomTypes;
    public IReadOnlyList<Room> Rooms => _rooms;
    public IReadOnlyList<Customer> Customers => _customers;
    public IReadOnlyList<Reservation> Reservations => _reservations;
    public IReadOnlyList<Stay> Stays => _stays;
    public IReadOnlyList<Payment> Payments => _payments;

    public void NotifyChanged() => DataChanged?.Invoke(this, EventArgs.Empty);

    // --- RoomType ---
    public void AddRoomType(RoomType item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _roomTypes.Add(item);
        NotifyChanged();
    }

    public bool UpdateRoomType(RoomType item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = _roomTypes.FindIndex(x => x.RoomTypeId == item.RoomTypeId);
        if (index < 0) return false;
        _roomTypes[index] = item;
        NotifyChanged();
        return true;
    }

    public bool RemoveRoomType(int roomTypeId)
    {
        var removed = _roomTypes.RemoveAll(x => x.RoomTypeId == roomTypeId) > 0;
        if (removed) NotifyChanged();
        return removed;
    }

    public RoomType? FindRoomType(int roomTypeId) =>
        _roomTypes.Find(x => x.RoomTypeId == roomTypeId);

    // --- Room ---
    public void AddRoom(Room item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _rooms.Add(item);
        NotifyChanged();
    }

    public bool UpdateRoom(Room item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = _rooms.FindIndex(x => x.RoomId == item.RoomId);
        if (index < 0) return false;
        _rooms[index] = item;
        NotifyChanged();
        return true;
    }

    public bool RemoveRoom(int roomId)
    {
        var removed = _rooms.RemoveAll(x => x.RoomId == roomId) > 0;
        if (removed) NotifyChanged();
        return removed;
    }

    public Room? FindRoom(int roomId) =>
        _rooms.Find(x => x.RoomId == roomId);

    // --- Customer ---
    public void AddCustomer(Customer item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _customers.Add(item);
        NotifyChanged();
    }

    public bool UpdateCustomer(Customer item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = _customers.FindIndex(x => x.Id == item.Id);
        if (index < 0) return false;
        _customers[index] = item;
        NotifyChanged();
        return true;
    }

    public bool RemoveCustomer(int customerId)
    {
        var removed = _customers.RemoveAll(x => x.Id == customerId) > 0;
        if (removed) NotifyChanged();
        return removed;
    }

    public Customer? FindCustomer(int customerId) =>
        _customers.Find(x => x.Id == customerId);

    // --- Reservation ---
    public void AddReservation(Reservation item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _reservations.Add(item);
        NotifyChanged();
    }

    public bool UpdateReservation(Reservation item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = _reservations.FindIndex(x => x.ReservationId == item.ReservationId);
        if (index < 0) return false;
        _reservations[index] = item;
        NotifyChanged();
        return true;
    }

    public bool RemoveReservation(int reservationId)
    {
        var removed = _reservations.RemoveAll(x => x.ReservationId == reservationId) > 0;
        if (removed) NotifyChanged();
        return removed;
    }

    public Reservation? FindReservation(int reservationId) =>
        _reservations.Find(x => x.ReservationId == reservationId);

    // --- Stay ---
    public void AddStay(Stay item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _stays.Add(item);
        NotifyChanged();
    }

    public bool UpdateStay(Stay item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = _stays.FindIndex(x => x.StayId == item.StayId);
        if (index < 0) return false;
        _stays[index] = item;
        NotifyChanged();
        return true;
    }

    public bool RemoveStay(int stayId)
    {
        var removed = _stays.RemoveAll(x => x.StayId == stayId) > 0;
        if (removed) NotifyChanged();
        return removed;
    }

    public Stay? FindStay(int stayId) =>
        _stays.Find(x => x.StayId == stayId);

    // --- Payment ---
    public void AddPayment(Payment item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _payments.Add(item);
        NotifyChanged();
    }

    public bool UpdatePayment(Payment item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var index = _payments.FindIndex(x => x.PaymentId == item.PaymentId);
        if (index < 0) return false;
        _payments[index] = item;
        NotifyChanged();
        return true;
    }

    public bool RemovePayment(int paymentId)
    {
        var removed = _payments.RemoveAll(x => x.PaymentId == paymentId) > 0;
        if (removed) NotifyChanged();
        return removed;
    }

    public Payment? FindPayment(int paymentId) =>
        _payments.Find(x => x.PaymentId == paymentId);

    public int NextRoomTypeId() => (_roomTypes.Count == 0 ? 0 : _roomTypes.Max(x => x.RoomTypeId)) + 1;
    public int NextRoomId() => (_rooms.Count == 0 ? 0 : _rooms.Max(x => x.RoomId)) + 1;
    public int NextCustomerId() => (_customers.Count == 0 ? 0 : _customers.Max(x => x.Id)) + 1;
    public int NextReservationId() => (_reservations.Count == 0 ? 0 : _reservations.Max(x => x.ReservationId)) + 1;
    public int NextStayId() => (_stays.Count == 0 ? 0 : _stays.Max(x => x.StayId)) + 1;
    public int NextPaymentId() => (_payments.Count == 0 ? 0 : _payments.Max(x => x.PaymentId)) + 1;
}
