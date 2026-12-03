
using Microsoft.EntityFrameworkCore;
using SchulungsMvc.Models;

namespace SchulungsMvc.Data;

public class SchulungsContext(DbContextOptions<SchulungsContext> options) : DbContext(options)
{
    public DbSet<Teilnehmer> Teilnehmer => Set<Teilnehmer>();
    public DbSet<Umschulung> Umschulungen => Set<Umschulung>();
    public DbSet<Kostentraeger> Kostentraeger => Set<Kostentraeger>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Schlüssel
        mb.Entity<Umschulung>().HasKey(u => u.KursNr);
        mb.Entity<Kostentraeger>().HasKey(k => k.KostentraegerNr);
        mb.Entity<Kostentraeger>().Property(k => k.KostentraegerNr).ValueGeneratedNever();
        mb.Entity<Teilnehmer>().HasKey(t => t.TeilnehmerNr);

        // Fremdschlüssel
        mb.Entity<Teilnehmer>()
          .HasOne(t => t.Umschulung).WithMany().HasForeignKey(t => t.KursNr);
        mb.Entity<Teilnehmer>()
          .HasOne(t => t.Kostentraeger).WithMany().HasForeignKey(t => t.KostentraegerNr);

        // Enums als Text speichern
        mb.Entity<Teilnehmer>().Property(t => t.Status).HasConversion<string>();
        mb.Entity<Umschulung>().Property(u => u.Fachrichtung).HasConversion<string>();

        // Beispieldaten
        mb.Entity<Umschulung>().HasData(
            new Umschulung
            {
                KursNr = "AE26-01",
                Fachrichtung = Fachrichtung.Anwendungsentwicklung,
                Beginn = new DateOnly(2026, 3, 2),
                Ende = new DateOnly(2027, 2, 26),
                Raum = "Raum 1"
            },
            new Umschulung
            {
                KursNr = "SI26-01",
                Fachrichtung = Fachrichtung.Systemintegration,
                Beginn = new DateOnly(2026, 9, 1),
                Ende = new DateOnly(2027, 8, 31),
                Raum = "Raum 2"
            });

        mb.Entity<Kostentraeger>().HasData(
            new Kostentraeger
            {
                KostentraegerNr = 1,
                Bezeichnung = "Beispiel-Kostenträger A",
                Ansprechpartner = "Frau Muster",
                Telefon = "0000 000"
            },
            new Kostentraeger
            {
                KostentraegerNr = 2,
                Bezeichnung = "Beispiel-Kostenträger B",
                Ansprechpartner = "Herr Beispiel",
                Telefon = "0000 111"
            });

        mb.Entity<Teilnehmer>().HasData(
            new Teilnehmer
            {
                TeilnehmerNr = 1,
                Vorname = "Max",
                Nachname = "Mustermann",
                Geburtsdatum = new DateOnly(2000, 5, 14),
                Email = "max@example.de",
                Status = TeilnehmerStatus.Aktiv,
                KursNr = "AE26-01",
                KostentraegerNr = 1
            },
            new Teilnehmer
            {
                TeilnehmerNr = 2,
                Vorname = "Lena",
                Nachname = "Beispiel",
                Geburtsdatum = new DateOnly(1998, 11, 3),
                Email = "lena@example.de",
                Status = TeilnehmerStatus.Praktikum,
                KursNr = "AE26-01",
                KostentraegerNr = 2
            },
            new Teilnehmer
            {
                TeilnehmerNr = 3,
                Vorname = "Ben",
                Nachname = "Testfall",
                Geburtsdatum = new DateOnly(2002, 1, 20),
                Email = "ben@example.de",
                Status = TeilnehmerStatus.Abgebrochen,
                KursNr = "SI26-01",
                KostentraegerNr = 1
            });
    }
}
