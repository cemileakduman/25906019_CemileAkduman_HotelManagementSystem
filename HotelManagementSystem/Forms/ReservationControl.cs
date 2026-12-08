using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms;

public class ReservationControl : UserControl
{
    private readonly IReservationService _reservationService;
    private readonly ICustomerService _customerService;
    private readonly IRoomService _roomService;

    private readonly ComboBox _cmbCustomer = new();
    private readonly DateTimePicker _dtCheckIn = new();
    private readonly DateTimePicker _dtCheckOut = new();
    private readonly NumericUpDown _numGuests = new();
    private readonly ComboBox _cmbRoom = new();
    private readonly Label _lblPreview = new();
    private readonly DataGridView _grid = new();
    private readonly TextBox _txtSearch = new();
    private readonly ComboBox _cmbStatusFilter = new();
    private readonly ComboBox _cmbSort = new();

    public ReservationControl(
        IReservationService reservationService,
        ICustomerService customerService,
        IRoomService roomService)
    {
        _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));

        Dock = DockStyle.Fill;
        BuildLayout();
        LoadCustomers();
        RefreshAvailableRooms();
        LoadReservations();
    }

    private void BuildLayout()
    {
        var formPanel = new Panel { Dock = DockStyle.Top, Height = 200, Padding = new Padding(8) };

        formPanel.Controls.Add(new Label { Text = "Müşteri:", Location = new Point(8, 12), AutoSize = true });
        _cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbCustomer.SetBounds(100, 8, 320, 23);
        formPanel.Controls.Add(_cmbCustomer);

        formPanel.Controls.Add(new Label { Text = "Giriş:", Location = new Point(8, 48), AutoSize = true });
        _dtCheckIn.Format = DateTimePickerFormat.Short;
        _dtCheckIn.Value = DateTime.Today.AddDays(1);
        _dtCheckIn.SetBounds(100, 44, 140, 23);
        _dtCheckIn.ValueChanged += (_, _) => { RefreshAvailableRooms(); UpdatePreview(); };
        formPanel.Controls.Add(_dtCheckIn);

        formPanel.Controls.Add(new Label { Text = "Çıkış:", Location = new Point(260, 48), AutoSize = true });
        _dtCheckOut.Format = DateTimePickerFormat.Short;
        _dtCheckOut.Value = DateTime.Today.AddDays(3);
        _dtCheckOut.SetBounds(310, 44, 140, 23);
        _dtCheckOut.ValueChanged += (_, _) => { RefreshAvailableRooms(); UpdatePreview(); };
        formPanel.Controls.Add(_dtCheckOut);

        formPanel.Controls.Add(new Label { Text = "Konuk:", Location = new Point(8, 84), AutoSize = true });
        _numGuests.Minimum = 1;
        _numGuests.Maximum = 20;
        _numGuests.Value = 1;
        _numGuests.SetBounds(100, 80, 80, 23);
        _numGuests.ValueChanged += (_, _) => { RefreshAvailableRooms(); UpdatePreview(); };
        formPanel.Controls.Add(_numGuests);

        formPanel.Controls.Add(new Label { Text = "Müsait oda:", Location = new Point(8, 120), AutoSize = true });
        _cmbRoom.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbRoom.SetBounds(100, 116, 320, 23);
        _cmbRoom.SelectedIndexChanged += (_, _) => UpdatePreview();
        formPanel.Controls.Add(_cmbRoom);

        _lblPreview.AutoSize = true;
        _lblPreview.Location = new Point(100, 152);
        _lblPreview.Text = "Ücret önizleme: -";
        formPanel.Controls.Add(_lblPreview);

        var btnCreate = new Button { Text = "Rezervasyon Oluştur", Width = 150, Location = new Point(450, 8) };
        var btnRefreshRooms = new Button { Text = "Odaları Yenile", Width = 120, Location = new Point(450, 44) };
        var btnCancel = new Button { Text = "Seçili İptal", Width = 120, Location = new Point(450, 80) };
        btnCreate.Click += (_, _) => CreateReservation();
        btnRefreshRooms.Click += (_, _) => { LoadCustomers(); RefreshAvailableRooms(); LoadReservations(); };
        btnCancel.Click += (_, _) => CancelSelected();
        formPanel.Controls.AddRange([btnCreate, btnRefreshRooms, btnCancel]);

        var listTop = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(8) };
        listTop.Controls.Add(new Label { Text = "Ara:", Location = new Point(8, 10), AutoSize = true });
        _txtSearch.SetBounds(48, 6, 160, 23);
        _txtSearch.TextChanged += (_, _) => LoadReservations();
        listTop.Controls.Add(_txtSearch);

        listTop.Controls.Add(new Label { Text = "Durum:", Location = new Point(220, 10), AutoSize = true });
        _cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbStatusFilter.Items.Add("Tümü");
        _cmbStatusFilter.Items.AddRange([
            UiLabels.Reservation(ReservationStatus.Confirmed),
            UiLabels.Reservation(ReservationStatus.CheckedIn),
            UiLabels.Reservation(ReservationStatus.CheckedOut),
            UiLabels.Reservation(ReservationStatus.Cancelled)
        ]);
        _cmbStatusFilter.SelectedIndex = 0;
        _cmbStatusFilter.SetBounds(270, 6, 140, 23);
        _cmbStatusFilter.SelectedIndexChanged += (_, _) => LoadReservations();
        listTop.Controls.Add(_cmbStatusFilter);

        listTop.Controls.Add(new Label { Text = "Sırala:", Location = new Point(410, 10), AutoSize = true });
        _cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbSort.Items.AddRange([
            "Giriş (yeni→eski)",
            "Giriş (eski→yeni)",
            "Tutar (artan)",
            "Tutar (azalan)"
        ]);
        _cmbSort.SelectedIndex = 0;
        _cmbSort.SetBounds(460, 6, 150, 23);
        _cmbSort.SelectedIndexChanged += (_, _) => LoadReservations();
        listTop.Controls.Add(_cmbSort);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        Controls.Add(_grid);
        Controls.Add(listTop);
        Controls.Add(formPanel);
    }

    private void LoadCustomers()
    {
        var items = _customerService.GetCustomers()
            .OrderBy(c => c.FirstName)
            .Select(c => new CustomerItem(c.Id, c.GetDisplayInfo()))
            .ToList();

        _cmbCustomer.DisplayMember = nameof(CustomerItem.Display);
        _cmbCustomer.ValueMember = nameof(CustomerItem.Id);
        _cmbCustomer.DataSource = items;
    }

    private void RefreshAvailableRooms()
    {
        try
        {
            var rooms = _reservationService.GetAvailableRooms(
                _dtCheckIn.Value.Date,
                _dtCheckOut.Value.Date,
                (int)_numGuests.Value);

            var items = rooms.Select(r =>
            {
                var type = _roomService.GetRoomType(r.RoomTypeId)?.TypeName ?? "-";
                return new RoomItem(r.RoomId, $"{r.RoomNumber} | {type} | Kap:{r.Capacity} | {r.NightlyRate:C}");
            }).ToList();

            _cmbRoom.DisplayMember = nameof(RoomItem.Display);
            _cmbRoom.ValueMember = nameof(RoomItem.Id);
            _cmbRoom.DataSource = items;
            UpdatePreview();
        }
        catch (Exception ex)
        {
            _cmbRoom.DataSource = null;
            _lblPreview.Text = "Ücret önizleme: -";
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdatePreview()
    {
        try
        {
            if (_cmbRoom.SelectedValue is not int roomId)
            {
                _lblPreview.Text = "Ücret önizleme: -";
                return;
            }

            var total = _reservationService.CalculatePreview(roomId, _dtCheckIn.Value.Date, _dtCheckOut.Value.Date);
            _lblPreview.Text = $"Ücret önizleme: {total:C}";
        }
        catch (Exception ex)
        {
            _lblPreview.Text = $"Ücret önizleme: ({ex.Message})";
        }
    }

    private void CreateReservation()
    {
        try
        {
            if (_cmbCustomer.SelectedValue is not int customerId)
                throw new InvalidOperationException("Müşteri seçiniz.");
            if (_cmbRoom.SelectedValue is not int roomId)
                throw new InvalidOperationException("Müsait oda seçiniz.");

            var reservation = _reservationService.CreateReservation(
                customerId,
                roomId,
                _dtCheckIn.Value.Date,
                _dtCheckOut.Value.Date,
                (int)_numGuests.Value);

            MessageBox.Show(
                $"Rezervasyon oluşturuldu. No: {reservation.ReservationId}, Tutar: {reservation.TotalAmount:C}",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            RefreshAvailableRooms();
            LoadReservations();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CancelSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is null)
        {
            MessageBox.Show("İptal edilecek rezervasyonu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var id = Convert.ToInt32(_grid.CurrentRow.Cells["RezervasyonNo"].Value);
        if (MessageBox.Show("Seçili rezervasyon iptal edilsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _reservationService.CancelReservation(id);
            MessageBox.Show("Rezervasyon iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshAvailableRooms();
            LoadReservations();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "İptal engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LoadReservations()
    {
        try
        {
            var customers = _customerService.GetCustomers().ToDictionary(c => c.Id, c => c.GetDisplayInfo());
            var rooms = _roomService.GetRooms().ToDictionary(r => r.RoomId, r => r.RoomNumber);

            ReservationStatus? statusFilter = null;
            if (_cmbStatusFilter.SelectedIndex > 0)
                statusFilter = UiLabels.ParseReservation(_cmbStatusFilter.SelectedItem!.ToString()!);

            var sortOrder = _cmbSort.SelectedIndex switch
            {
                1 => ReservationSortOrder.CheckInAscending,
                2 => ReservationSortOrder.AmountAscending,
                3 => ReservationSortOrder.AmountDescending,
                _ => ReservationSortOrder.CheckInDescending
            };

            var filtered = ListQueryHelper.QueryReservations(
                _reservationService.GetReservations(),
                _txtSearch.Text,
                statusFilter,
                sortOrder,
                r => $"{customers.GetValueOrDefault(r.CustomerId, "")} {rooms.GetValueOrDefault(r.RoomId, "")}");

            _grid.DataSource = filtered.Select(r => new
            {
                RezervasyonNo = r.ReservationId,
                Müşteri = customers.GetValueOrDefault(r.CustomerId, "-"),
                Oda = rooms.GetValueOrDefault(r.RoomId, "-"),
                Giriş = r.CheckInDate.ToShortDateString(),
                Çıkış = r.CheckOutDate.ToShortDateString(),
                Konuk = r.GuestCount,
                Tutar = r.TotalAmount,
                Durum = UiLabels.Reservation(r.Status)
            }).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Rezervasyon listesi yüklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed record CustomerItem(int Id, string Display);
    private sealed record RoomItem(int Id, string Display);
}
