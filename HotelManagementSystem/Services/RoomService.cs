using HotelManagementSystem.Data;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

public class RoomService : IRoomService
{
    private readonly HotelStore _store;

    public RoomService(HotelStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public IReadOnlyList<Room> GetRooms() => _store.Rooms;
    public IReadOnlyList<RoomType> GetRoomTypes() => _store.RoomTypes;
    public Room? GetRoom(int roomId) => _store.FindRoom(roomId);
    public RoomType? GetRoomType(int roomTypeId) => _store.FindRoomType(roomTypeId);

    public RoomType AddRoomType(string typeName, string description, decimal baseRate)
    {
        var roomType = new RoomType(_store.NextRoomTypeId(), typeName, description, baseRate);
        _store.AddRoomType(roomType);
        return roomType;
    }

    public void UpdateRoomType(RoomType roomType)
    {
        ArgumentNullException.ThrowIfNull(roomType);
        if (_store.FindRoomType(roomType.RoomTypeId) is null)
            throw new InvalidOperationException("Güncellenecek oda türü bulunamadı.");
        _store.UpdateRoomType(roomType);
    }

    public void DeleteRoomType(int roomTypeId)
    {
        if (_store.FindRoomType(roomTypeId) is null)
            throw new InvalidOperationException("Silinecek oda türü bulunamadı.");

        if (_store.Rooms.Any(r => r.RoomTypeId == roomTypeId))
            throw new InvalidOperationException("Bu oda türüne bağlı odalar varken silinemez.");

        _store.RemoveRoomType(roomTypeId);
    }

    public Room AddRoom(string roomNumber, int roomTypeId, int capacity, decimal nightlyRate, RoomStatus status = RoomStatus.Available)
    {
        EnsureUniqueRoomNumber(roomNumber);
        if (_store.FindRoomType(roomTypeId) is null)
            throw new ArgumentException("Geçersiz oda türü.", nameof(roomTypeId));

        var room = new Room(_store.NextRoomId(), roomNumber, roomTypeId, capacity, nightlyRate, status);
        _store.AddRoom(room);
        return room;
    }

    public void UpdateRoom(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        var existing = _store.FindRoom(room.RoomId)
            ?? throw new InvalidOperationException("Güncellenecek oda bulunamadı.");

        if (!string.Equals(existing.RoomNumber, room.RoomNumber, StringComparison.OrdinalIgnoreCase))
            EnsureUniqueRoomNumber(room.RoomNumber, room.RoomId);

        if (_store.FindRoomType(room.RoomTypeId) is null)
            throw new ArgumentException("Geçersiz oda türü.", nameof(room));

        _store.UpdateRoom(room);
    }

    public void DeleteRoom(int roomId)
    {
        if (_store.FindRoom(roomId) is null)
            throw new InvalidOperationException("Silinecek oda bulunamadı.");

        var hasActiveReservation = _store.Reservations.Any(r =>
            r.RoomId == roomId && ActiveRecordRules.IsActiveReservation(r));

        var hasActiveStay = _store.Stays.Any(s =>
            ActiveRecordRules.IsActiveStay(s) &&
            _store.FindReservation(s.ReservationId)?.RoomId == roomId);

        if (hasActiveReservation || hasActiveStay)
            throw new InvalidOperationException("Aktif rezervasyonu veya konaklaması olan oda silinemez.");

        _store.RemoveRoom(roomId);
    }

    private void EnsureUniqueRoomNumber(string roomNumber, int? excludeRoomId = null)
    {
        var exists = _store.Rooms.Any(r =>
            string.Equals(r.RoomNumber, roomNumber.Trim(), StringComparison.OrdinalIgnoreCase) &&
            (!excludeRoomId.HasValue || r.RoomId != excludeRoomId.Value));

        if (exists)
            throw new InvalidOperationException($"Oda numarası benzersiz olmalıdır: {roomNumber}");
    }
}
