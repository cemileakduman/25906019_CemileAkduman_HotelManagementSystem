using HotelManagementSystem.Models;
using HotelManagementSystem.Tests.TestFixtures;

namespace HotelManagementSystem.Tests;

public class PaymentRulesTests
{
    [Fact]
    public void TS06_PartialPayment_StatusPartial_RemainingCorrect()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(12);
        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(2),
            1); // toplam 2000

        var payment = fx.PaymentService.AddPayment(
            800m,
            DateTime.Today,
            PaymentMethod.Cash,
            reservationId: reservation.ReservationId);

        Assert.Equal(PaymentStatus.Partial, payment.Status);
        Assert.Equal(2000m, fx.PaymentService.GetBillTotal(reservation.ReservationId));
        Assert.Equal(800m, fx.PaymentService.GetTotalPaid(reservation.ReservationId));
        Assert.Equal(1200m, fx.PaymentService.GetRemainingAmount(reservation.ReservationId));
        Assert.Equal(PaymentStatus.Partial, fx.PaymentService.ResolvePaymentStatus(reservation.ReservationId));
    }

    [Fact]
    public void TS06_FullPayment_StatusPaid_RemainingZero()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(14);
        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(2),
            1); // toplam 2000

        var payment = fx.PaymentService.AddPayment(
            2000m,
            DateTime.Today,
            PaymentMethod.CreditCard,
            reservationId: reservation.ReservationId);

        Assert.Equal(PaymentStatus.Paid, payment.Status);
        Assert.Equal(0m, fx.PaymentService.GetRemainingAmount(reservation.ReservationId));
        Assert.Equal(PaymentStatus.Paid, fx.PaymentService.ResolvePaymentStatus(reservation.ReservationId));
    }

    [Fact]
    public void TS06_NegativeAmount_Rejected()
    {
        var fx = HotelTestFactory.Create();
        var checkIn = DateTime.Today.AddDays(16);
        var reservation = fx.ReservationService.CreateReservation(
            fx.Customer.Id,
            fx.Room.RoomId,
            checkIn,
            checkIn.AddDays(1),
            1);

        Assert.ThrowsAny<Exception>(() =>
            fx.PaymentService.AddPayment(
                -10m,
                DateTime.Today,
                PaymentMethod.Cash,
                reservationId: reservation.ReservationId));

        Assert.Empty(fx.PaymentService.GetPayments());
    }
}
