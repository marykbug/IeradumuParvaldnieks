using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IeradumuParvaldnieksInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PievienotaLietotajuAutentifikacija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Lietotaji",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Lietotajvards = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ParolesHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Izveidots = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lietotaji", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lietotaji_Lietotajvards",
                table: "Lietotaji",
                column: "Lietotajvards",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Lietotaji");
        }
    }
}
