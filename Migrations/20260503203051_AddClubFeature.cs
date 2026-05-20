using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClubAdmin.Migrations
{
    /// <inheritdoc />
    public partial class AddClubFeature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClubId",
                table: "Ressources",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClubId",
                table: "Paiements",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Clubs",
                columns: table => new
                {
                    ClubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Couleur = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clubs", x => x.ClubId);
                });

            migrationBuilder.CreateTable(
                name: "MembreClubs",
                columns: table => new
                {
                    MembreClubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MembreId = table.Column<int>(type: "int", nullable: false),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    DateAdhesion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembreClubs", x => x.MembreClubId);
                    table.ForeignKey(
                        name: "FK_MembreClubs_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "ClubId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MembreClubs_Membres_MembreId",
                        column: x => x.MembreId,
                        principalTable: "Membres",
                        principalColumn: "MembreId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Clubs",
                columns: new[] { "ClubId", "Actif", "Couleur", "Description", "Nom" },
                values: new object[,]
                {
                    { 1, true, "#185FA5", "Robotique et automatisation", "Club Robotique" },
                    { 2, true, "#854F0B", "Musique et arts sonores", "Club Musique" },
                    { 3, true, "#534AB7", "Intelligence artificielle", "Club AI" },
                    { 4, true, "#0F6E56", "Marketing et communication", "Club Marketing" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ressources_ClubId",
                table: "Ressources",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_ClubId",
                table: "Paiements",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_MembreClubs_ClubId",
                table: "MembreClubs",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_MembreClubs_MembreId_ClubId",
                table: "MembreClubs",
                columns: new[] { "MembreId", "ClubId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Paiements_Clubs_ClubId",
                table: "Paiements",
                column: "ClubId",
                principalTable: "Clubs",
                principalColumn: "ClubId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Ressources_Clubs_ClubId",
                table: "Ressources",
                column: "ClubId",
                principalTable: "Clubs",
                principalColumn: "ClubId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Paiements_Clubs_ClubId",
                table: "Paiements");

            migrationBuilder.DropForeignKey(
                name: "FK_Ressources_Clubs_ClubId",
                table: "Ressources");

            migrationBuilder.DropTable(
                name: "MembreClubs");

            migrationBuilder.DropTable(
                name: "Clubs");

            migrationBuilder.DropIndex(
                name: "IX_Ressources_ClubId",
                table: "Ressources");

            migrationBuilder.DropIndex(
                name: "IX_Paiements_ClubId",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "ClubId",
                table: "Ressources");

            migrationBuilder.DropColumn(
                name: "ClubId",
                table: "Paiements");
        }
    }
}
