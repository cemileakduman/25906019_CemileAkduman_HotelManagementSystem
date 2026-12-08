using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using HotelManagementSystem.Forms;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Helpers;

/// <summary>
/// docs/screenshots altındaki 01–14 görsellerini üretir. Program arg: --capture-screenshots [klasör]
/// </summary>
public static class ScreenshotRunner
{
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    public static void Run(
        string outputDir,
        IRoomService roomService,
        ICustomerService customerService,
        IReservationService reservationService,
        IStayService stayService,
        IPaymentService paymentService,
        IDashboardService dashboardService,
        IReportService reportService,
        IDataChangeNotifier changeNotifier)
    {
        Directory.CreateDirectory(outputDir);

        var form = new MainForm(
            roomService,
            customerService,
            reservationService,
            stayService,
            paymentService,
            dashboardService,
            reportService,
            changeNotifier)
        {
            WindowState = FormWindowState.Normal,
            StartPosition = FormStartPosition.Manual,
            Bounds = new Rectangle(40, 40, 1280, 800)
        };

        form.Shown += (_, _) =>
        {
            try
            {
                CaptureAll(form, outputDir, reservationService, stayService, customerService, reportService);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Screenshot hata");
            }
            finally
            {
                form.Close();
            }
        };

        Application.Run(form);
    }

    private static void CaptureAll(
        MainForm form,
        string outputDir,
        IReservationService reservationService,
        IStayService stayService,
        ICustomerService customerService,
        IReportService reportService)
    {
        form.BringToFront();
        SetForegroundWindow(form.Handle);
        Application.DoEvents();
        Thread.Sleep(400);

        var tabs = form.Controls.OfType<TabControl>().First();

        void SelectTab(int index)
        {
            tabs.SelectedIndex = index;
            Application.DoEvents();
            Thread.Sleep(350);
        }

        void Shot(string name)
        {
            Application.DoEvents();
            Thread.Sleep(150);
            using var bmp = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
            bmp.Save(Path.Combine(outputDir, name), ImageFormat.Png);
        }

        // 01 + 11 Ana sayfa / dashboard
        SelectTab(0);
        Shot("01_ana_sayfa.png");
        File.Copy(Path.Combine(outputDir, "01_ana_sayfa.png"), Path.Combine(outputDir, "11_dashboard.png"), true);

        // 03 Oda türleri
        SelectTab(1);
        Shot("03_oda_turu.png");

        // 02 Odalar
        SelectTab(2);
        Shot("02_oda_yonetimi.png");

        // 04 / 05 Müşteriler + geçmiş
        SelectTab(3);
        var customerControl = tabs.TabPages[3].Controls.OfType<CustomerManagementControl>().FirstOrDefault();
        var ayse = customerService.GetCustomers()
            .FirstOrDefault(c => c.FirstName.Contains("Ayşe", StringComparison.OrdinalIgnoreCase)
                                 || c.FirstName.Contains("Ayse", StringComparison.OrdinalIgnoreCase));
        if (customerControl is not null && ayse is not null)
            customerControl.SelectCustomerById(ayse.Id);
        Application.DoEvents();
        Thread.Sleep(400);
        Shot("04_musteri.png");
        Shot("05_musteri_gecmisi.png");

        // 06 Silme engeli (MessageBox + form)
        CaptureWithDialog(
            form,
            Path.Combine(outputDir, "06_silme_engeli.png"),
            () =>
            {
                try
                {
                    var active = customerService.GetCustomers().First(c =>
                    {
                        var (reservations, _) = customerService.GetCustomerHistory(c.Id);
                        return reservations.Any(r =>
                            r.Status is ReservationStatus.Confirmed or ReservationStatus.CheckedIn);
                    });
                    customerService.DeleteCustomer(active.Id);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Silme engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            });

        // 07 Rezervasyon
        SelectTab(4);
        Shot("07_rezervasyon.png");

        // 08 Check-in/out — önce bir check-in yap
        SelectTab(5);
        var confirmed = reservationService.GetReservations()
            .FirstOrDefault(r => r.Status == ReservationStatus.Confirmed);
        if (confirmed is not null)
            stayService.CheckIn(confirmed.ReservationId);

        var checkInControl = tabs.TabPages[5].Controls.OfType<CheckInOutControl>().FirstOrDefault();
        checkInControl?.Reload();
        Application.DoEvents();
        Thread.Sleep(400);
        Shot("08_checkin_checkout.png");

        // 09 Ödeme
        SelectTab(6);
        Shot("09_odeme.png");

        // 10 İptal engeli
        SelectTab(4);
        CaptureWithDialog(
            form,
            Path.Combine(outputDir, "10_iptal_engeli.png"),
            () =>
            {
                var checkedIn = reservationService.GetReservations()
                    .FirstOrDefault(r => r.Status == ReservationStatus.CheckedIn);
                if (checkedIn is null)
                {
                    MessageBox.Show("Checked-in rezervasyon yok.", "İptal engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    reservationService.CancelReservation(checkedIn.ReservationId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "İptal engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            });

        // 12–14 Raporlar
        SelectTab(7);
        var reportPage = tabs.TabPages[7];
        var reportCombo = FindCombo(reportPage);
        var runButton = FindButton(reportPage, "Raporu Çalıştır");

        void RunReport(int index, string file)
        {
            if (reportCombo is not null)
            {
                reportCombo.SelectedIndex = index;
                Application.DoEvents();
            }
            runButton?.PerformClick();
            Application.DoEvents();
            Thread.Sleep(250);
            Shot(file);
        }

        RunReport(0, "12_rapor_tarih_araligi.png");
        RunReport(1, "13_rapor_doluluk.png");
        RunReport(2, "14_rapor_tur_gelir.png");
    }

    private static void CaptureWithDialog(Form form, string path, Action showDialog)
    {
        var saved = false;
        var worker = new Thread(() =>
        {
            Thread.Sleep(600);
            try
            {
                var bounds = form.Bounds;
                var left = Math.Max(0, bounds.Left - 20);
                var top = Math.Max(0, bounds.Top - 20);
                var width = bounds.Width + 40;
                var height = bounds.Height + 40;
                using var bmp = new Bitmap(width, height);
                using var g = Graphics.FromImage(bmp);
                g.CopyFromScreen(left, top, 0, 0, new Size(width, height));
                bmp.Save(path, ImageFormat.Png);
                saved = true;
            }
            catch
            {
                // ignore capture errors
            }

            keybd_event(0x0D, 0, 0, UIntPtr.Zero);
            keybd_event(0x0D, 0, 2, UIntPtr.Zero);
        });
        worker.IsBackground = true;
        worker.SetApartmentState(ApartmentState.STA);
        worker.Start();

        showDialog();
        worker.Join(5000);

        if (!saved)
        {
            using var bmp = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
            bmp.Save(path, ImageFormat.Png);
        }

        Application.DoEvents();
        Thread.Sleep(200);
    }

    private static ComboBox? FindCombo(Control root) =>
        Enumerate(root).OfType<ComboBox>().FirstOrDefault();

    private static Button? FindButton(Control root, string text) =>
        Enumerate(root).OfType<Button>().FirstOrDefault(b => b.Text == text);

    private static IEnumerable<Control> Enumerate(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (var nested in Enumerate(child))
                yield return nested;
        }
    }
}
