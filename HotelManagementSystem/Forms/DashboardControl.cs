using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Forms;

public class DashboardControl : UserControl
{
    private readonly IDashboardService _dashboardService;
    private readonly IDataChangeNotifier _changeNotifier;
    private readonly Label _lblTotalRooms = CreateValueLabel();
    private readonly Label _lblAvailable = CreateValueLabel();
    private readonly Label _lblOccupied = CreateValueLabel();
    private readonly Label _lblCustomers = CreateValueLabel();
    private readonly Label _lblActiveReservations = CreateValueLabel();
    private readonly Label _lblTodayInOut = CreateValueLabel();
    private bool _subscribed;

    public DashboardControl(IDashboardService dashboardService, IDataChangeNotifier changeNotifier)
    {
        _dashboardService = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
        _changeNotifier = changeNotifier ?? throw new ArgumentNullException(nameof(changeNotifier));

        Dock = DockStyle.Fill;
        Padding = new Padding(24);
        BuildLayout();

        HandleCreated += (_, _) => Subscribe();
        Disposed += (_, _) => Unsubscribe();
        RefreshMetrics();
    }

    private void BuildLayout()
    {
        var title = new Label
        {
            Text = "Dashboard",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 16)
        };

        var hint = new Label
        {
            Text = "Metrikler HotelStore koleksiyonlarından hesaplanır; DataChanged ile yenilenir.",
            AutoSize = true,
            Location = new Point(24, 52)
        };

        var panel = new TableLayoutPanel
        {
            Location = new Point(24, 90),
            ColumnCount = 2,
            RowCount = 6,
            AutoSize = true
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));

        AddMetricRow(panel, 0, "Toplam oda", _lblTotalRooms);
        AddMetricRow(panel, 1, "Müsait oda", _lblAvailable);
        AddMetricRow(panel, 2, "Dolu oda", _lblOccupied);
        AddMetricRow(panel, 3, "Toplam müşteri", _lblCustomers);
        AddMetricRow(panel, 4, "Aktif rezervasyon", _lblActiveReservations);
        AddMetricRow(panel, 5, "Bugünkü giriş / çıkış", _lblTodayInOut);

        var btnRefresh = new Button
        {
            Text = "Yenile",
            Width = 100,
            Location = new Point(24, 320)
        };
        btnRefresh.Click += (_, _) => RefreshMetrics();

        Controls.Add(title);
        Controls.Add(hint);
        Controls.Add(panel);
        Controls.Add(btnRefresh);
    }

    private static void AddMetricRow(TableLayoutPanel panel, int row, string title, Label valueLabel)
    {
        panel.Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = new Font("Segoe UI", 10f)
        }, 0, row);
        panel.Controls.Add(valueLabel, 1, row);
    }

    private static Label CreateValueLabel() => new()
    {
        Text = "-",
        AutoSize = true,
        Font = new Font("Segoe UI", 11f, FontStyle.Bold)
    };

    private void Subscribe()
    {
        if (_subscribed) return;
        _changeNotifier.DataChanged += OnDataChanged;
        _subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!_subscribed) return;
        _changeNotifier.DataChanged -= OnDataChanged;
        _subscribed = false;
    }

    private void OnDataChanged(object? sender, EventArgs e)
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(RefreshMetrics);
            return;
        }

        RefreshMetrics();
    }

    private void RefreshMetrics()
    {
        try
        {
            var metrics = _dashboardService.GetMetrics();
            _lblTotalRooms.Text = metrics.TotalRooms.ToString();
            _lblAvailable.Text = metrics.AvailableRooms.ToString();
            _lblOccupied.Text = metrics.OccupiedRooms.ToString();
            _lblCustomers.Text = metrics.TotalCustomers.ToString();
            _lblActiveReservations.Text = metrics.ActiveReservations.ToString();
            _lblTodayInOut.Text = $"{metrics.TodayCheckIns} / {metrics.TodayCheckOuts}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dashboard metrikleri alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
