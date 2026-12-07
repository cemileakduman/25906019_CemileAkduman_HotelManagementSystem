using HotelManagementSystem.Models;
using HotelManagementSystem.Tests.TestFixtures;

namespace HotelManagementSystem.Tests;

public class ReservationRulesTests
{
    [Fact]
    public void TS01_InvalidDates_Equal_ReservationRejected()
    {
        var fx = HotelTestFactory.Create();
        var day = DateTime.Today.AddDays(5);

        var ex = Assert.ThrowsAny<Exception>(() =>
            fx.ReservationService.CreateReservation(fx.Customer.Id, fx.Room.RoomId, day, day, 1));

        Assert.Contains("çıkış", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(fx.ReservationService.GetReservations());
        Assert.Equal(RoomStatus.Available, fx.RoomService.GetRoom(fx.Room.RoomId)!.Status);
    }

    [Fact]
    public void TS01_InvalidDates_before_ReservationRejected()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(5);
        var checkOut = checkIn.AddDays(-1);

        Assert.ThrowsAny<Exception>(() =>
            fx.ReservationService.CreateReservation(fx.Customer.Id, fx.Room.RoomId, checkIn, checkOut, 1));

        Assert.Empty(fx.ReservationService.GetReservations());
    }

    [Fact]
    public void TS02_OverlappingReservation_Rejected()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(10);
        var checkOut = checkIn.AddDays(3);

        fx.ReservationService.CreateReservation(fx.Customer.Id, fx.Room.RoomId, checkIn, checkOut, 1);

        var otherCustomer = fx.CustomerService.AddCustomer(
            "Ikinci", "Musteri", "05321111111", "ikinci@example.com", "88888888888");

        var ex = Assert.ThrowsAny<Exception>(() =>
            fx.ReservationService.CreateReservation(
                otherCustomer.Id,
                fx.Room.RoomId,
                checkIn.AddDays(1),
                checkOut.AddDays(1),
                1));

        Assert.Contains("çakış", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Single(fx.ReservationService.GetReservations());
    }

    [Fact]
    public void TS02_CancelledReservation_DoesNotBlockOverlap()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(20);
        var checkOut = checkIn.AddDays(2);

        var first = fx.ReservationService.CreateReservation(fx.Customer.Id, fx.Room.RoomId, checkIn, checkOut, 1);
        fx.ReservationService.CancelReservation(first.ReservationId);

        var second = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkOut,
            1);

        Assert.Equal(ReservationStatus.Confirmed, second.Status);
        Assert.Equal(RoomStatus.Reserved, fx.RoomService.GetRoom(fx.Room.RoomId)!.Status);
        Assert.Equal(2, fx.ReservationService.GetReservations().Count);
    }

    [Fact]
    public void TS03_CapacityExceeded_ReservationRejected()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(7);
        var checkOut = checkIn.AddDays(2);

        var ex = Assert.ThrowsAny<Exception>(() =>
            fx.ReservationService.CreateReservation(
                fx.Customer.Id,
                fx.Room.RoomId,
                checkIn,
                checkOut,
                guestCount: 3));

        Assert.Contains("kapasite", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(fx.ReservationService.GetReservations());
    }

    [Fact]
    public void TS04_ValidReservation_StandardPricing_ConfirmedAndReserved()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(15);
        var checkOut = checkIn.AddDays(2); // 2 gece
        var expected = 1000m * 2;

        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkOut,
            2);

        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
        Assert.Equal(RoomStatus.Reserved, fx.RoomService.GetRoom(fx.Room.RoomId)!.Status);
        Assert.Equal(expected, reservation.TotalAmount);
    }

    [Fact]
    public void TS04_ValidReservation_WeekendPricing_AppliesSurcharge()
    {
        var fx = HotelTestFactory.CreateWithWeekendPricing();

        // Bir sonraki Cuma gecesini bul (Cuma→Cumartesi = 1 hafta sonu gecesi).
        var friday = DateTime.Today.AddDays(1);
        while (friday.DayOfWeek != DayOfWeek.Friday)
            friday = friday.AddDays(1);

        var checkOut = friday.AddDays(1); // 1 gece: Cuma → %20 zam
        var expected = 1000m * 1.20m;

        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            friday,
            checkOut,
            1);

        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
        Assert.Equal(expected, reservation.TotalAmount);
    }
}
