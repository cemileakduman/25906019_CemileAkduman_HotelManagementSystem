using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms;

public class RoomManagementControl : UserControl
{
    private readonly IRoomService _roomService;
    private readonly DataGridView _grid = new();
    private readonly TextBox _txtSearch = new();
    private readonly ComboBox _cmbFilterStatus = new();
    private readonly ComboBox _cmbFilterType = new();
    private readonly ComboBox _cmbSort = new();
    private readonly TextBox _txtNumber = new();
    private readonly ComboBox _cmbType = new();
    private readonly NumericUpDown _numCapacity = new();
    private readonly NumericUpDown _numRate = new();
    private readonly ComboBox _cmbStatus = new();
    private int? _selectedId;

    public RoomManagementControl(IRoomService roomService)
    {
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
        Dock = DockStyle.Fill;
        BuildLayout();
        ReloadTypeCombos();
        LoadGrid();
    }

    private void BuildLayout()
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
        top.Controls.Add(new Label { Text = "Ara:", AutoSize = true, Location = new Point(8, 14) });
        _txtSearch.SetBounds(48, 10, 120, 23);
        _txtSearch.TextChanged += (_, _) => LoadGrid();
        top.Controls.Add(_txtSearch);

        top.Controls.Add(new Label { Text = "Durum:", AutoSize = true, Location = new Point(180, 14) });
        _cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbFilterStatus.Items.Add("Tümü");
        _cmbFilterStatus.Items.AddRange([
            UiLabels.Room(RoomStatus.Available),
            UiLabels.Room(RoomStatus.Reserved),
            UiLabels.Room(RoomStatus.Occupied),
            UiLabels.Room(RoomStatus.Maintenance)
        ]);
        _cmbFilterStatus.SelectedIndex = 0;
        _cmbFilterStatus.SetBounds(230, 10, 110, 23);
        _cmbFilterStatus.SelectedIndexChanged += (_, _) => LoadGrid();
        top.Controls.Add(_cmbFilterStatus);

        top.Controls.Add(new Label { Text = "Tür:", AutoSize = true, Location = new Point(350, 14) });
        _cmbFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbFilterType.SetBounds(385, 10, 130, 23);
        _cmbFilterType.SelectedIndexChanged += (_, _) => LoadGrid();
        top.Controls.Add(_cmbFilterType);

        top.Controls.Add(new Label { Text = "Sırala:", AutoSize = true, Location = new Point(530, 14) });
        _cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbSort.Items.AddRange(["Numara", "Ücret (artan)", "Ücret (azalan)"]);
        _cmbSort.SelectedIndex = 0;
        _cmbSort.SetBounds(575, 10, 130, 23);
        _cmbSort.SelectedIndexChanged += (_, _) => LoadGrid();
        top.Controls.Add(_cmbSort);

        var formPanel = new Panel { Dock = DockStyle.Bottom, Height = 200, Padding = new Padding(8) };
        int y = 10;
        AddLabeled(formPanel, "Oda no:", _txtNumber, 100, ref y);

        _cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbType.Width = 200;
        AddLabeled(formPanel, "Oda türü:", _cmbType, 100, ref y);

        _numCapacity.Minimum = 1;
        _numCapacity.Maximum = 20;
        _numCapacity.Value = 2;
        _numCapacity.Width = 80;
        AddLabeled(formPanel, "Kapasite:", _numCapacity, 100, ref y);

        _numRate.DecimalPlaces = 2;
        _numRate.Maximum = 1_000_000;
        _numRate.Minimum = 0;
        _numRate.Width = 120;
        AddLabeled(formPanel, "Gecelik ücret:", _numRate, 100, ref y);

        _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbStatus.Width = 160;
        FillEditableStatuses();
        AddLabeled(formPanel, "Durum:", _cmbStatus, 100, ref y);

        var btnAdd = new Button { Text = "Ekle", Width = 90, Location = new Point(360, 10) };
        var btnUpdate = new Button { Text = "Güncelle", Width = 90, Location = new Point(360, 44) };
        var btnDelete = new Button { Text = "Sil", Width = 90, Location = new Point(360, 78) };
        var btnClear = new Button { Text = "Temizle", Width = 90, Location = new Point(360, 112) };
        var btnRefreshTypes = new Button { Text = "Türleri Yenile", Width = 110, Location = new Point(460, 10) };
        btnAdd.Click += (_, _) => AddRoom();
        btnUpdate.Click += (_, _) => UpdateRoom();
        btnDelete.Click += (_, _) => DeleteRoom();
        btnClear.Click += (_, _) => ClearForm();
        btnRefreshTypes.Click += (_, _) => { ReloadTypeCombos(); LoadGrid(); };
        formPanel.Controls.AddRange([btnAdd, btnUpdate, btnDelete, btnClear, btnRefreshTypes]);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.SelectionChanged += (_, _) => OnSelectionChanged();

