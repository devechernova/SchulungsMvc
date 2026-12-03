
namespace SchulungsMvc.Models;

public enum TeilnehmerStatus { Aktiv, Praktikum, Abgeschlossen, Abgebrochen }
public enum Fachrichtung { Anwendungsentwicklung, Systemintegration }

public class Teilnehmer
{
    public int TeilnehmerNr { get; set; }
    public string Vorname { get; set; } = "";
    public string Nachname { get; set; } = "";
    public DateOnly Geburtsdatum { get; set; }
    public string Email { get; set; } = "";
    public TeilnehmerStatus Status { get; set; }
    public string KursNr { get; set; } = "";
    public Umschulung? Umschulung { get; set; }
    public int KostentraegerNr { get; set; }
    public Kostentraeger? Kostentraeger { get; set; }
}

public class Umschulung
{
    public string KursNr { get; set; } = "";
    public Fachrichtung Fachrichtung { get; set; }
    public DateOnly Beginn { get; set; }
    public DateOnly Ende { get; set; }
    public string? Raum { get; set; }
}

public class Kostentraeger
{
    public int KostentraegerNr { get; set; }
    public string Bezeichnung { get; set; } = "";
    public string? Ansprechpartner { get; set; }
    public string? Telefon { get; set; }
}
