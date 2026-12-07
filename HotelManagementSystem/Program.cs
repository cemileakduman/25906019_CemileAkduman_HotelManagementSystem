using HotelManagementSystem.Forms;

namespace HotelManagementSystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Adım 3'te MainForm gerçek navigasyon ve servislerle doldurulacak.
        Application.Run(new MainForm());
    }
}
