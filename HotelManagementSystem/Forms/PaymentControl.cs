using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms;

public class PaymentControl : UserControl
{
    private readonly IPaymentService _paymentService;
    private readonly IReservationService _reservationService;
    private readonly IStayService _stayService;
    private readonly ICustomerService _customerService;

    private readonly ComboBox _cmbTarget = new();
    private readonly NumericUpDown _numAmount = new();
    private readonly ComboBox _cmbMethod = new();
    private readonly DateTimePicker _dtPayment = new();
    private readonly Label _lblSummary = new();
    private readonly DataGridView _grid = new();

    public PaymentControl(
        IPaymentService paymentService,
        IReservationService reservationService,
        IStayService stayService,
        ICustomerService customerService)
    {
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
        _stayService = stayService ?? throw new ArgumentNullException(nameof(stayService));
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));

        Dock = DockStyle.Fill;
        BuildLayout();
        LoadTargets();
        LoadPayments();
    }

    private void BuildLayout()
    {
        var formPanel = new Panel { Dock = DockStyle.Top, Height = 160, Padding = new Padding(8) };

        formPanel.Controls.Add(new Label { Text = "Hedef:", Location = new Point(8, 12), AutoSize = true });
        _cmbTarget.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTarget.SetBounds(100, 8, 420, 23);
        _cmbTarget.SelectedIndexChanged += (_, _) => UpdateSummary();
        formPanel.Controls.Add(_cmbTarget);

        formPanel.Controls.Add(new Label { Text = "Tutar:", Location = new Point(8, 48), AutoSize = true });
        _numAmount.DecimalPlaces = 2;
        _numAmount.Maximum = 1_000_000;
        _numAmount.Minimum = 0;
        _numAmount.SetBounds(100, 44, 120, 23);
        formPanel.Controls.Add(_numAmount);

        formPanel.Controls.Add(new Label { Text = "Yöntem:", Location = new Point(240, 48), AutoSize = true });
        _cmbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbMethod.Items.AddRange([
            UiLabels.Method(PaymentMethod.Cash),
            UiLabels.Method(PaymentMethod.CreditCard),
            UiLabels.Method(PaymentMethod.DebitCard),
            UiLabels.Method(PaymentMethod.BankTransfer)
        ]);
        _cmbMethod.SelectedIndex = 0;
        _cmbMethod.SetBounds(300, 44, 140, 23);
        formPanel.Controls.Add(_cmbMethod);

        formPanel.Controls.Add(new Label { Text = "Tarih:", Location = new Point(8, 84), AutoSize = true });
        _dtPayment.Format = DateTimePickerFormat.Short;
        _dtPayment.Value = DateTime.Today;
        _dtPayment.SetBounds(100, 80, 140, 23);
        formPanel.Controls.Add(_dtPayment);

        _lblSummary.AutoSize = true;
        _lblSummary.Location = new Point(100, 116);
        _lblSummary.Text = "Toplam / ödenen / kalan / durum: -";
        formPanel.Controls.Add(_lblSummary);

        var btnPay = new Button { Text = "Ödeme Kaydet", Width = 120, Location = new Point(540, 8) };
        var btnRefresh = new Button { Text = "Yenile", Width = 90, Location = new Point(540, 44) };
        btnPay.Click += (_, _) => AddPayment();
        btnRefresh.Click += (_, _) => { LoadTargets(); LoadPayments(); UpdateSummary(); };
        formPanel.Controls.AddRange([btnPay, btnRefresh]);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        Controls.Add(_grid);
        Controls.Add(formPanel);
    }

    private void LoadTargets()
    {
        var customers = _customerService.GetCustomers().ToDictionary(c => c.Id, c => c.GetDisplayInfo());
        var items = new List<PaymentTarget>();

        foreach (var reservation in _reservationService.GetReservations()
                     .Where(r => r.Status != ReservationStatus.Cancelled)
                     .OrderByDescending(r => r.ReservationId))
        {
            var name = customers.GetValueOrDefault(reservation.CustomerId, "-");
            items.Add(new PaymentTarget(
                $"Rezervasyon #{reservation.ReservationId} | {name} | {UiLabels.Reservation(reservation.Status)}",
                reservation.ReservationId,
                null));
        }

        foreach (var stay in _stayService.GetStays().OrderByDescending(s => s.StayId))
        {
            var reservation = _reservationService.GetReservation(stay.ReservationId);
            var name = reservation is null ? "-" : customers.GetValueOrDefault(reservation.CustomerId, "-");
            items.Add(new PaymentTarget(
                $"Konaklama #{stay.StayId} (Rez. #{stay.ReservationId}) | {name} | {UiLabels.Stay(stay.Status)}",
                stay.ReservationId,
                stay.StayId));
        }

        _cmbTarget.DisplayMember = nameof(PaymentTarget.Display);
        _cmbTarget.ValueMember = nameof(PaymentTarget.Key);
        _cmbTarget.DataSource = items;
        UpdateSummary();
    }

    private void UpdateSummary()
    {
        if (_cmbTarget.SelectedItem is not PaymentTarget target)
        {
            _lblSummary.Text = "Toplam / ödenen / kalan / durum: -";
            return;
        }

        try
        {
            var total = _paymentService.GetBillTotal(target.ReservationId, target.StayId);
            var paid = _paymentService.GetTotalPaid(target.ReservationId, target.StayId);
            var remaining = _paymentService.GetRemainingAmount(target.ReservationId, target.StayId);
            var status = _paymentService.ResolvePaymentStatus(target.ReservationId, target.StayId);
            _lblSummary.Text = $"Toplam: {total:C} | Ödenen: {paid:C} | Kalan: {remaining:C} | Durum: {UiLabels.Payment(status)}";
        }
        catch (Exception ex)
        {
            _lblSummary.Text = ex.Message;
        }
    }

    private void AddPayment()
    {
        if (_cmbTarget.SelectedItem is not PaymentTarget target)
        {
            MessageBox.Show("Ödeme hedefi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var method = UiLabels.ParseMethod(_cmbMethod.SelectedItem!.ToString()!);
            var payment = _paymentService.AddPayment(
                _numAmount.Value,
                _dtPayment.Value.Date,
                method,
                target.ReservationId,
                target.StayId);

            MessageBox.Show(
                $"Ödeme kaydedildi. No: {payment.PaymentId}, Durum: {UiLabels.Payment(payment.Status)}",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _numAmount.Value = 0;
            LoadPayments();
            UpdateSummary();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadPayments()
    {
        _grid.DataSource = _paymentService.GetPayments()
            .OrderByDescending(p => p.PaymentId)
            .Select(p => new
            {
                ÖdemeNo = p.PaymentId,
                RezervasyonNo = p.ReservationId,
                KonaklamaNo = p.StayId,
                Tutar = p.Amount,
                Tarih = p.PaymentDate.ToShortDateString(),
                Yöntem = UiLabels.Method(p.Method),
                Durum = UiLabels.Payment(p.Status)
            }).ToList();
    }

    private sealed class PaymentTarget
    {
        public PaymentTarget(string display, int? reservationId, int? stayId)
        {
            Display = display;
            ReservationId = reservationId;
            StayId = stayId;
            Key = $"{reservationId}:{stayId}";
        }

        public string Key { get; }
        public string Display { get; }
        public int? ReservationId { get; }
        public int? StayId { get; }
    }
}
