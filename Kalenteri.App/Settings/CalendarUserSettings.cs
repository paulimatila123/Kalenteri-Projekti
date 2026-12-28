namespace Kalenteri.App.Settings;

public sealed class CalendarUserSettings
{
    // Null tarkoittaa, ettei käyttäjä ole vielä tallentanut valintojaan.
    // Tyhjä lista tarkoittaa, että kaikki resurssit ovat pois valittuina.
    public List<string>? SelectedResourceIds { get; set; }

    // Normaali näkymä on oletusarvo.
    public bool FitCalendarToView { get; set; }
}