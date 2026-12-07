using HotelManagementSystem.Models;
using HotelManagementSystem.Tests.TestFixtures;

namespace HotelManagementSystem.Tests;

public class ActiveRecordDeleteTests
{
    [Fact]
    public void ActiveReservation_RoomCannotBeDeleted()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(9);
        fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(2),
            1);

        var ex = Assert.ThrowsAny<Exception>(() => fx.RoomService.DeleteRoom(fx.Room.RoomId));
        Assert.Contains("silinemez", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.NotNull(fx.RoomService.GetRoom(fx.Room.RoomId));
    }

    [Fact]
    public void ActiveReservation_CustomerCannotBeDeleted()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(11);
        fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(2),
            1);

        var ex = Assert.ThrowsAny<Exception>(() => fx.CustomerService.DeleteCustomer(fx.Customer.Id));
        Assert.Contains("silinemez", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.NotNull(fx.CustomerService.GetCustomer(fx.Customer.Id));
    }

    [Fact]
    public void CancelledReservation_AllowsCustomerDelete()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(13);
        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(1),
            1);
        fx.ReservationService.CancelReservation(reservation.ReservationId);

        fx.CustomerService.DeleteCustomer(fx.Customer.Id);
        Assert.Null(fx.CustomerService.GetCustomer(fx.Customer.Id));
    }
}
