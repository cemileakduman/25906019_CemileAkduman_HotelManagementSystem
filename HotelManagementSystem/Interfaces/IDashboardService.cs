namespace HotelManagementSystem.Interfaces;

public interface IDashboardService
{
    DashboardMetrics GetMetrics();
    IReadOnlyList<DashboardListItem> GetTodayExpectedCheckIns();
    IReadOnlyList<DashboardListItem> GetActiveStays();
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

public sealed class DashboardListItem
{
    public string Müşteri { get; init; } = "";
    public string Oda { get; init; } = "";
    public string Tarih { get; init; } = "";
    public string Durum { get; init; } = "";
}
