using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Forms;

public class ReportControl : UserControl
{
    private readonly IReportService _reportService;
    private readonly ComboBox _cmbReport = new();
    private readonly DateTimePicker _dtStart = new();
    private readonly DateTimePicker _dtEnd = new();
    private readonly Label _lblTitle = new();
    private readonly Label _lblCount = new();
    private readonly DataGridView _grid = new();

    public ReportControl(IReportService reportService)
    {
        _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
        Dock = DockStyle.Fill;
        BuildLayout();
    }

    private void BuildLayout()
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(8) };

        top.Controls.Add(new Label { Text = "Rapor:", Location = new Point(8, 12), AutoSize = true });
        _cmbReport.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbReport.Items.AddRange([
            "Tarih aralığına göre rezervasyonlar",
            "Oda doluluk / oda durumu özeti",
            "Oda türüne göre dağılım ve gelir"
        ]);
        _cmbReport.SelectedIndex = 0;
        _cmbReport.SetBounds(70, 8, 320, 23);
        top.Controls.Add(_cmbReport);

        top.Controls.Add(new Label { Text = "Başlangıç:", Location = new Point(8, 48), AutoSize = true });
        _dtStart.Format = DateTimePickerFormat.Short;
        _dtStart.Value = DateTime.Today.AddDays(-30);
        _dtStart.SetBounds(80, 44, 120, 23);
        top.Controls.Add(_dtStart);

        top.Controls.Add(new Label { Text = "Bitiş:", Location = new Point(220, 48), AutoSize = true });
        _dtEnd.Format = DateTimePickerFormat.Short;
        _dtEnd.Value = DateTime.Today.AddDays(60);
        _dtEnd.SetBounds(260, 44, 120, 23);
        top.Controls.Add(_dtEnd);

        var btnRun = new Button { Text = "Raporu Çalıştır", Width = 130, Location = new Point(420, 8) };
        btnRun.Click += (_, _) => RunReport();
        top.Controls.Add(btnRun);

        var header = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(8, 8, 8, 0) };
        _lblCount.Dock = DockStyle.Right;
        _lblCount.AutoSize = true;
        _lblCount.Padding = new Padding(8, 4, 8, 0);
        _lblCount.Text = "Kayıt: 0";
        _lblTitle.Dock = DockStyle.Fill;
        _lblTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        _lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        _lblTitle.Text = "Sonuç:";
        header.Controls.Add(_lblTitle);
        header.Controls.Add(_lblCount);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        Controls.Add(_grid);
        Controls.Add(header);
        Controls.Add(top);
    }

    private void RunReport()
    {
        try
        {
            switch (_cmbReport.SelectedIndex)
            {
                case 0:
                    var reservations = _reportService.GetReservationsByDateRange(_dtStart.Value.Date, _dtEnd.Value.Date);
                    _lblTitle.Text = "Rapor: Tarih aralığına göre rezervasyonlar";
                    _lblCount.Text = $"Kayıt: {reservations.Count}";
                    _grid.DataSource = reservations.Select(r => new
                    {
                        RezervasyonNo = r.ReservationId,
                        MüşteriNo = r.CustomerId,
                        OdaNo = r.RoomId,
                        Giriş = r.CheckInDate.ToShortDateString(),
                        Çıkış = r.CheckOutDate.ToShortDateString(),
                        Tutar = r.TotalAmount,
                        Durum = UiLabels.Reservation(r.Status)
                    }).ToList();
                    break;

                case 1:
                    var occupancy = _reportService.GetOccupancyByStatus();
                    _lblTitle.Text = "Rapor: Oda doluluk / oda durumu özeti";
                    _lblCount.Text = $"Kayıt: {occupancy.Count}";
                    _grid.DataSource = occupancy.Select(o => new
                    {
                        Durum = UiLabels.Room(o.Status),
                        OdaSayısı = o.RoomCount,
                        OranYüzde = o.RatioPercent
                    }).ToList();
                    break;

                case 2:
                    var revenue = _reportService.GetRevenueByRoomType(_dtStart.Value.Date, _dtEnd.Value.Date);
                    _lblTitle.Text = "Rapor: Oda türüne göre dağılım ve gelir";
                    _lblCount.Text = $"Kayıt: {revenue.Count}";
                    _grid.DataSource = revenue.Select(r => new
                    {
                        OdaTürü = r.TypeName,
                        OdaSayısı = r.RoomCount,
                        Rezervasyon = r.ReservationCount,
                        Gelir = r.TotalRevenue
                    }).ToList();
                    break;

                default:
                    throw new InvalidOperationException("Geçersiz rapor seçimi.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Rapor hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
