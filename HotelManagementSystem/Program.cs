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
    static void Main()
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
