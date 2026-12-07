namespace HotelManagementSystem.Forms;

/// <summary>
/// Geçici dashboard. Gerçek metrikler Adım 5'te eklenecek; burada sabit sayı yok.
/// </summary>
public class DashboardPlaceholderControl : UserControl
{
    public DashboardPlaceholderControl()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(24);

        var title = new Label
        {
            Text = "Dashboard",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 24)
        };

        var info = new Label
        {
            Text = "Özet metrikler Adım 5'te HotelStore koleksiyonlarından hesaplanarak burada gösterilecek.",
            Font = new Font("Segoe UI", 10f),
            AutoSize = true,
            MaximumSize = new Size(700, 0),
            Location = new Point(24, 70)
        };

        Controls.Add(title);
        Controls.Add(info);
    }
}
