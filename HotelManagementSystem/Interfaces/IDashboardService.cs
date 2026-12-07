namespace HotelManagementSystem.Interfaces;

public interface IDashboardService
{
    DashboardMetrics GetMetrics();
}

public sealed class DashboardMetrics
{
    public int TotalRooms { get; init; }
    public int AvailableRooms { get; init; }
    public int OccupiedRooms { get; init; }
    public int TotalCustomers { get; init; }
    public int ActiveReservations { get; init; }
    public int TodayCheckIns { get; init; }
    public int TodayCheckOuts { get; init; }
}
