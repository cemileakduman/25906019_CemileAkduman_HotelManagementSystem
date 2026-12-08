using HotelManagementSystem.Data;
using HotelManagementSystem.Forms;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Pricing;
using HotelManagementSystem.Services;

namespace HotelManagementSystem;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        var store = new HotelStore();
        SeedData.Load(store);

        IDataChangeNotifier changeNotifier = store;
        IPricingStrategy pricingStrategy = new StandardPricingStrategy();
        IRoomService roomService = new RoomService(store);
        ICustomerService customerService = new CustomerService(store);
        IReservationService reservationService = new ReservationService(store, pricingStrategy);
        IStayService stayService = new StayService(store);
        IPaymentService paymentService = new PaymentService(store);
        IDashboardService dashboardService = new DashboardService(store);
        IReportService reportService = new ReportService(store);

        if (args.Any(a => string.Equals(a, "--capture-screenshots", StringComparison.OrdinalIgnoreCase)))
        {
            var outDir = args.SkipWhile(a => !string.Equals(a, "--capture-screenshots", StringComparison.OrdinalIgnoreCase))
                .Skip(1)
                .FirstOrDefault(a => !a.StartsWith('-'))
                ?? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "docs", "screenshots"));

            ScreenshotRunner.Run(
                outDir,
                roomService,
                customerService,
                reservationService,
                stayService,
                paymentService,
                dashboardService,
                reportService,
                changeNotifier);
            return;
        }

        Application.Run(new MainForm(
            roomService,
            customerService,
            reservationService,
            stayService,
            paymentService,
            dashboardService,
            reportService,
            changeNotifier));
    }
}
