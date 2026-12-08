using HotelManagementSystem.Models;

namespace HotelManagementSystem.Helpers;

/// <summary>
/// Kullanıcıya gösterilen durum/yöntem etiketleri (Türkçe).
/// </summary>
public static class UiLabels
{
    public static string Room(RoomStatus status) => status switch
    {
        RoomStatus.Available => "Müsait",
        RoomStatus.Reserved => "Rezerve",
        RoomStatus.Occupied => "Dolu",
        RoomStatus.Maintenance => "Bakımda",
        _ => status.ToString()
    };

    public static string Reservation(ReservationStatus status) => status switch
    {
        ReservationStatus.Confirmed => "Onaylı",
        ReservationStatus.CheckedIn => "Giriş yapıldı",
        ReservationStatus.CheckedOut => "Çıkış yapıldı",
        ReservationStatus.Cancelled => "İptal",
        _ => status.ToString()
    };

    public static string Stay(StayStatus status) => status switch
    {
        StayStatus.Active => "Aktif",
        StayStatus.Completed => "Tamamlandı",
        _ => status.ToString()
    };

    public static string Payment(PaymentStatus status) => status switch
    {
        PaymentStatus.Unpaid => "Ödenmedi",
        PaymentStatus.Partial => "Kısmi",
        PaymentStatus.Paid => "Ödendi",
        _ => status.ToString()
    };

    public static string Method(PaymentMethod method) => method switch
    {
        PaymentMethod.Cash => "Nakit",
        PaymentMethod.CreditCard => "Kredi kartı",
        PaymentMethod.DebitCard => "Banka kartı",
        PaymentMethod.BankTransfer => "Havale/EFT",
        _ => method.ToString()
    };

    public static RoomStatus ParseRoom(string text) => text.Trim() switch
    {
        "Müsait" => RoomStatus.Available,
        "Rezerve" => RoomStatus.Reserved,
        "Dolu" => RoomStatus.Occupied,
        "Bakımda" => RoomStatus.Maintenance,
        _ => Enum.Parse<RoomStatus>(text)
    };

    public static ReservationStatus ParseReservation(string text) => text.Trim() switch
    {
        "Onaylı" => ReservationStatus.Confirmed,
        "Giriş yapıldı" => ReservationStatus.CheckedIn,
        "Çıkış yapıldı" => ReservationStatus.CheckedOut,
        "İptal" => ReservationStatus.Cancelled,
        _ => Enum.Parse<ReservationStatus>(text)
    };

    public static PaymentMethod ParseMethod(string text) => text.Trim() switch
    {
        "Nakit" => PaymentMethod.Cash,
        "Kredi kartı" => PaymentMethod.CreditCard,
        "Banka kartı" => PaymentMethod.DebitCard,
        "Havale/EFT" => PaymentMethod.BankTransfer,
        _ => Enum.Parse<PaymentMethod>(text)
    };
}
