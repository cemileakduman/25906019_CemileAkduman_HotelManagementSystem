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
        var topLabel = new Label
        {
            Text = "Confirmed rezervasyonlar (Check-in)",
            Dock = DockStyle.Top,
            Height = 24,
            Padding = new Padding(8, 4, 8, 0)
        };

        var topButtons = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(8) };
        var btnCheckIn = new Button { Text = "Check-in Yap", Width = 120, Location = new Point(8, 6) };
        var btnRefresh = new Button { Text = "Yenile", Width = 90, Location = new Point(140, 6) };
        btnCheckIn.Click += (_, _) => DoCheckIn();
        btnRefresh.Click += (_, _) => Reload();
        topButtons.Controls.AddRange([btnCheckIn, btnRefresh]);

        _confirmedGrid.Dock = DockStyle.Top;
        _confirmedGrid.Height = 180;
        _confirmedGrid.ReadOnly = true;
        _confirmedGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _confirmedGrid.MultiSelect = false;
        _confirmedGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        var midLabel = new Label
        {
            Text = "Aktif konaklamalar (Check-out)",
            Dock = DockStyle.Top,
            Height = 24,
            Padding = new Padding(8, 4, 8, 0)
        };

        var checkoutPanel = new Panel { Dock = DockStyle.Bottom, Height = 120, Padding = new Padding(8) };
        checkoutPanel.Controls.Add(new Label { Text = "Ek ücret:", Location = new Point(8, 12), AutoSize = true });
        _numExtra.DecimalPlaces = 2;
        _numExtra.Maximum = 1_000_000;
        _numExtra.Minimum = 0;
        _numExtra.SetBounds(80, 8, 100, 23);
        checkoutPanel.Controls.Add(_numExtra);

        var btnAddExtra = new Button { Text = "Ek Ücret Ekle", Width = 110, Location = new Point(200, 6) };
        btnAddExtra.Click += (_, _) => AddExtra();
        checkoutPanel.Controls.Add(btnAddExtra);

        checkoutPanel.Controls.Add(new Label { Text = "Check-out sonrası oda:", Location = new Point(8, 48), AutoSize = true });
        _cmbRoomAfter.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbRoomAfter.Items.AddRange([RoomStatus.Available.ToString(), RoomStatus.Maintenance.ToString()]);
        _cmbRoomAfter.SelectedIndex = 0;
        _cmbRoomAfter.SetBounds(160, 44, 140, 23);
        checkoutPanel.Controls.Add(_cmbRoomAfter);

        var btnCheckOut = new Button { Text = "Check-out Yap", Width = 120, Location = new Point(320, 42) };
        btnCheckOut.Click += (_, _) => DoCheckOut();
        checkoutPanel.Controls.Add(btnCheckOut);

        _lblTotals.AutoSize = true;
        _lblTotals.Location = new Point(8, 84);
        _lblTotals.Text = "Toplam / ek ücret / kalan: -";
        checkoutPanel.Controls.Add(_lblTotals);

        _activeStayGrid.Dock = DockStyle.Fill;
        _activeStayGrid.ReadOnly = true;
        _activeStayGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _activeStayGrid.MultiSelect = false;
        _activeStayGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _activeStayGrid.SelectionChanged += (_, _) => UpdateTotals();

        Controls.Add(_activeStayGrid);
        Controls.Add(checkoutPanel);
        Controls.Add(midLabel);
        Controls.Add(_confirmedGrid);
        Controls.Add(topButtons);
        Controls.Add(topLabel);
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
                r.ReservationId,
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
                    s.StayId,
                    s.ReservationId,
                    Müşteri = reservation is null ? "-" : customers.GetValueOrDefault(reservation.CustomerId, "-"),
                    Oda = reservation is null ? "-" : rooms.GetValueOrDefault(reservation.RoomId, "-"),
                    CheckIn = s.ActualCheckIn.ToString("g"),
                    EkÜcret = s.ExtraCharges,
                    RezervasyonTutarı = reservation?.TotalAmount ?? 0m
                };
            }).ToList();
    }

    private void DoCheckIn()
    {
        if (_confirmedGrid.CurrentRow?.DataBoundItem is null)
        {
            MessageBox.Show("Check-in için Confirmed rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var id = Convert.ToInt32(_confirmedGrid.CurrentRow.Cells["ReservationId"].Value);
        try
        {
            var stay = _stayService.CheckIn(id);
            MessageBox.Show($"Check-in tamamlandı. Stay No: {stay.StayId}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        var roomStatus = Enum.Parse<RoomStatus>(_cmbRoomAfter.SelectedItem!.ToString()!);
        try
        {
            var stay = _stayService.GetStay(stayId)!;
            var bill = _paymentService.GetBillTotal(reservationId: stay.ReservationId, stayId: stayId);
            var remaining = _paymentService.GetRemainingAmount(reservationId: stay.ReservationId, stayId: stayId);

            var confirm = MessageBox.Show(
                $"Toplam: {bill:C}\nEk ücretler: {stay.ExtraCharges:C}\nKalan: {remaining:C}\n\nCheck-out yapılsın mı?",
                "Check-out özeti",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            _stayService.CheckOut(stayId, roomStatus);
            MessageBox.Show("Check-out tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            var stay = _stayService.GetStay(stayId)!;
            var bill = _paymentService.GetBillTotal(reservationId: stay.ReservationId, stayId: stayId);
            var remaining = _paymentService.GetRemainingAmount(reservationId: stay.ReservationId, stayId: stayId);
            _lblTotals.Text = $"Toplam: {bill:C} | Ek ücret: {stay.ExtraCharges:C} | Kalan: {remaining:C}";
        }
        catch (Exception ex)
        {
            _lblTotals.Text = ex.Message;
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

        stayId = Convert.ToInt32(_activeStayGrid.CurrentRow.Cells["StayId"].Value);
        return true;
    }
}
