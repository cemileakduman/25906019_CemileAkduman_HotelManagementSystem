using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

public interface IReportService
{
    IReadOnlyList<ReservationDateReportRow> GetReservationsByDateRange(DateTime startDate, DateTime endDate);
    IReadOnlyList<OccupancyReportRow> GetOccupancyByStatus();
    IReadOnlyList<RoomTypeRevenueReportRow> GetRevenueByRoomType(DateTime startDate, DateTime endDate);
}

public sealed class ReservationDateReportRow
{
    public int ReservationId { get; init; }
    public int CustomerId { get; init; }
    public int RoomId { get; init; }
    public DateTime CheckInDate { get; init; }
    public DateTime CheckOutDate { get; init; }
    public decimal TotalAmount { get; init; }
    public ReservationStatus Status { get; init; }
}

public sealed class OccupancyReportRow
{
    public RoomStatus Status { get; init; }
    public int RoomCount { get; init; }
    public decimal RatioPercent { get; init; }
}

public sealed class RoomTypeRevenueReportRow
{
    public int RoomTypeId { get; init; }
    public string TypeName { get; init; } = string.Empty;
    public int RoomCount { get; init; }
    public int ReservationCount { get; init; }
    public decimal TotalRevenue { get; init; }
}
