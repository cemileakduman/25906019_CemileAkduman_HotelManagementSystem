using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Pricing;

/// <summary>
/// Temel ücret: gecelik ücret × gece sayısı.
/// </summary>
public class StandardPricingStrategy : IPricingStrategy
{
    public decimal Calculate(Room room, DateTime checkIn, DateTime checkOut)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

        var nights = (checkOut.Date - checkIn.Date).Days;
        return room.NightlyRate * nights;
    }
}
