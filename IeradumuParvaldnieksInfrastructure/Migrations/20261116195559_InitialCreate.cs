using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IeradumuParvaldnieksInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ieradumi",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LietotajsID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nosaukums = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apraksts = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Atkartosana = table.Column<int>(type: "int", nullable: false),
                    Izveidots = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Labots = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ieradumi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IeradumaIzpildes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IeradumsID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Datums = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IeradumaIzpildes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IeradumaIzpildes_Ieradumi_IeradumsID",
                        column: x => x.IeradumsID,
                        principalTable: "Ieradumi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IeradumaNedelasDienas",
                columns: table => new
                {
                    IeradumsID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Diena = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IeradumaNedelasDienas", x => new { x.IeradumsID, x.Diena });
                    table.ForeignKey(
                        name: "FK_IeradumaNedelasDienas_Ieradumi_IeradumsID",
                        column: x => x.IeradumsID,
                        principalTable: "Ieradumi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IeradumaIzpildes_IeradumsID_Datums",
                table: "IeradumaIzpildes",
                columns: new[] { "IeradumsID", "Datums" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IeradumaIzpildes");

            migrationBuilder.DropTable(
                name: "IeradumaNedelasDienas");

            migrationBuilder.DropTable(
                name: "Ieradumi");
        }
    }
}
