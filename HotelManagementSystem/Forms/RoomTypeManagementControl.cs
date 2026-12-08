using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms;

public class RoomTypeManagementControl : UserControl
{
    private readonly IRoomService _roomService;
    private readonly DataGridView _grid = new();
    private readonly TextBox _txtSearch = new();
    private readonly ComboBox _cmbSort = new();
    private readonly TextBox _txtName = new();
    private readonly TextBox _txtDescription = new();
    private readonly NumericUpDown _numBaseRate = new();
    private int? _selectedId;

    public RoomTypeManagementControl(IRoomService roomService)
    {
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
        Dock = DockStyle.Fill;
        BuildLayout();
        LoadGrid();
    }

    private void BuildLayout()
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
        top.Controls.Add(new Label { Text = "Ara:", AutoSize = true, Location = new Point(8, 14) });
        _txtSearch.SetBounds(48, 10, 180, 23);
        _txtSearch.TextChanged += (_, _) => LoadGrid();
        top.Controls.Add(_txtSearch);

        top.Controls.Add(new Label { Text = "Sırala:", AutoSize = true, Location = new Point(250, 14) });
        _cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbSort.Items.AddRange(["Ad (A-Z)", "Ad (Z-A)", "Ücret (artan)", "Ücret (azalan)"]);
        _cmbSort.SelectedIndex = 0;
        _cmbSort.SetBounds(300, 10, 150, 23);
        _cmbSort.SelectedIndexChanged += (_, _) => LoadGrid();
        top.Controls.Add(_cmbSort);

        var formPanel = new Panel { Dock = DockStyle.Bottom, Height = 160, Padding = new Padding(8) };
        int y = 10;
        AddLabeled(formPanel, "Tür adı:", _txtName, 100, ref y);
        AddLabeled(formPanel, "Açıklama:", _txtDescription, 100, ref y);
        _numBaseRate.DecimalPlaces = 2;
        _numBaseRate.Maximum = 1_000_000;
        _numBaseRate.Minimum = 0;
        _numBaseRate.Width = 120;
        AddLabeled(formPanel, "Temel ücret:", _numBaseRate, 100, ref y);

        var btnAdd = new Button { Text = "Ekle", Width = 90, Location = new Point(420, 10) };
        var btnUpdate = new Button { Text = "Güncelle", Width = 90, Location = new Point(420, 44) };
        var btnDelete = new Button { Text = "Sil", Width = 90, Location = new Point(420, 78) };
        var btnClear = new Button { Text = "Temizle", Width = 90, Location = new Point(420, 112) };
        btnAdd.Click += (_, _) => AddType();
        btnUpdate.Click += (_, _) => UpdateType();
        btnDelete.Click += (_, _) => DeleteType();
        btnClear.Click += (_, _) => ClearForm();
        formPanel.Controls.AddRange([btnAdd, btnUpdate, btnDelete, btnClear]);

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
        input.Width = Math.Max(input.Width, 280);
        parent.Controls.Add(input);
        y += 30;
    }

    private void LoadGrid()
    {
        var query = _roomService.GetRoomTypes().AsEnumerable();
        var term = _txtSearch.Text.Trim();
        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(t =>
                t.TypeName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        query = _cmbSort.SelectedIndex switch
        {
            1 => query.OrderByDescending(t => t.TypeName),
            2 => query.OrderBy(t => t.BaseRate),
            3 => query.OrderByDescending(t => t.BaseRate),
            _ => query.OrderBy(t => t.TypeName)
        };

        _grid.DataSource = query.Select(t => new
        {
            TürNo = t.RoomTypeId,
            Ad = t.TypeName,
            Açıklama = t.Description,
            TemelÜcret = t.BaseRate
        }).ToList();
    }

    private void OnSelectionChanged()
    {
        if (_grid.CurrentRow?.DataBoundItem is null) return;
        var id = Convert.ToInt32(_grid.CurrentRow.Cells["TürNo"].Value);
        var type = _roomService.GetRoomType(id);
        if (type is null) return;

        _selectedId = type.RoomTypeId;
        _txtName.Text = type.TypeName;
        _txtDescription.Text = type.Description;
        _numBaseRate.Value = type.BaseRate;
    }

    private void AddType()
    {
        try
        {
            _roomService.AddRoomType(_txtName.Text, _txtDescription.Text, _numBaseRate.Value);
            MessageBox.Show("Oda türü eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateType()
    {
        if (_selectedId is null)
        {
            MessageBox.Show("Güncellenecek kaydı listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var type = new RoomType(_selectedId.Value, _txtName.Text, _txtDescription.Text, _numBaseRate.Value);
            _roomService.UpdateRoomType(type);
            MessageBox.Show("Oda türü güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteType()
    {
        if (_selectedId is null)
        {
            MessageBox.Show("Silinecek kaydı listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Seçili oda türü silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _roomService.DeleteRoomType(_selectedId.Value);
            MessageBox.Show("Oda türü silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        _txtName.Clear();
        _txtDescription.Clear();
        _numBaseRate.Value = 0;
        _grid.ClearSelection();
    }
}
