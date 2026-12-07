using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

public interface IRoomService
{
    IReadOnlyList<Room> GetRooms();
    IReadOnlyList<RoomType> GetRoomTypes();
    Room? GetRoom(int roomId);
    RoomType? GetRoomType(int roomTypeId);

    RoomType AddRoomType(string typeName, string description, decimal baseRate);
    void UpdateRoomType(RoomType roomType);
    void DeleteRoomType(int roomTypeId);

    Room AddRoom(string roomNumber, int roomTypeId, int capacity, decimal nightlyRate, RoomStatus status = RoomStatus.Available);
    void UpdateRoom(Room room);
    void DeleteRoom(int roomId);
}
