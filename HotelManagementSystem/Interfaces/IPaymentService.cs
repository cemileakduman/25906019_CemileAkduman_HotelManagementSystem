using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

public interface IPaymentService
{
    IReadOnlyList<Payment> GetPayments();
    Payment AddPayment(decimal amount, DateTime paymentDate, PaymentMethod method, int? reservationId = null, int? stayId = null);
    decimal GetBillTotal(int? reservationId = null, int? stayId = null);
    decimal GetTotalPaid(int? reservationId = null, int? stayId = null);
    decimal GetRemainingAmount(int? reservationId = null, int? stayId = null);
    PaymentStatus ResolvePaymentStatus(int? reservationId = null, int? stayId = null);
}
