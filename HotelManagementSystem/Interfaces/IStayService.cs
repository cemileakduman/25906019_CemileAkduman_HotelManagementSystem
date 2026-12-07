using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

public interface IStayService
{
    IReadOnlyList<Stay> GetStays();
    IReadOnlyList<Stay> GetActiveStays();
    Stay? GetStay(int stayId);

    Stay CheckIn(int reservationId);
    Stay CheckOut(int stayId, RoomStatus roomStatusAfterCheckout = RoomStatus.Available);
    void AddExtraCharge(int stayId, decimal amount);
}
