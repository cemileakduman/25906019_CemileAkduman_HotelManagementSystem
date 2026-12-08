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
            throw new ArgumentException("Rezervasyon veya konaklama seçimi zorunludur.");

        if (reservationId.HasValue && _store.FindReservation(reservationId.Value) is null)
            throw new ArgumentException("Rezervasyon bulunamadı.", nameof(reservationId));

        if (stayId.HasValue && _store.FindStay(stayId.Value) is null)
            throw new ArgumentException("Konaklama bulunamadı.", nameof(stayId));

        var totalAmount = GetBillTotal(reservationId, stayId);
        var paidAfter = GetTotalPaid(reservationId, stayId) + amount;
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

    public decimal GetBillTotal(int? reservationId = null, int? stayId = null)
    {
        if (reservationId is null && stayId is null)
            throw new ArgumentException("Rezervasyon veya konaklama seçimi zorunludur.");

        if (reservationId.HasValue)
        {
            var reservation = _store.FindReservation(reservationId.Value)
                ?? throw new InvalidOperationException("Rezervasyon bulunamadı.");
            var extra = _store.Stays
                .Where(s => s.ReservationId == reservationId.Value)
                .Sum(s => s.ExtraCharges);
            return reservation.TotalAmount + extra;
        }

        var stay = _store.FindStay(stayId!.Value)
            ?? throw new InvalidOperationException("Konaklama bulunamadı.");
        var linked = _store.FindReservation(stay.ReservationId);
        return (linked?.TotalAmount ?? 0m) + stay.ExtraCharges;
    }

    public decimal GetTotalPaid(int? reservationId = null, int? stayId = null) =>
        MatchingPayments(reservationId, stayId).Sum(p => p.Amount);

    public decimal GetRemainingAmount(int? reservationId = null, int? stayId = null)
    {
        var remaining = GetBillTotal(reservationId, stayId) - GetTotalPaid(reservationId, stayId);
        return remaining < 0 ? 0 : remaining;
    }

    public PaymentStatus ResolvePaymentStatus(int? reservationId = null, int? stayId = null) =>
        ResolveStatus(GetBillTotal(reservationId, stayId), GetTotalPaid(reservationId, stayId));

    private IEnumerable<Payment> MatchingPayments(int? reservationId, int? stayId)
    {
        if (reservationId.HasValue && stayId.HasValue)
        {
            return _store.Payments.Where(p =>
                p.ReservationId == reservationId || p.StayId == stayId);
        }

        if (reservationId.HasValue)
        {
            var stayIds = _store.Stays
                .Where(s => s.ReservationId == reservationId.Value)
                .Select(s => s.StayId)
                .ToHashSet();

            return _store.Payments.Where(p =>
                p.ReservationId == reservationId ||
                (p.StayId.HasValue && stayIds.Contains(p.StayId.Value)));
        }

        var stay = _store.FindStay(stayId!.Value);
        return _store.Payments.Where(p =>
            p.StayId == stayId ||
            (stay is not null && p.ReservationId == stay.ReservationId));
    }

    private static PaymentStatus ResolveStatus(decimal totalAmount, decimal paidAmount)
    {
        if (paidAmount <= 0) return PaymentStatus.Unpaid;
        if (paidAmount >= totalAmount) return PaymentStatus.Paid;
        return PaymentStatus.Partial;
    }
}
