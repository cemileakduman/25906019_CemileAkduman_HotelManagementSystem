using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Forms;

public class MainForm : Form
{
    private readonly IRoomService _roomService;
    private readonly ICustomerService _customerService;
    private readonly TabControl _tabs = new();

    public MainForm(IRoomService roomService, ICustomerService customerService)
    {
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));

        Text = "Otel Rezervasyon ve Yönetim Sistemi";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 1100;
        Height = 720;
        MinimumSize = new Size(900, 600);

        BuildUi();
    }

    private void BuildUi()
    {
        _tabs.Dock = DockStyle.Fill;

        _tabs.TabPages.Add(CreateTab("Dashboard", new DashboardPlaceholderControl()));
        _tabs.TabPages.Add(CreateTab("Oda Türleri", new RoomTypeManagementControl(_roomService)));
        _tabs.TabPages.Add(CreateTab("Odalar", new RoomManagementControl(_roomService)));
        _tabs.TabPages.Add(CreateTab("Müşteriler", new CustomerManagementControl(_customerService)));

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
