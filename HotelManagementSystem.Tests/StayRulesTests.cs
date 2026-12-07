using HotelManagementSystem.Models;
using HotelManagementSystem.Tests.TestFixtures;

namespace HotelManagementSystem.Tests;

public class StayRulesTests
{
    [Fact]
    public void TS05_CheckIn_CreatesActiveStay_AndRoomOccupied()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(3);
        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(2),
            1);

        var stay = fx.StayService.CheckIn(reservation.ReservationId);

        Assert.Equal(StayStatus.Active, stay.Status);
        Assert.True(stay.IsActive);
        Assert.Equal(ReservationStatus.CheckedIn, fx.ReservationService.GetReservation(reservation.ReservationId)!.Status);
        Assert.Equal(RoomStatus.Occupied, fx.RoomService.GetRoom(fx.Room.RoomId)!.Status);
    }

    [Fact]
    public void TS05_CheckOut_CompletesStay_RoomAvailableByDefault()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(4);
        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(2),
            1);
        var stay = fx.StayService.CheckIn(reservation.ReservationId);

        fx.StayService.CheckOut(stay.StayId);

        var updatedStay = fx.StayService.GetStay(stay.StayId)!;
        Assert.Equal(StayStatus.Completed, updatedStay.Status);
        Assert.NotNull(updatedStay.ActualCheckOut);
        Assert.Equal(ReservationStatus.CheckedOut, fx.ReservationService.GetReservation(reservation.ReservationId)!.Status);
        Assert.Equal(RoomStatus.Available, fx.RoomService.GetRoom(fx.Room.RoomId)!.Status);
    }

    [Fact]
    public void TS05_CheckOut_CanSetRoomMaintenance()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(6);
        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(1),
            1);
        var stay = fx.StayService.CheckIn(reservation.ReservationId);

        fx.StayService.CheckOut(stay.StayId, RoomStatus.Maintenance);

        Assert.Equal(RoomStatus.Maintenance, fx.RoomService.GetRoom(fx.Room.RoomId)!.Status);
        Assert.Equal(StayStatus.Completed, fx.StayService.GetStay(stay.StayId)!.Status);
    }

    [Fact]
    public void TS05_CheckIn_OnlyConfirmed_RejectedOtherwise()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(8);
        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(1),
            1);
        fx.ReservationService.CancelReservation(reservation.ReservationId);

        var ex = Assert.ThrowsAny<Exception>(() => fx.StayService.CheckIn(reservation.ReservationId));
        Assert.Contains("Confirmed", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}
