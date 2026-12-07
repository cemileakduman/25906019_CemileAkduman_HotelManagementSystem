using HotelManagementSystem.Data;
using HotelManagementSystem.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Services;

namespace HotelManagementSystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var store = new HotelStore();
        SeedData.Load(store);

        IRoomService roomService = new RoomService(store);
        ICustomerService customerService = new CustomerService(store);

        Application.Run(new MainForm(roomService, customerService));
    }
}
