using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using HotelManagementSystem.Pricing;

namespace HotelManagementSystem.Helpers;

/// <summary>
/// Uygulama açılışında örnek kayıtlar. Kalıcı depolama yoktur.
/// </summary>
public static class SeedData
{
    public static void Load(HotelStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        if (store.Rooms.Count > 0)
            return;

        var standard = new RoomType(1, "Standart", "Tek veya çift kişilik standart oda", 1500m);
        var deluxe = new RoomType(2, "Deluxe", "Geniş deluxe oda, şehir manzarası", 2500m);
        var suite = new RoomType(3, "Suite", "Oturma alanlı suite", 4000m);
        store.AddRoomType(standard);
        store.AddRoomType(deluxe);
        store.AddRoomType(suite);

        store.AddRoom(new Room(1, "101", standard.RoomTypeId, 2, 1500m, RoomStatus.Available));
        store.AddRoom(new Room(2, "102", standard.RoomTypeId, 2, 1500m, RoomStatus.Available));
        store.AddRoom(new Room(3, "201", deluxe.RoomTypeId, 3, 2500m, RoomStatus.Available));
        store.AddRoom(new Room(4, "202", deluxe.RoomTypeId, 3, 2500m, RoomStatus.Available));
        store.AddRoom(new Room(5, "301", suite.RoomTypeId, 4, 4000m, RoomStatus.Available));
        store.AddRoom(new Room(6, "302", suite.RoomTypeId, 4, 4000m, RoomStatus.Maintenance));

        store.AddCustomer(new Customer(1, "Ayşe", "Yılmaz", "05321234567", "ayse.yilmaz@example.com", "11111111111"));
        store.AddCustomer(new Customer(2, "Mehmet", "Demir", "05329876543", "mehmet.demir@example.com", "22222222222"));
        store.AddCustomer(new Customer(3, "Zeynep", "Kara", "05321112233", "zeynep.kara@example.com", "33333333333"));
        store.AddCustomer(new Customer(4, "Ali", "Çelik", "05324445566", "ali.celik@example.com", "44444444444"));

        // İki gelecek Confirmed rezervasyon (CheckedIn değil); ilgili odalar Reserved.
        var pricing = new StandardPricingStrategy();
        var checkIn1 = DateTime.Today.AddDays(7);
        var checkOut1 = checkIn1.AddDays(2);
        var room101 = store.FindRoom(1)!;
        var total1 = pricing.Calculate(room101, checkIn1, checkOut1);
        store.AddReservation(new Reservation(1, 1, 1, checkIn1, checkOut1, 2, total1, ReservationStatus.Confirmed));
        room101.Status = RoomStatus.Reserved;

        var checkIn2 = DateTime.Today.AddDays(10);
        var checkOut2 = checkIn2.AddDays(3);
        var room201 = store.FindRoom(3)!;
        var total2 = pricing.Calculate(room201, checkIn2, checkOut2);
        store.AddReservation(new Reservation(2, 2, 3, checkIn2, checkOut2, 2, total2, ReservationStatus.Confirmed));
        room201.Status = RoomStatus.Reserved;

        store.NotifyChanged();
    }
}
