
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchulungsMvc.Models;

namespace SchulungsMvc.ViewModels;

// Das ViewModel beschreibt genau das Formular: Eingabefelder, Prüfregeln und Auswahllisten.
// Die Datenbank-Entität (Teilnehmer) bleibt davon unberührt.
public class TeilnehmerFormViewModel : IValidatableObject
{
    public int TeilnehmerNr { get; set; }

    [Required(ErrorMessage = "Bitte den Vornamen eingeben.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Der Vorname muss 2 bis 50 Zeichen lang sein.")]
    [Display(Name = "Vorname")]
    public string Vorname { get; set; } = "";

    [Required(ErrorMessage = "Bitte den Nachnamen eingeben.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Der Nachname muss 2 bis 50 Zeichen lang sein.")]
    [Display(Name = "Nachname")]
    public string Nachname { get; set; } = "";

    [Required(ErrorMessage = "Bitte das Geburtsdatum eingeben.")]
    [DataType(DataType.Date)]
    [Display(Name = "Geburtsdatum")]
    public DateOnly? Geburtsdatum { get; set; }

    [Required(ErrorMessage = "Bitte eine E-Mail-Adresse eingeben.")]
    [EmailAddress(ErrorMessage = "Das ist keine gültige E-Mail-Adresse.")]
    [StringLength(120)]
    [Display(Name = "E-Mail")]
    public string Email { get; set; } = "";

    [Display(Name = "Status")]
    public TeilnehmerStatus Status { get; set; }

    [Required(ErrorMessage = "Bitte eine Umschulung wählen.")]
    [Display(Name = "Umschulung")]
    public string KursNr { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Bitte einen Kostenträger wählen.")]
    [Display(Name = "Kostenträger")]
    public int KostentraegerNr { get; set; }

    // Auswahllisten für die Dropdowns. Sie werden im Controller gefüllt,
    // auch dann, wenn das Formular mit Fehlern erneut angezeigt wird.
    public List<SelectListItem> Kurse { get; set; } = [];
    public List<SelectListItem> Traeger { get; set; } = [];

    // Regel, die mehrere Felder oder Bedingungen betrifft (wie IValidatableObject in der API-Aufgabe)
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Geburtsdatum is { } datum && datum > DateOnly.FromDateTime(DateTime.Today.AddYears(-16)))
        {
            yield return new ValidationResult(
                "Teilnehmer muss mindestens 16 Jahre alt sein.",
                [nameof(Geburtsdatum)]);
        }
    }
}

