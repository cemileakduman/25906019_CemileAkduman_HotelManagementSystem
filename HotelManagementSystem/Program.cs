using HotelManagementSystem.Data;
using HotelManagementSystem.Forms;
using HotelManagementSystem.Helpers;

namespace HotelManagementSystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var store = new HotelStore();
        SeedData.Load(store);

        // Adım 3'te MainForm servislerle bağlanacak; store şimdilik seed için hazır.
        Application.Run(new MainForm());
    }
}