        Controls.Add(_grid);
        Controls.Add(formPanel);
        Controls.Add(top);
    }

    private static void AddLabeled(Control parent, string label, Control input, int labelWidth, ref int y)
    {
        parent.Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(8, y + 3) });
        input.Location = new Point(8 + labelWidth, y);
        parent.Controls.Add(input);
        y += 28;
    }

    private void ReloadTypeCombos()
    {
        var types = _roomService.GetRoomTypes().OrderBy(t => t.TypeName).ToList();

        _cmbType.DisplayMember = "TypeName";
        _cmbType.ValueMember = "RoomTypeId";
        _cmbType.DataSource = types.ToList();

        var filterItems = new List<RoomType> { new(0, "Tümü", "", 0) };
        filterItems.AddRange(types);
        _cmbFilterType.DisplayMember = "TypeName";
        _cmbFilterType.ValueMember = "RoomTypeId";
        _cmbFilterType.DataSource = filterItems;
    }

    private void FillEditableStatuses(RoomStatus? currentSystemStatus = null)
    {
        _cmbStatus.Items.Clear();
        _cmbStatus.Enabled = true;

        if (currentSystemStatus is RoomStatus.Reserved or RoomStatus.Occupied)
        {
            _cmbStatus.Items.Add(UiLabels.Room(currentSystemStatus.Value));
            _cmbStatus.SelectedIndex = 0;
            _cmbStatus.Enabled = false;
            return;
        }

        _cmbStatus.Items.Add(UiLabels.Room(RoomStatus.Available));
        _cmbStatus.Items.Add(UiLabels.Room(RoomStatus.Maintenance));
        _cmbStatus.SelectedIndex = 0;
    }

    private void LoadGrid()
    {
        var types = _roomService.GetRoomTypes().ToDictionary(t => t.RoomTypeId, t => t.TypeName);
        var query = _roomService.GetRooms().AsEnumerable();

        var term = _txtSearch.Text.Trim();
        if (!string.IsNullOrEmpty(term))
            query = query.Where(r => r.RoomNumber.Contains(term, StringComparison.OrdinalIgnoreCase));

        if (_cmbFilterStatus.SelectedIndex > 0)
        {
            var statusFilter = UiLabels.ParseRoom(_cmbFilterStatus.SelectedItem!.ToString()!);
            query = query.Where(r => r.Status == statusFilter);
        }

        if (_cmbFilterType.SelectedValue is int typeId && typeId > 0)
            query = query.Where(r => r.RoomTypeId == typeId);

        query = _cmbSort.SelectedIndex switch
        {
            1 => query.OrderBy(r => r.NightlyRate),
            2 => query.OrderByDescending(r => r.NightlyRate),
            _ => query.OrderBy(r => r.RoomNumber)
        };

        _grid.DataSource = query.Select(r => new
        {
            OdaNo = r.RoomId,
            Numara = r.RoomNumber,
            Tür = types.GetValueOrDefault(r.RoomTypeId, "-"),
            Kapasite = r.Capacity,
            Ücret = r.NightlyRate,
            Durum = UiLabels.Room(r.Status)
        }).ToList();
    }

    private void OnSelectionChanged()
    {
        if (_grid.CurrentRow?.DataBoundItem is null) return;
        var id = Convert.ToInt32(_grid.CurrentRow.Cells["OdaNo"].Value);
        var room = _roomService.GetRoom(id);
        if (room is null) return;

        _selectedId = room.RoomId;
        _txtNumber.Text = room.RoomNumber;
        _cmbType.SelectedValue = room.RoomTypeId;
        _numCapacity.Value = room.Capacity;
        _numRate.Value = room.NightlyRate;
        FillEditableStatuses(room.Status);
        if (_cmbStatus.Enabled)
            _cmbStatus.SelectedItem = UiLabels.Room(room.Status);
    }

    private RoomStatus ReadEditableStatus() =>
        UiLabels.ParseRoom(_cmbStatus.SelectedItem!.ToString()!);

    private void AddRoom()
    {
        try
        {
            if (_cmbType.SelectedValue is not int typeId)
                throw new InvalidOperationException("Oda türü seçiniz.");

            var status = ReadEditableStatus();
            if (status is not (RoomStatus.Available or RoomStatus.Maintenance))
                throw new InvalidOperationException("Yeni oda yalnızca Müsait veya Bakımda olabilir.");

            _roomService.AddRoom(_txtNumber.Text, typeId, (int)_numCapacity.Value, _numRate.Value, status);
            MessageBox.Show("Oda eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateRoom()
    {
        if (_selectedId is null)
        {
            MessageBox.Show("Güncellenecek odayı listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var existing = _roomService.GetRoom(_selectedId.Value)
                ?? throw new InvalidOperationException("Oda bulunamadı.");

            if (_cmbType.SelectedValue is not int typeId)
                throw new InvalidOperationException("Oda türü seçiniz.");

            var status = existing.Status is RoomStatus.Reserved or RoomStatus.Occupied
                ? existing.Status
                : ReadEditableStatus();

            if (status is (RoomStatus.Reserved or RoomStatus.Occupied) &&
                existing.Status is not (RoomStatus.Reserved or RoomStatus.Occupied))
            {
                throw new InvalidOperationException("Rezerve veya Dolu durumu yalnızca sistem tarafından atanır.");
            }

            var room = new Room(_selectedId.Value, _txtNumber.Text, typeId, (int)_numCapacity.Value, _numRate.Value, status);
            _roomService.UpdateRoom(room);
            MessageBox.Show("Oda güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteRoom()
    {
        if (_selectedId is null)
        {
            MessageBox.Show("Silinecek odayı listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Seçili oda silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _roomService.DeleteRoom(_selectedId.Value);
            MessageBox.Show("Oda silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Silme engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ClearForm()
    {
        _selectedId = null;
        _txtNumber.Clear();
        _numCapacity.Value = 2;
        _numRate.Value = 0;
        FillEditableStatuses();
        if (_cmbType.Items.Count > 0) _cmbType.SelectedIndex = 0;
        _grid.ClearSelection();
    }
}
