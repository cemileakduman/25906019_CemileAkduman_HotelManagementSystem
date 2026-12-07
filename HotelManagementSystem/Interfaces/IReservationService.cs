using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

public interface IReservationService
{
    IReadOnlyList<Reservation> GetReservations();
    Reservation? GetReservation(int reservationId);

    IReadOnlyList<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int guestCount);
    decimal CalculatePreview(int roomId, DateTime checkIn, DateTime checkOut);

    Reservation CreateReservation(int customerId, int roomId, DateTime checkIn, DateTime checkOut, int guestCount);
    void CancelReservation(int reservationId);
}
