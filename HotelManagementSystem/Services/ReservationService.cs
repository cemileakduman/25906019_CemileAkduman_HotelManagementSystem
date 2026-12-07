using HotelManagementSystem.Data;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

public class ReservationService : IReservationService
{
    private readonly HotelStore _store;
    private readonly IPricingStrategy _pricingStrategy;

    public ReservationService(HotelStore store, IPricingStrategy pricingStrategy)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _pricingStrategy = pricingStrategy ?? throw new ArgumentNullException(nameof(pricingStrategy));
    }

    public IReadOnlyList<Reservation> GetReservations() => _store.Reservations;
    public Reservation? GetReservation(int reservationId) => _store.FindReservation(reservationId);

    public IReadOnlyList<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int guestCount)
    {
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
        if (guestCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(guestCount), "Konuk sayısı 0'dan büyük olmalıdır.");

        return _store.Rooms
            .Where(r => r.Status != RoomStatus.Maintenance)
            .Where(r => r.Capacity >= guestCount)
            .Where(r => !HasOverlap(r.RoomId, checkIn, checkOut, excludeReservationId: null))
            .OrderBy(r => r.RoomNumber)
            .ToList();
    }

    public decimal CalculatePreview(int roomId, DateTime checkIn, DateTime checkOut)
    {
        var room = _store.FindRoom(roomId)
            ?? throw new ArgumentException("Oda bulunamadı.", nameof(roomId));
        return _pricingStrategy.Calculate(room, checkIn, checkOut);
    }

    public Reservation CreateReservation(int customerId, int roomId, DateTime checkIn, DateTime checkOut, int guestCount)
    {
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

        if (_store.FindCustomer(customerId) is null)
            throw new ArgumentException("Müşteri bulunamadı.", nameof(customerId));

        var room = _store.FindRoom(roomId)
            ?? throw new ArgumentException("Oda bulunamadı.", nameof(roomId));

        if (room.Status == RoomStatus.Maintenance)
            throw new InvalidOperationException("Bakımdaki oda rezervasyona açılamaz.");

        if (guestCount > room.Capacity)
            throw new InvalidOperationException($"Konuk sayısı oda kapasitesini aşamaz (kapasite: {room.Capacity}).");

        if (HasOverlap(roomId, checkIn, checkOut, excludeReservationId: null))
            throw new InvalidOperationException("Seçilen tarihlerde oda için çakışan aktif rezervasyon var.");

        var total = _pricingStrategy.Calculate(room, checkIn, checkOut);
        var reservation = new Reservation(
            _store.NextReservationId(),
            customerId,
            roomId,
            checkIn,
            checkOut,
            guestCount,
            total,
            ReservationStatus.Confirmed);

        room.Status = RoomStatus.Reserved;
        _store.AddReservation(reservation);
        return reservation;
    }

    public void CancelReservation(int reservationId)
    {
        var reservation = _store.FindReservation(reservationId)
            ?? throw new InvalidOperationException("Rezervasyon bulunamadı.");

        if (reservation.Status == ReservationStatus.Cancelled)
            throw new InvalidOperationException("Rezervasyon zaten iptal edilmiş.");

        if (reservation.Status == ReservationStatus.CheckedIn)
            throw new InvalidOperationException("Check-in yapılmış rezervasyon iptal edilemez.");

        var hasActiveStay = _store.Stays.Any(s =>
            s.ReservationId == reservationId && ActiveRecordRules.IsActiveStay(s));
        if (hasActiveStay)
            throw new InvalidOperationException("Aktif konaklaması olan rezervasyon iptal edilemez.");

        if (reservation.Status != ReservationStatus.Confirmed)
            throw new InvalidOperationException("Yalnızca onaylı (Confirmed) rezervasyonlar iptal edilebilir.");

        reservation.Status = ReservationStatus.Cancelled;

        var room = _store.FindRoom(reservation.RoomId);
        if (room is not null && room.Status == RoomStatus.Reserved)
        {
            var stillReserved = _store.Reservations.Any(r =>
                r.ReservationId != reservationId &&
                r.RoomId == room.RoomId &&
                r.Status == ReservationStatus.Confirmed);

            if (!stillReserved)
                room.Status = RoomStatus.Available;
        }

        _store.NotifyChanged();
    }

    // Cancelled kayıtlar çakışma hesabına dahil edilmez.
    private bool HasOverlap(int roomId, DateTime checkIn, DateTime checkOut, int? excludeReservationId)
    {
        return _store.Reservations.Any(r =>
            r.RoomId == roomId &&
            r.Status != ReservationStatus.Cancelled &&
            (!excludeReservationId.HasValue || r.ReservationId != excludeReservationId.Value) &&
            checkIn.Date < r.CheckOutDate.Date &&
            checkOut.Date > r.CheckInDate.Date);
    }
}
