using HotelManagementSystem.Data;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;
using HotelManagementSystem.Pricing;
using HotelManagementSystem.Services;

namespace HotelManagementSystem.Tests.TestFixtures;

/// <summary>
/// Her test için taze store + servisler. SeedData kullanılmaz.
/// </summary>
internal sealed class HotelTestFactory
{
    public HotelStore Store { get; }
    public IRoomService RoomService { get; }
    public ICustomerService CustomerService { get; }
    public IReservationService ReservationService { get; }
    public IStayService StayService { get; }
    public IPaymentService PaymentService { get; }
    public IPricingStrategy PricingStrategy { get; }

    public RoomType RoomType { get; }
    public Room Room { get; }
    public Customer Customer { get; }

    private HotelTestFactory(IPricingStrategy pricingStrategy)
    {
        Store = new HotelStore();
        PricingStrategy = pricingStrategy;
        RoomService = new RoomService(Store);
        CustomerService = new CustomerService(Store);
        ReservationService = new ReservationService(Store, pricingStrategy);
        StayService = new StayService(Store);
        PaymentService = new PaymentService(Store);

        RoomType = RoomService.AddRoomType("TestStandart", "Test oda türü", 1000m);
        Room = RoomService.AddRoom("T101", RoomType.RoomTypeId, capacity: 2, nightlyRate: 1000m);
        Customer = CustomerService.AddCustomer(
            "Test",
            "Musteri",
            "05320000000",
            "test@example.com",
            "99999999999");
    }

    public static HotelTestFactory Create(IPricingStrategy? pricingStrategy = null) =>
        new(pricingStrategy ?? new StandardPricingStrategy());

    public static HotelTestFactory CreateWithWeekendPricing() =>
        new(new WeekendPricingStrategy());
}
