using System.Text.RegularExpressions;
using HotelManagementSystem.Data;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

public class CustomerService : ICustomerService
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly HotelStore _store;

    public CustomerService(HotelStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public IReadOnlyList<Customer> GetCustomers() => _store.Customers;
    public Customer? GetCustomer(int customerId) => _store.FindCustomer(customerId);

    public Customer AddCustomer(string firstName, string lastName, string phone, string email, string passportOrIdentityNo)
    {
        ValidateContact(phone, email);
        var customer = new Customer(_store.NextCustomerId(), firstName, lastName, phone, email, passportOrIdentityNo);
        _store.AddCustomer(customer);
        return customer;
    }

    public void UpdateCustomer(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        if (_store.FindCustomer(customer.Id) is null)
            throw new InvalidOperationException("Güncellenecek müşteri bulunamadı.");

        ValidateContact(customer.Phone, customer.Email);
        _store.UpdateCustomer(customer);
    }

    public void DeleteCustomer(int customerId)
    {
        if (_store.FindCustomer(customerId) is null)
            throw new InvalidOperationException("Silinecek müşteri bulunamadı.");

        var hasActiveReservation = _store.Reservations.Any(r =>
            r.CustomerId == customerId && ActiveRecordRules.IsActiveReservation(r));

        var hasActiveStay = _store.Stays.Any(s =>
            ActiveRecordRules.IsActiveStay(s) &&
            _store.FindReservation(s.ReservationId)?.CustomerId == customerId);

        if (hasActiveReservation || hasActiveStay)
            throw new InvalidOperationException("Aktif rezervasyonu veya konaklaması olan müşteri silinemez.");

        _store.RemoveCustomer(customerId);
    }

    public (IReadOnlyList<Reservation> Reservations, IReadOnlyList<Stay> Stays) GetCustomerHistory(int customerId)
    {
        if (_store.FindCustomer(customerId) is null)
            throw new InvalidOperationException("Müşteri bulunamadı.");

        var reservations = _store.Reservations.Where(r => r.CustomerId == customerId).ToList();
        var reservationIds = reservations.Select(r => r.ReservationId).ToHashSet();
        var stays = _store.Stays.Where(s => reservationIds.Contains(s.ReservationId)).ToList();
        return (reservations, stays);
    }

    private static void ValidateContact(string phone, string email)
    {
        if (string.IsNullOrWhiteSpace(phone) || phone.Trim().Length < 7)
            throw new ArgumentException("Telefon numarası geçersiz.", nameof(phone));

        if (string.IsNullOrWhiteSpace(email) || !EmailRegex.IsMatch(email.Trim()))
            throw new ArgumentException("E-posta adresi geçersiz.", nameof(email));
    }
}
