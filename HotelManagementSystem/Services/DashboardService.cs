using HotelManagementSystem.Data;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

public class DashboardService : IDashboardService
{
    private readonly HotelStore _store;

    public DashboardService(HotelStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public DashboardMetrics GetMetrics()
    {
        var today = DateTime.Today;

        return new DashboardMetrics
        {
            TotalRooms = _store.Rooms.Count,
            AvailableRooms = _store.Rooms.Count(r => r.Status == RoomStatus.Available),
            OccupiedRooms = _store.Rooms.Count(r => r.Status == RoomStatus.Occupied),
            TotalCustomers = _store.Customers.Count,
            ActiveReservations = _store.Reservations.Count(ActiveRecordRules.IsActiveReservation),
            TodayCheckIns = _store.Stays.Count(s => s.ActualCheckIn.Date == today),
            TodayCheckOuts = _store.Stays.Count(s => s.ActualCheckOut.HasValue && s.ActualCheckOut.Value.Date == today)
        };
    }

    public IReadOnlyList<DashboardListItem> GetTodayExpectedCheckIns()
    {
        var today = DateTime.Today;
        var customers = _store.Customers.ToDictionary(c => c.Id, c => c.GetDisplayInfo());
        var rooms = _store.Rooms.ToDictionary(r => r.RoomId, r => r.RoomNumber);

        return _store.Reservations
            .Where(r => r.Status == ReservationStatus.Confirmed && r.CheckInDate.Date == today)
            .OrderBy(r => r.CheckInDate)
            .Select(r => new DashboardListItem
            {
                Müşteri = customers.GetValueOrDefault(r.CustomerId, "-"),
                Oda = rooms.GetValueOrDefault(r.RoomId, "-"),
                Tarih = r.CheckInDate.ToShortDateString(),
                Durum = UiLabels.Reservation(r.Status)
            })
            .ToList();
    }

    public IReadOnlyList<DashboardListItem> GetActiveStays()
    {
        var customers = _store.Customers.ToDictionary(c => c.Id, c => c.GetDisplayInfo());
        var rooms = _store.Rooms.ToDictionary(r => r.RoomId, r => r.RoomNumber);
        var reservations = _store.Reservations.ToDictionary(r => r.ReservationId);

        return _store.Stays
            .Where(s => s.Status == StayStatus.Active)
            .OrderByDescending(s => s.ActualCheckIn)
            .Select(s =>
            {
                reservations.TryGetValue(s.ReservationId, out var reservation);
                return new DashboardListItem
                {
                    Müşteri = reservation is null
                        ? "-"
                        : customers.GetValueOrDefault(reservation.CustomerId, "-"),
                    Oda = reservation is null
                        ? "-"
                        : rooms.GetValueOrDefault(reservation.RoomId, "-"),
                    Tarih = s.ActualCheckIn.ToString("g"),
                    Durum = UiLabels.Stay(s.Status)
                };
            })
            .ToList();
    }
}
