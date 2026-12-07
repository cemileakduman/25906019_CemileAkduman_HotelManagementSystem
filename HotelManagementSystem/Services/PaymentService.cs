using HotelManagementSystem.Data;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

public class PaymentService : IPaymentService
{
    private readonly HotelStore _store;

    public PaymentService(HotelStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public IReadOnlyList<Payment> GetPayments() => _store.Payments;

    public Payment AddPayment(
        decimal amount,
        DateTime paymentDate,
        PaymentMethod method,
        int? reservationId = null,
        int? stayId = null)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Ödeme tutarı negatif olamaz.");

        if (reservationId is null && stayId is null)
            throw new ArgumentException("ReservationId veya StayId zorunludur.");

        if (reservationId.HasValue && _store.FindReservation(reservationId.Value) is null)
            throw new ArgumentException("Rezervasyon bulunamadı.", nameof(reservationId));

        if (stayId.HasValue && _store.FindStay(stayId.Value) is null)
            throw new ArgumentException("Konaklama bulunamadı.", nameof(stayId));

        var totalAmount = ResolveLinkedTotal(reservationId, stayId);
        var paidBefore = GetTotalPaid(reservationId, stayId);
        var paidAfter = paidBefore + amount;
        var status = ResolveStatus(totalAmount, paidAfter);

        var payment = new Payment(
            _store.NextPaymentId(),
            amount,
            paymentDate,
            method,
            status,
            reservationId,
            stayId);

        _store.AddPayment(payment);
        return payment;
    }

    public decimal GetTotalPaid(int? reservationId = null, int? stayId = null) =>
        MatchingPayments(reservationId, stayId).Sum(p => p.Amount);

    public decimal GetRemainingAmount(decimal totalAmount, int? reservationId = null, int? stayId = null)
    {
        if (totalAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(totalAmount), "Toplam tutar negatif olamaz.");

        var remaining = totalAmount - GetTotalPaid(reservationId, stayId);
        return remaining < 0 ? 0 : remaining;
    }

    public PaymentStatus ResolvePaymentStatus(decimal totalAmount, int? reservationId = null, int? stayId = null) =>
        ResolveStatus(totalAmount, GetTotalPaid(reservationId, stayId));

    private IEnumerable<Payment> MatchingPayments(int? reservationId, int? stayId)
    {
        return _store.Payments.Where(p =>
            (reservationId.HasValue && p.ReservationId == reservationId) ||
            (stayId.HasValue && p.StayId == stayId));
    }

    private decimal ResolveLinkedTotal(int? reservationId, int? stayId)
    {
        if (reservationId.HasValue)
        {
            var reservation = _store.FindReservation(reservationId.Value)!;
            var extra = _store.Stays
                .Where(s => s.ReservationId == reservationId.Value)
                .Sum(s => s.ExtraCharges);
            return reservation.TotalAmount + extra;
        }

        var stay = _store.FindStay(stayId!.Value)!;
        var linked = _store.FindReservation(stay.ReservationId);
        return (linked?.TotalAmount ?? 0m) + stay.ExtraCharges;
    }

    private static PaymentStatus ResolveStatus(decimal totalAmount, decimal paidAmount)
    {
        if (paidAmount <= 0) return PaymentStatus.Unpaid;
        if (paidAmount >= totalAmount) return PaymentStatus.Paid;
        return PaymentStatus.Partial;
    }
}
