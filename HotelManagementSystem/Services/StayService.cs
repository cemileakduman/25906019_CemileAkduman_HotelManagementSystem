using HotelManagementSystem.Data;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

public class StayService : IStayService
{
    private readonly HotelStore _store;

    public StayService(HotelStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public IReadOnlyList<Stay> GetStays() => _store.Stays;

    public IReadOnlyList<Stay> GetActiveStays() =>
        _store.Stays.Where(ActiveRecordRules.IsActiveStay).ToList();

    public Stay? GetStay(int stayId) => _store.FindStay(stayId);

    public Stay CheckIn(int reservationId)
    {
        var reservation = _store.FindReservation(reservationId)
            ?? throw new InvalidOperationException("Rezervasyon bulunamadı.");

        if (reservation.Status != ReservationStatus.Confirmed)
            throw new InvalidOperationException("Check-in yalnızca Confirmed rezervasyon için yapılabilir.");

        if (_store.Stays.Any(s => s.ReservationId == reservationId && ActiveRecordRules.IsActiveStay(s)))
            throw new InvalidOperationException("Bu rezervasyon için zaten aktif konaklama var.");

        var room = _store.FindRoom(reservation.RoomId)
            ?? throw new InvalidOperationException("Rezervasyona bağlı oda bulunamadı.");

        var stay = new Stay(
            _store.NextStayId(),
            reservationId,
            DateTime.Now,
            StayStatus.Active);

        reservation.Status = ReservationStatus.CheckedIn;
        room.Status = RoomStatus.Occupied;
        _store.AddStay(stay);
        return stay;
    }

    public Stay CheckOut(int stayId, RoomStatus roomStatusAfterCheckout = RoomStatus.Available)
    {
        if (roomStatusAfterCheckout is not (RoomStatus.Available or RoomStatus.Maintenance))
            throw new ArgumentException("Check-out sonrası oda yalnızca Available veya Maintenance olabilir.");

        var stay = _store.FindStay(stayId)
            ?? throw new InvalidOperationException("Konaklama bulunamadı.");

        if (!ActiveRecordRules.IsActiveStay(stay))
            throw new InvalidOperationException("Konaklama zaten kapatılmış.");

        var reservation = _store.FindReservation(stay.ReservationId)
            ?? throw new InvalidOperationException("Bağlı rezervasyon bulunamadı.");

        var room = _store.FindRoom(reservation.RoomId)
            ?? throw new InvalidOperationException("Bağlı oda bulunamadı.");

        stay.ActualCheckOut = DateTime.Now;
        stay.Status = StayStatus.Completed;
        reservation.Status = ReservationStatus.CheckedOut;
        room.Status = roomStatusAfterCheckout;
        _store.NotifyChanged();
        return stay;
    }

    public void AddExtraCharge(int stayId, decimal amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Ek ücret negatif olamaz.");

        var stay = _store.FindStay(stayId)
            ?? throw new InvalidOperationException("Konaklama bulunamadı.");

        if (!ActiveRecordRules.IsActiveStay(stay))
            throw new InvalidOperationException("Kapalı konaklamaya ek ücret eklenemez.");

        stay.ExtraCharges += amount;
        _store.NotifyChanged();
    }
}
