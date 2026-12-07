using HotelManagementSystem.Models;

namespace HotelManagementSystem.Helpers;

public enum ReservationSortOrder
{
    CheckInAscending = 0,
    CheckInDescending = 1,
    AmountAscending = 2,
    AmountDescending = 3
}

/// <summary>
/// Liste filtre/sıralama (LINQ). İş kuralı değil; UI listeleri için tek yol.
/// </summary>
public static class ListQueryHelper
{
    public static IReadOnlyList<Reservation> QueryReservations(
        IEnumerable<Reservation> source,
        string? searchTerm,
        ReservationStatus? statusFilter,
        ReservationSortOrder sortOrder,
        Func<Reservation, string>? searchProjection = null)
    {
        ArgumentNullException.ThrowIfNull(source);

        var query = source.AsEnumerable();

        if (statusFilter.HasValue)
            query = query.Where(r => r.Status == statusFilter.Value);

        var term = searchTerm?.Trim();
        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(r =>
            {
                var projected = searchProjection?.Invoke(r) ?? string.Empty;
                return r.ReservationId.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                       r.Status.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                       projected.Contains(term, StringComparison.OrdinalIgnoreCase);
            });
        }

        query = sortOrder switch
        {
            ReservationSortOrder.CheckInAscending => query.OrderBy(r => r.CheckInDate),
            ReservationSortOrder.AmountAscending => query.OrderBy(r => r.TotalAmount),
            ReservationSortOrder.AmountDescending => query.OrderByDescending(r => r.TotalAmount),
            _ => query.OrderByDescending(r => r.CheckInDate)
        };

        return query.ToList();
    }
}
