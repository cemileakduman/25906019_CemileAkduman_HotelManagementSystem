using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

public interface ICustomerService
{
    IReadOnlyList<Customer> GetCustomers();
    Customer? GetCustomer(int customerId);

    Customer AddCustomer(string firstName, string lastName, string phone, string email, string passportOrIdentityNo);
    void UpdateCustomer(Customer customer);
    void DeleteCustomer(int customerId);

    /// <summary>
    /// Müşteriye ait rezervasyon ve konaklama geçmişi.
    /// </summary>
    (IReadOnlyList<Reservation> Reservations, IReadOnlyList<Stay> Stays) GetCustomerHistory(int customerId);
}
