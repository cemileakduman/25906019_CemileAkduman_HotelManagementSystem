using HotelManagementSystem.Models;

namespace HotelManagementSystem.Helpers;

/// <summary>
/// Plan "Aktif kayıt tanımı": silme ve iptal engellerinde tek kaynak.
/// </summary>
public static class ActiveRecordRules
{
    public static bool IsActiveReservation(Reservation reservation) =>
        reservation.Status is ReservationStatus.Confirmed or ReservationStatus.CheckedIn;

    public static bool IsActiveStay(Stay stay) => stay.IsActive;
}
