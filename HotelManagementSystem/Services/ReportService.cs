using HotelManagementSystem.Data;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

public class ReportService : IReportService
{
    private readonly HotelStore _store;

    public ReportService(HotelStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public IReadOnlyList<ReservationDateReportRow> GetReservationsByDateRange(DateTime startDate, DateTime endDate)
    {
        EnsureValidRange(startDate, endDate);

        return _store.Reservations
            .Where(r => r.CheckInDate.Date >= startDate.Date && r.CheckInDate.Date <= endDate.Date)
            .OrderBy(r => r.CheckInDate)
            .Select(r => new ReservationDateReportRow
            {
                ReservationId = r.ReservationId,
                CustomerId = r.CustomerId,
                RoomId = r.RoomId,
                CheckInDate = r.CheckInDate,
                CheckOutDate = r.CheckOutDate,
                TotalAmount = r.TotalAmount,
                Status = r.Status
            })
            .ToList();
    }

    public IReadOnlyList<OccupancyReportRow> GetOccupancyByStatus()
    {
        var total = _store.Rooms.Count;
        // Oda durumuna göre gruplama (GroupBy).
        return _store.Rooms
            .GroupBy(r => r.Status)
            .OrderBy(g => g.Key)
            .Select(g => new OccupancyReportRow
            {
                Status = g.Key,
                RoomCount = g.Count(),
                RatioPercent = total == 0 ? 0 : Math.Round(g.Count() * 100m / total, 2)
            })
            .ToList();
    }

    public IReadOnlyList<RoomTypeRevenueReportRow> GetRevenueByRoomType(DateTime startDate, DateTime endDate)
    {
        EnsureValidRange(startDate, endDate);

        var reservationsInRange = _store.Reservations
            .Where(r => r.Status != ReservationStatus.Cancelled)
            .Where(r => r.CheckInDate.Date >= startDate.Date && r.CheckInDate.Date <= endDate.Date)
            .ToList();

        // Oda türüne göre dağılım ve gelir (GroupBy).
        return _store.RoomTypes
            .OrderBy(t => t.TypeName)
            .Select(type =>
            {
                var roomIds = _store.Rooms
                    .Where(r => r.RoomTypeId == type.RoomTypeId)
                    .Select(r => r.RoomId)
                    .ToHashSet();

                var typeReservations = reservationsInRange
                    .Where(r => roomIds.Contains(r.RoomId))
                    .ToList();

                return new RoomTypeRevenueReportRow
                {
                    RoomTypeId = type.RoomTypeId,
                    TypeName = type.TypeName,
                    RoomCount = roomIds.Count,
                    ReservationCount = typeReservations.Count,
                    TotalRevenue = typeReservations.Sum(r => r.TotalAmount)
                };
            })
            .ToList();
    }

    private static void EnsureValidRange(DateTime startDate, DateTime endDate)
    {
        if (endDate.Date < startDate.Date)
            throw new ArgumentException("Rapor bitiş tarihi başlangıç tarihinden önce olamaz.");
    }
}
