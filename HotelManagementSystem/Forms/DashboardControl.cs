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
    private readonly Label _lblTodayCheckIn = CreateValueLabel();
    private readonly Label _lblTodayCheckOut = CreateValueLabel();
    private readonly Label _lblOccupancy = CreateValueLabel();
    private readonly Label _lblDate = new();
    private readonly DataGridView _gridCheckIns = CreateGrid();
    private readonly DataGridView _gridStays = CreateGrid();
    private readonly Label _lblCheckInEmpty = CreateEmptyHint();
    private readonly Label _lblStayEmpty = CreateEmptyHint();
    private bool _subscribed;

    private static readonly Color AccentTeal = Color.FromArgb(15, 118, 110);
    private static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);
    private static readonly Color AccentAmber = Color.FromArgb(180, 83, 9);
    private static readonly Color AccentRose = Color.FromArgb(190, 18, 60);
    private static readonly Color AccentSlate = Color.FromArgb(51, 65, 85);
    private static readonly Color PageBg = Color.FromArgb(241, 245, 249);

    public DashboardControl(IDashboardService dashboardService, IDataChangeNotifier changeNotifier)
    {
        _dashboardService = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
        _changeNotifier = changeNotifier ?? throw new ArgumentNullException(nameof(changeNotifier));

        Dock = DockStyle.Fill;
        BackColor = PageBg;
        BuildLayout();

        HandleCreated += (_, _) => Subscribe();
        Disposed += (_, _) => Unsubscribe();
        RefreshAll();
    }

    private void BuildLayout()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 78,
            Padding = new Padding(24, 14, 24, 8),
            BackColor = PageBg
        };

        var title = new Label
        {
            Text = "Ana sayfa",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 18f, FontStyle.Bold),
            ForeColor = AccentSlate,
            Location = new Point(24, 12)
        };

        _lblDate.AutoSize = true;
        _lblDate.Font = new Font("Segoe UI", 10f);
        _lblDate.ForeColor = Color.FromArgb(100, 116, 139);
        _lblDate.Location = new Point(24, 46);
        _lblDate.Text = DateTime.Today.ToString("dddd, d MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"));

        var btnRefresh = new Button
        {
            Text = "Yenile",
            Width = 100,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = AccentTeal,
            ForeColor = Color.White,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Cursor = Cursors.Hand
        };
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Click += (_, _) => RefreshAll();
        header.Resize += (_, _) => btnRefresh.Location = new Point(header.Width - 124, 22);
        btnRefresh.Location = new Point(header.Width - 124, 22);

        header.Controls.Add(title);
        header.Controls.Add(_lblDate);
        header.Controls.Add(btnRefresh);

        var cardsHost = new Panel
        {
            Dock = DockStyle.Top,
            Height = 280,
            Padding = new Padding(16, 4, 16, 8),
            BackColor = PageBg
        };

        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 2,
            BackColor = PageBg
        };
        for (var i = 0; i < 4; i++)
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        cards.Controls.Add(CreateMetricCard("Toplam oda", _lblTotalRooms, AccentSlate), 0, 0);
        cards.Controls.Add(CreateMetricCard("Müsait oda", _lblAvailable, AccentTeal), 1, 0);
        cards.Controls.Add(CreateMetricCard("Dolu oda", _lblOccupied, AccentRose), 2, 0);
        cards.Controls.Add(CreateMetricCard("Doluluk oranı", _lblOccupancy, AccentBlue), 3, 0);
        cards.Controls.Add(CreateMetricCard("Toplam müşteri", _lblCustomers, AccentBlue), 0, 1);
        cards.Controls.Add(CreateMetricCard("Aktif rezervasyon", _lblActiveReservations, AccentAmber), 1, 1);
        cards.Controls.Add(CreateMetricCard("Bugünkü giriş", _lblTodayCheckIn, AccentTeal), 2, 1);
        cards.Controls.Add(CreateMetricCard("Bugünkü çıkış", _lblTodayCheckOut, AccentSlate), 3, 1);
        cardsHost.Controls.Add(cards);

        var lists = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(16, 0, 16, 16),
            BackColor = PageBg
        };
        lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        lists.Controls.Add(CreateListPanel("Bugün beklenen girişler", _gridCheckIns, _lblCheckInEmpty), 0, 0);
        lists.Controls.Add(CreateListPanel("Aktif konaklamalar", _gridStays, _lblStayEmpty), 1, 0);

        Controls.Add(lists);
        Controls.Add(cardsHost);
        Controls.Add(header);
    }

    private static Panel CreateListPanel(string title, DataGridView grid, Label emptyHint)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            BackColor = Color.White,
            Padding = new Padding(0)
        };

        var accent = new Panel
        {
            Dock = DockStyle.Top,
            Height = 4,
            BackColor = AccentTeal
        };

        var titleLabel = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 36,
            Padding = new Padding(14, 10, 14, 0),
            Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold),
            ForeColor = AccentSlate
        };

        emptyHint.Dock = DockStyle.Fill;
        emptyHint.Visible = false;
        grid.Dock = DockStyle.Fill;

        panel.Controls.Add(grid);
        panel.Controls.Add(emptyHint);
        panel.Controls.Add(titleLabel);
        panel.Controls.Add(accent);
        return panel;
    }

    private static Panel CreateMetricCard(string title, Label valueLabel, Color accent)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            BackColor = Color.White
        };

        var accentBar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accent
        };

        var titleLabel = new Label
        {
            Text = title,
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 32,
            Padding = new Padding(14, 14, 14, 0),
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(100, 116, 139)
        };

        valueLabel.Dock = DockStyle.Fill;
        valueLabel.Padding = new Padding(14, 0, 14, 12);
        valueLabel.TextAlign = ContentAlignment.MiddleLeft;
        valueLabel.ForeColor = accent;

        card.Controls.Add(valueLabel);
        card.Controls.Add(titleLabel);
        card.Controls.Add(accentBar);
        return card;
    }

    private static Label CreateValueLabel() => new()
    {
        Text = "-",
        Font = new Font("Segoe UI Semibold", 24f, FontStyle.Bold),
        AutoSize = false
    };

    private static Label CreateEmptyHint() => new()
    {
        Text = "Kayıt yok",
        TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font("Segoe UI", 10f),
        ForeColor = Color.FromArgb(148, 163, 184),
        BackColor = Color.White
    };

    private static DataGridView CreateGrid() => new()
    {
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
        GridColor = Color.FromArgb(226, 232, 240),
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
        EnableHeadersVisualStyles = false,
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = AccentSlate,
            Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
            SelectionBackColor = Color.FromArgb(248, 250, 252),
            SelectionForeColor = AccentSlate,
            Padding = new Padding(6, 4, 6, 4)
        },
        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = AccentSlate,
            SelectionBackColor = Color.FromArgb(204, 251, 241),
            SelectionForeColor = AccentSlate,
            Font = new Font("Segoe UI", 9f),
            Padding = new Padding(6, 2, 6, 2)
        },
        ColumnHeadersHeight = 34,
        RowTemplate = { Height = 30 }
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
            BeginInvoke(RefreshAll);
            return;
        }

        RefreshAll();
    }

    private void RefreshAll()
    {
        try
        {
            _lblDate.Text = DateTime.Today.ToString("dddd, d MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"));

            var metrics = _dashboardService.GetMetrics();
            _lblTotalRooms.Text = metrics.TotalRooms.ToString();
            _lblAvailable.Text = metrics.AvailableRooms.ToString();
            _lblOccupied.Text = metrics.OccupiedRooms.ToString();
            _lblCustomers.Text = metrics.TotalCustomers.ToString();
            _lblActiveReservations.Text = metrics.ActiveReservations.ToString();
            _lblTodayCheckIn.Text = metrics.TodayCheckIns.ToString();
            _lblTodayCheckOut.Text = metrics.TodayCheckOuts.ToString();

            var occupancy = metrics.TotalRooms == 0
                ? 0
                : Math.Round(metrics.OccupiedRooms * 100m / metrics.TotalRooms, 0);
            _lblOccupancy.Text = $"%{occupancy}";

            BindList(_gridCheckIns, _lblCheckInEmpty, _dashboardService.GetTodayExpectedCheckIns());
            BindList(_gridStays, _lblStayEmpty, _dashboardService.GetActiveStays());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Özet bilgiler alınamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void BindList(DataGridView grid, Label emptyHint, IReadOnlyList<DashboardListItem> items)
    {
        grid.DataSource = items.ToList();
        var hasRows = items.Count > 0;
        grid.Visible = hasRows;
        emptyHint.Visible = !hasRows;
    }
}
