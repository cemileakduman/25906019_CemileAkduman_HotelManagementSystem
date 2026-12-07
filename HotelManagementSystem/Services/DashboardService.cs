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
}
