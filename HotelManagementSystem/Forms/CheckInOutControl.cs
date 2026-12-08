using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms;

public class CheckInOutControl : UserControl
{
    private readonly IStayService _stayService;
    private readonly IReservationService _reservationService;
    private readonly ICustomerService _customerService;
    private readonly IRoomService _roomService;
    private readonly IPaymentService _paymentService;

    private readonly DataGridView _confirmedGrid = new();
    private readonly DataGridView _activeStayGrid = new();
    private readonly NumericUpDown _numExtra = new();
    private readonly ComboBox _cmbRoomAfter = new();
    private readonly Label _lblTotals = new();

    public CheckInOutControl(
        IStayService stayService,
        IReservationService reservationService,
        ICustomerService customerService,
        IRoomService roomService,
        IPaymentService paymentService)
    {
        _stayService = stayService ?? throw new ArgumentNullException(nameof(stayService));
        _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));

        Dock = DockStyle.Fill;
        BuildLayout();
        Reload();
    }

    private void BuildLayout()
    {
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterWidth = 6,
            Panel1MinSize = 140,
            Panel2MinSize = 180
        };

        var topPanel = new Panel { Dock = DockStyle.Fill };
        var topHeader = new Panel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(8) };
        topHeader.Controls.Add(new Label
        {
            Text = "Onaylı rezervasyonlar (giriş için)",
            AutoSize = true,
            Location = new Point(8, 6),
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold)
        });
        var btnCheckIn = new Button { Text = "Giriş Yap", Width = 120, Location = new Point(8, 30) };
        var btnRefresh = new Button { Text = "Yenile", Width = 90, Location = new Point(140, 30) };
        btnCheckIn.Click += (_, _) => DoCheckIn();
        btnRefresh.Click += (_, _) => Reload();
        topHeader.Controls.AddRange([btnCheckIn, btnRefresh]);

        ConfigureGrid(_confirmedGrid);
        topPanel.Controls.Add(_confirmedGrid);
        topPanel.Controls.Add(topHeader);

        var bottomPanel = new Panel { Dock = DockStyle.Fill };
        var midHeader = new Panel { Dock = DockStyle.Top, Height = 28, Padding = new Padding(8, 4, 8, 0) };
        midHeader.Controls.Add(new Label
        {
            Text = "Aktif konaklamalar (çıkış için)",
            AutoSize = true,
            Location = new Point(8, 4),
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold)
        });

        var checkoutPanel = new Panel { Dock = DockStyle.Bottom, Height = 110, Padding = new Padding(8) };
        checkoutPanel.Controls.Add(new Label { Text = "Ek ücret:", Location = new Point(8, 12), AutoSize = true });
        _numExtra.DecimalPlaces = 2;
        _numExtra.Maximum = 1_000_000;
        _numExtra.Minimum = 0;
        _numExtra.SetBounds(80, 8, 100, 23);
        checkoutPanel.Controls.Add(_numExtra);

        var btnAddExtra = new Button { Text = "Ek Ücret Ekle", Width = 110, Location = new Point(200, 6) };
        btnAddExtra.Click += (_, _) => AddExtra();
        checkoutPanel.Controls.Add(btnAddExtra);

        checkoutPanel.Controls.Add(new Label { Text = "Çıkış sonrası oda:", Location = new Point(8, 48), AutoSize = true });
        _cmbRoomAfter.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbRoomAfter.Items.AddRange([
            UiLabels.Room(RoomStatus.Available),
            UiLabels.Room(RoomStatus.Maintenance)
        ]);
        _cmbRoomAfter.SelectedIndex = 0;
        _cmbRoomAfter.SetBounds(160, 44, 140, 23);
        checkoutPanel.Controls.Add(_cmbRoomAfter);

        var btnCheckOut = new Button { Text = "Çıkış Yap", Width = 120, Location = new Point(320, 42) };
        btnCheckOut.Click += (_, _) => DoCheckOut();
        checkoutPanel.Controls.Add(btnCheckOut);

        _lblTotals.AutoSize = true;
        _lblTotals.Location = new Point(8, 80);
        _lblTotals.Text = "Toplam / ek ücret / kalan: -";
        checkoutPanel.Controls.Add(_lblTotals);

        ConfigureGrid(_activeStayGrid);
        _activeStayGrid.SelectionChanged += (_, _) => UpdateTotals();

        bottomPanel.Controls.Add(_activeStayGrid);
        bottomPanel.Controls.Add(checkoutPanel);
        bottomPanel.Controls.Add(midHeader);

        split.Panel1.Controls.Add(topPanel);
        split.Panel2.Controls.Add(bottomPanel);

        Controls.Add(split);
        HandleCreated += (_, _) =>
        {
            if (!split.IsDisposed && split.Height > 200)
                split.SplitterDistance = Math.Max(split.Panel1MinSize, split.Height / 2 - 20);
        };
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToResizeRows = false;
    }

    private void Reload()
    {
        LoadConfirmed();
        LoadActiveStays();
        UpdateTotals();
    }

    private void LoadConfirmed()
    {
        var customers = _customerService.GetCustomers().ToDictionary(c => c.Id, c => c.GetDisplayInfo());
        var rooms = _roomService.GetRooms().ToDictionary(r => r.RoomId, r => r.RoomNumber);

        _confirmedGrid.DataSource = _reservationService.GetReservations()
            .Where(r => r.Status == ReservationStatus.Confirmed)
            .OrderBy(r => r.CheckInDate)
            .Select(r => new
            {
                RezervasyonNo = r.ReservationId,
                Müşteri = customers.GetValueOrDefault(r.CustomerId, "-"),
                Oda = rooms.GetValueOrDefault(r.RoomId, "-"),
                Giriş = r.CheckInDate.ToShortDateString(),
                Çıkış = r.CheckOutDate.ToShortDateString(),
                Tutar = r.TotalAmount
            }).ToList();
    }

    private void LoadActiveStays()
    {
        var customers = _customerService.GetCustomers().ToDictionary(c => c.Id, c => c.GetDisplayInfo());
        var rooms = _roomService.GetRooms().ToDictionary(r => r.RoomId, r => r.RoomNumber);

        _activeStayGrid.DataSource = _stayService.GetActiveStays()
            .Select(s =>
            {
                var reservation = _reservationService.GetReservation(s.ReservationId);
                return new
                {
                    KonaklamaNo = s.StayId,
                    RezervasyonNo = s.ReservationId,
                    Müşteri = reservation is null ? "-" : customers.GetValueOrDefault(reservation.CustomerId, "-"),
                    Oda = reservation is null ? "-" : rooms.GetValueOrDefault(reservation.RoomId, "-"),
                    GirişZamanı = s.ActualCheckIn.ToString("g"),
                    EkÜcret = s.ExtraCharges,
                    RezervasyonTutarı = reservation?.TotalAmount ?? 0m
                };
            }).ToList();
    }

    private void DoCheckIn()
    {
        if (_confirmedGrid.CurrentRow?.DataBoundItem is null)
        {
            MessageBox.Show("Giriş için onaylı bir rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var id = Convert.ToInt32(_confirmedGrid.CurrentRow.Cells["RezervasyonNo"].Value);
            var stay = _stayService.CheckIn(id);
            MessageBox.Show($"Giriş tamamlandı. Konaklama no: {stay.StayId}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddExtra()
    {
        if (!TryGetSelectedStayId(out var stayId))
            return;

        try
        {
            _stayService.AddExtraCharge(stayId, _numExtra.Value);
            MessageBox.Show("Ek ücret eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _numExtra.Value = 0;
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DoCheckOut()
    {
        if (!TryGetSelectedStayId(out var stayId))
            return;

        try
        {
            var roomStatus = UiLabels.ParseRoom(_cmbRoomAfter.SelectedItem!.ToString()!);
            var remaining = _paymentService.GetRemainingAmount(null, stayId);
            if (remaining > 0)
            {
                var confirm = MessageBox.Show(
                    $"Kalan ödeme {remaining:C}. Yine de çıkış yapılsın mı?",
                    "Ödeme uyarısı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes)
                    return;
            }

            _stayService.CheckOut(stayId, roomStatus);
            MessageBox.Show("Çıkış tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateTotals()
    {
        if (!TryGetSelectedStayId(out var stayId, showWarning: false))
        {
            _lblTotals.Text = "Toplam / ek ücret / kalan: -";
            return;
        }

        try
        {
            var stay = _stayService.GetStay(stayId);
            var total = _paymentService.GetBillTotal(null, stayId);
            var remaining = _paymentService.GetRemainingAmount(null, stayId);
            _lblTotals.Text =
                $"Toplam: {total:C} | Ek ücret: {stay?.ExtraCharges ?? 0m:C} | Kalan: {remaining:C}";
        }
        catch
        {
            _lblTotals.Text = "Toplam / ek ücret / kalan: -";
        }
    }

    private bool TryGetSelectedStayId(out int stayId, bool showWarning = true)
    {
        stayId = 0;
        if (_activeStayGrid.CurrentRow?.DataBoundItem is null)
        {
            if (showWarning)
                MessageBox.Show("Aktif konaklama seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        stayId = Convert.ToInt32(_activeStayGrid.CurrentRow.Cells["KonaklamaNo"].Value);
        return true;
    }
}
