using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms;

public class CustomerManagementControl : UserControl
{
    private readonly ICustomerService _customerService;
    private readonly DataGridView _grid = new();
    private readonly DataGridView _historyGrid = new();
    private readonly TextBox _txtSearch = new();
    private readonly ComboBox _cmbSort = new();
    private readonly TextBox _txtFirstName = new();
    private readonly TextBox _txtLastName = new();
    private readonly TextBox _txtPhone = new();
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtIdentity = new();
    private int? _selectedId;

    public CustomerManagementControl(ICustomerService customerService)
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        Dock = DockStyle.Fill;
        BuildLayout();
        LoadGrid();
    }

    private void BuildLayout()
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
        top.Controls.Add(new Label { Text = "Ara:", AutoSize = true, Location = new Point(8, 14) });
        _txtSearch.SetBounds(48, 10, 200, 23);
        _txtSearch.TextChanged += (_, _) => LoadGrid();
        top.Controls.Add(_txtSearch);

        top.Controls.Add(new Label { Text = "Sırala:", AutoSize = true, Location = new Point(270, 14) });
        _cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbSort.Items.AddRange(["Ad Soyad (A-Z)", "Ad Soyad (Z-A)", "Telefon"]);
        _cmbSort.SelectedIndex = 0;
        _cmbSort.SetBounds(320, 10, 160, 23);
        _cmbSort.SelectedIndexChanged += (_, _) => LoadGrid();
        top.Controls.Add(_cmbSort);

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 280 };
        var formPanel = new Panel { Dock = DockStyle.Left, Width = 360, Padding = new Padding(8) };
        int y = 10;
        AddLabeled(formPanel, "Ad:", _txtFirstName, 90, ref y);
        AddLabeled(formPanel, "Soyad:", _txtLastName, 90, ref y);
        AddLabeled(formPanel, "Telefon:", _txtPhone, 90, ref y);
        AddLabeled(formPanel, "E-posta:", _txtEmail, 90, ref y);
        AddLabeled(formPanel, "Kimlik/Pasaport:", _txtIdentity, 90, ref y);

        var btnAdd = new Button { Text = "Ekle", Width = 80, Location = new Point(100, y + 8) };
        var btnUpdate = new Button { Text = "Güncelle", Width = 80, Location = new Point(190, y + 8) };
        var btnDelete = new Button { Text = "Sil", Width = 80, Location = new Point(280, y + 8) };
        var btnClear = new Button { Text = "Temizle", Width = 80, Location = new Point(100, y + 42) };
        btnAdd.Click += (_, _) => AddCustomer();
        btnUpdate.Click += (_, _) => UpdateCustomer();
        btnDelete.Click += (_, _) => DeleteCustomer();
        btnClear.Click += (_, _) => ClearForm();
        formPanel.Controls.AddRange([btnAdd, btnUpdate, btnDelete, btnClear]);

        var historyPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        historyPanel.Controls.Add(new Label
        {
            Text = "Seçili müşteri geçmişi (rezervasyon + konaklama)",
            Dock = DockStyle.Top,
            Height = 24
        });
        _historyGrid.Dock = DockStyle.Fill;
        _historyGrid.ReadOnly = true;
        _historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        historyPanel.Controls.Add(_historyGrid);

        bottom.Controls.Add(historyPanel);
        bottom.Controls.Add(formPanel);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.SelectionChanged += (_, _) => OnSelectionChanged();

        Controls.Add(_grid);
        Controls.Add(bottom);
        Controls.Add(top);
    }

    private static void AddLabeled(Control parent, string label, Control input, int labelWidth, ref int y)
    {
        parent.Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(8, y + 3) });
        input.Location = new Point(8 + labelWidth, y);
        input.Width = 220;
        parent.Controls.Add(input);
        y += 28;
    }

    private void LoadGrid()
    {
        var query = _customerService.GetCustomers().AsEnumerable();
        var term = _txtSearch.Text.Trim();
        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(c =>
                c.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.LastName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.Phone.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.GetDisplayInfo().Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        query = _cmbSort.SelectedIndex switch
        {
            1 => query.OrderByDescending(c => c.LastName).ThenByDescending(c => c.FirstName),
            2 => query.OrderBy(c => c.Phone),
            _ => query.OrderBy(c => c.FirstName).ThenBy(c => c.LastName)
        };

        _grid.DataSource = query.Select(c => new
        {
            MüşteriNo = c.Id,
            Özet = c.GetDisplayInfo(),
            Ad = c.FirstName,
            Soyad = c.LastName,
            Telefon = c.Phone,
            Eposta = c.Email,
            Kimlik = c.PassportOrIdentityNo
        }).ToList();
    }

    public void SelectCustomerById(int customerId)
    {
        for (var i = 0; i < _grid.Rows.Count; i++)
        {
            if (Convert.ToInt32(_grid.Rows[i].Cells["MüşteriNo"].Value) != customerId)
                continue;

            _grid.ClearSelection();
            _grid.Rows[i].Selected = true;
            _grid.CurrentCell = _grid.Rows[i].Cells[0];
            ApplyCustomerSelection(customerId);
            return;
        }
    }

    private void OnSelectionChanged()
    {
        if (_grid.CurrentRow?.DataBoundItem is null) return;
        var id = Convert.ToInt32(_grid.CurrentRow.Cells["MüşteriNo"].Value);
        ApplyCustomerSelection(id);
    }

    private void ApplyCustomerSelection(int id)
    {
        var customer = _customerService.GetCustomer(id);
        if (customer is null) return;

        _selectedId = customer.Id;
        _txtFirstName.Text = customer.FirstName;
        _txtLastName.Text = customer.LastName;
        _txtPhone.Text = customer.Phone;
        _txtEmail.Text = customer.Email;
        _txtIdentity.Text = customer.PassportOrIdentityNo;
        LoadHistory(customer.Id);
    }

    private void LoadHistory(int customerId)
    {
        try
        {
            var (reservations, stays) = _customerService.GetCustomerHistory(customerId);
            var stayByReservation = stays.GroupBy(s => s.ReservationId)
                .ToDictionary(g => g.Key, g => g.First());

            _historyGrid.DataSource = reservations.Select(r =>
            {
                stayByReservation.TryGetValue(r.ReservationId, out var stay);
                return new
                {
                    RezervasyonNo = r.ReservationId,
                    Giriş = r.CheckInDate.ToShortDateString(),
                    Çıkış = r.CheckOutDate.ToShortDateString(),
                    RezervasyonDurumu = UiLabels.Reservation(r.Status),
                    Konaklama = stay is null ? "-" : UiLabels.Stay(stay.Status),
                    EkÜcret = stay?.ExtraCharges ?? 0m,
                    Tutar = r.TotalAmount
                };
            }).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddCustomer()
    {
        try
        {
            _customerService.AddCustomer(
                _txtFirstName.Text,
                _txtLastName.Text,
                _txtPhone.Text,
                _txtEmail.Text,
                _txtIdentity.Text);
            MessageBox.Show("Müşteri eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateCustomer()
    {
        if (_selectedId is null)
        {
            MessageBox.Show("Güncellenecek müşteriyi listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var customer = new Customer(
                _selectedId.Value,
                _txtFirstName.Text,
                _txtLastName.Text,
                _txtPhone.Text,
                _txtEmail.Text,
                _txtIdentity.Text);
            _customerService.UpdateCustomer(customer);
            MessageBox.Show("Müşteri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadGrid();
            LoadHistory(_selectedId.Value);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteCustomer()
    {
        if (_selectedId is null)
        {
            MessageBox.Show("Silinecek müşteriyi listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Seçili müşteri silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _customerService.DeleteCustomer(_selectedId.Value);
            MessageBox.Show("Müşteri silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        _txtFirstName.Clear();
        _txtLastName.Clear();
        _txtPhone.Clear();
        _txtEmail.Clear();
        _txtIdentity.Clear();
        _historyGrid.DataSource = null;
        _grid.ClearSelection();
    }
}
