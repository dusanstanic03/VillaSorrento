using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VillaSorrento.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "app_user",
                columns: table => new
                {
                    IdUser = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Uloga = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    BrojIsprave = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BrojTelefona = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_app_user", x => x.IdUser);
                });

            migrationBuilder.CreateTable(
                name: "Gosti",
                columns: table => new
                {
                    IdGost = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ime = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BrojIsprave = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BrojTelefona = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gosti", x => x.IdGost);
                });

            migrationBuilder.CreateTable(
                name: "TipoviSoba",
                columns: table => new
                {
                    IdTipSobe = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Kapacitet = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoviSoba", x => x.IdTipSobe);
                });

            migrationBuilder.CreateTable(
                name: "Usluge",
                columns: table => new
                {
                    IdUsluga = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Cena = table.Column<double>(type: "float", nullable: false),
                    Aktivna = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usluge", x => x.IdUsluga);
                });

            migrationBuilder.CreateTable(
                name: "Rezervacije",
                columns: table => new
                {
                    IdRezervacija = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Iznos = table.Column<double>(type: "float", nullable: false),
                    DatumKreiranja = table.Column<DateOnly>(type: "date", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervacije", x => x.IdRezervacija);
                    table.ForeignKey(
                        name: "FK_Rezervacije_app_user_UserId",
                        column: x => x.UserId,
                        principalTable: "app_user",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sobe",
                columns: table => new
                {
                    IdSoba = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Opis = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Cena = table.Column<double>(type: "float", nullable: false),
                    JedinicaMere = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Dostupna = table.Column<bool>(type: "bit", nullable: false),
                    SlikaUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TipSobeId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sobe", x => x.IdSoba);
                    table.ForeignKey(
                        name: "FK_Sobe_TipoviSoba_TipSobeId",
                        column: x => x.TipSobeId,
                        principalTable: "TipoviSoba",
                        principalColumn: "IdTipSobe",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Placanja",
                columns: table => new
                {
                    IdPlacanje = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NacinPlacanja = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Iznos = table.Column<double>(type: "float", nullable: false),
                    DatumPlacanja = table.Column<DateOnly>(type: "date", nullable: false),
                    RezervacijaId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Placanja", x => x.IdPlacanje);
                    table.ForeignKey(
                        name: "FK_Placanja_Rezervacije_RezervacijaId",
                        column: x => x.RezervacijaId,
                        principalTable: "Rezervacije",
                        principalColumn: "IdRezervacija",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StavkeRezervacije",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rb = table.Column<int>(type: "int", nullable: false),
                    DatumOd = table.Column<DateOnly>(type: "date", nullable: false),
                    DatumDo = table.Column<DateOnly>(type: "date", nullable: false),
                    Iznos = table.Column<double>(type: "float", nullable: false),
                    RezervacijaId = table.Column<long>(type: "bigint", nullable: false),
                    SobaId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StavkeRezervacije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StavkeRezervacije_Rezervacije_RezervacijaId",
                        column: x => x.RezervacijaId,
                        principalTable: "Rezervacije",
                        principalColumn: "IdRezervacija",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StavkeRezervacije_Sobe_SobaId",
                        column: x => x.SobaId,
                        principalTable: "Sobe",
                        principalColumn: "IdSoba",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "stavka_rezervacije_gost",
                columns: table => new
                {
                    GostiIdGost = table.Column<long>(type: "bigint", nullable: false),
                    StavkeRezervacijeId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stavka_rezervacije_gost", x => new { x.GostiIdGost, x.StavkeRezervacijeId });
                    table.ForeignKey(
                        name: "FK_stavka_rezervacije_gost_Gosti_GostiIdGost",
                        column: x => x.GostiIdGost,
                        principalTable: "Gosti",
                        principalColumn: "IdGost",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_stavka_rezervacije_gost_StavkeRezervacije_StavkeRezervacijeId",
                        column: x => x.StavkeRezervacijeId,
                        principalTable: "StavkeRezervacije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "stavka_rezervacije_usluga",
                columns: table => new
                {
                    StavkeRezervacijeId = table.Column<long>(type: "bigint", nullable: false),
                    UslugeIdUsluga = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stavka_rezervacije_usluga", x => new { x.StavkeRezervacijeId, x.UslugeIdUsluga });
                    table.ForeignKey(
                        name: "FK_stavka_rezervacije_usluga_StavkeRezervacije_StavkeRezervacijeId",
                        column: x => x.StavkeRezervacijeId,
                        principalTable: "StavkeRezervacije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_stavka_rezervacije_usluga_Usluge_UslugeIdUsluga",
                        column: x => x.UslugeIdUsluga,
                        principalTable: "Usluge",
                        principalColumn: "IdUsluga",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_app_user_Username",
                table: "app_user",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gosti_BrojIsprave",
                table: "Gosti",
                column: "BrojIsprave",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Placanja_RezervacijaId",
                table: "Placanja",
                column: "RezervacijaId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_UserId",
                table: "Rezervacije",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Sobe_TipSobeId",
                table: "Sobe",
                column: "TipSobeId");

            migrationBuilder.CreateIndex(
                name: "IX_stavka_rezervacije_gost_StavkeRezervacijeId",
                table: "stavka_rezervacije_gost",
                column: "StavkeRezervacijeId");

            migrationBuilder.CreateIndex(
                name: "IX_stavka_rezervacije_usluga_UslugeIdUsluga",
                table: "stavka_rezervacije_usluga",
                column: "UslugeIdUsluga");

            migrationBuilder.CreateIndex(
                name: "IX_StavkeRezervacije_RezervacijaId",
                table: "StavkeRezervacije",
                column: "RezervacijaId");

            migrationBuilder.CreateIndex(
                name: "IX_StavkeRezervacije_SobaId",
                table: "StavkeRezervacije",
                column: "SobaId");

            migrationBuilder.CreateIndex(
                name: "IX_TipoviSoba_Naziv",
                table: "TipoviSoba",
                column: "Naziv",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usluge_Naziv",
                table: "Usluge",
                column: "Naziv",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Placanja");

            migrationBuilder.DropTable(
                name: "stavka_rezervacije_gost");

            migrationBuilder.DropTable(
                name: "stavka_rezervacije_usluga");

            migrationBuilder.DropTable(
                name: "Gosti");

            migrationBuilder.DropTable(
                name: "StavkeRezervacije");

            migrationBuilder.DropTable(
                name: "Usluge");

            migrationBuilder.DropTable(
                name: "Rezervacije");

            migrationBuilder.DropTable(
                name: "Sobe");

            migrationBuilder.DropTable(
                name: "app_user");

            migrationBuilder.DropTable(
                name: "TipoviSoba");
        }
    }
}
