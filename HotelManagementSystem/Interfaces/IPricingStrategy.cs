using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

public interface IPricingStrategy
{
    decimal Calculate(Room room, DateTime checkIn, DateTime checkOut);
}
