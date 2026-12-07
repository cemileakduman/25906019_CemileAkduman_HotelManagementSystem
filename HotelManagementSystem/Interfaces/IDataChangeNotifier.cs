namespace HotelManagementSystem.Interfaces;

/// <summary>
/// Veri değişim bildirimi. Kaynak HotelStore olsa da üst katman somut store'a bağlanmaz (DIP).
/// </summary>
public interface IDataChangeNotifier
{
    event EventHandler? DataChanged;
}
