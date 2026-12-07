using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

public interface IReservationService
{
    IReadOnlyList<Reservation> GetReservations();
    Reservation? GetReservation(int reservationId);

    Reservation CreateReservation(int customerId, int roomId, DateTime checkIn, DateTime checkOut, int guestCount);
    void CancelReservation(int reservationId);
}
