using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Forms;

public class MainForm : Form
{
    private readonly TabControl _tabs = new();

    public MainForm(
        IRoomService roomService,
        ICustomerService customerService,
        IReservationService reservationService,
        IStayService stayService,
        IPaymentService paymentService,
        IDashboardService dashboardService,
        IReportService reportService,
        IDataChangeNotifier changeNotifier)
    {
        ArgumentNullException.ThrowIfNull(roomService);
        ArgumentNullException.ThrowIfNull(customerService);
        ArgumentNullException.ThrowIfNull(reservationService);
        ArgumentNullException.ThrowIfNull(stayService);
        ArgumentNullException.ThrowIfNull(paymentService);
        ArgumentNullException.ThrowIfNull(dashboardService);
        ArgumentNullException.ThrowIfNull(reportService);
        ArgumentNullException.ThrowIfNull(changeNotifier);

        Text = "Otel Rezervasyon ve Yönetim Sistemi";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 1280;
        Height = 800;
        MinimumSize = new Size(1100, 700);
        WindowState = FormWindowState.Maximized;

        _tabs.Dock = DockStyle.Fill;
        _tabs.Multiline = true;
        _tabs.SizeMode = TabSizeMode.Normal;
        _tabs.TabPages.Add(CreateTab("Ana Sayfa", new DashboardControl(dashboardService, changeNotifier)));
        _tabs.TabPages.Add(CreateTab("Oda Türleri", new RoomTypeManagementControl(roomService)));
        _tabs.TabPages.Add(CreateTab("Odalar", new RoomManagementControl(roomService)));
        _tabs.TabPages.Add(CreateTab("Müşteriler", new CustomerManagementControl(customerService)));
        _tabs.TabPages.Add(CreateTab(
            "Rezervasyon",
            new ReservationControl(reservationService, customerService, roomService)));
        _tabs.TabPages.Add(CreateTab(
            "Giriş / Çıkış",
            new CheckInOutControl(stayService, reservationService, customerService, roomService, paymentService)));
        _tabs.TabPages.Add(CreateTab(
            "Ödeme",
            new PaymentControl(paymentService, reservationService, stayService, customerService)));
        _tabs.TabPages.Add(CreateTab("Raporlama", new ReportControl(reportService)));

        Controls.Add(_tabs);
    }

    private static TabPage CreateTab(string title, Control content)
    {
        var page = new TabPage(title);
        content.Dock = DockStyle.Fill;
        page.Controls.Add(content);
        return page;
    }
}
