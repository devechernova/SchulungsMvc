using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SchulungsMvc.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kostentraeger",
                columns: table => new
                {
                    KostentraegerNr = table.Column<int>(type: "INTEGER", nullable: false),
                    Bezeichnung = table.Column<string>(type: "TEXT", nullable: false),
                    Ansprechpartner = table.Column<string>(type: "TEXT", nullable: true),
                    Telefon = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kostentraeger", x => x.KostentraegerNr);
                });

            migrationBuilder.CreateTable(
                name: "Umschulungen",
                columns: table => new
                {
                    KursNr = table.Column<string>(type: "TEXT", nullable: false),
                    Fachrichtung = table.Column<string>(type: "TEXT", nullable: false),
                    Beginn = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Ende = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Raum = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Umschulungen", x => x.KursNr);
                });

            migrationBuilder.CreateTable(
                name: "Teilnehmer",
                columns: table => new
                {
                    TeilnehmerNr = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Vorname = table.Column<string>(type: "TEXT", nullable: false),
                    Nachname = table.Column<string>(type: "TEXT", nullable: false),
                    Geburtsdatum = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    KursNr = table.Column<string>(type: "TEXT", nullable: false),
                    KostentraegerNr = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teilnehmer", x => x.TeilnehmerNr);
                    table.ForeignKey(
                        name: "FK_Teilnehmer_Kostentraeger_KostentraegerNr",
                        column: x => x.KostentraegerNr,
                        principalTable: "Kostentraeger",
                        principalColumn: "KostentraegerNr",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Teilnehmer_Umschulungen_KursNr",
                        column: x => x.KursNr,
                        principalTable: "Umschulungen",
                        principalColumn: "KursNr",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kostentraeger",
                columns: new[] { "KostentraegerNr", "Ansprechpartner", "Bezeichnung", "Telefon" },
                values: new object[,]
                {
                    { 1, "Frau Muster", "Beispiel-Kostenträger A", "0000 000" },
                    { 2, "Herr Beispiel", "Beispiel-Kostenträger B", "0000 111" }
                });

            migrationBuilder.InsertData(
                table: "Umschulungen",
                columns: new[] { "KursNr", "Beginn", "Ende", "Fachrichtung", "Raum" },
                values: new object[,]
                {
                    { "AE26-01", new DateOnly(2026, 3, 2), new DateOnly(2027, 2, 26), "Anwendungsentwicklung", "Raum 1" },
                    { "SI26-01", new DateOnly(2026, 9, 1), new DateOnly(2027, 8, 31), "Systemintegration", "Raum 2" }
                });

            migrationBuilder.InsertData(
                table: "Teilnehmer",
                columns: new[] { "TeilnehmerNr", "Email", "Geburtsdatum", "KostentraegerNr", "KursNr", "Nachname", "Status", "Vorname" },
                values: new object[,]
                {
                    { 1, "max@example.de", new DateOnly(2000, 5, 14), 1, "AE26-01", "Mustermann", "Aktiv", "Max" },
                    { 2, "lena@example.de", new DateOnly(1998, 11, 3), 2, "AE26-01", "Beispiel", "Praktikum", "Lena" },
                    { 3, "ben@example.de", new DateOnly(2002, 1, 20), 1, "SI26-01", "Testfall", "Abgebrochen", "Ben" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Teilnehmer_KostentraegerNr",
                table: "Teilnehmer",
                column: "KostentraegerNr");

            migrationBuilder.CreateIndex(
                name: "IX_Teilnehmer_KursNr",
                table: "Teilnehmer",
                column: "KursNr");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Teilnehmer");

            migrationBuilder.DropTable(
                name: "Kostentraeger");

            migrationBuilder.DropTable(
                name: "Umschulungen");
        }
    }
}
