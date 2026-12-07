using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Pricing;

/// <summary>
/// Cuma ve Cumartesi gecelerine %20 zam uygular; diğer geceler standart.
/// </summary>
public class WeekendPricingStrategy : IPricingStrategy
{
    private const decimal WeekendSurcharge = 1.20m;

    public decimal Calculate(Room room, DateTime checkIn, DateTime checkOut)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

        decimal total = 0m;
        for (var night = checkIn.Date; night < checkOut.Date; night = night.AddDays(1))
        {
            var isWeekendNight = night.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday;
            total += isWeekendNight ? room.NightlyRate * WeekendSurcharge : room.NightlyRate;
        }

        return total;
    }
}
