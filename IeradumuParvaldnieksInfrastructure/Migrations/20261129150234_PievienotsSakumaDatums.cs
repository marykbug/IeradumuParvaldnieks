using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IeradumuParvaldnieksInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PievienotsSakumaDatums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Vispirms pievieno sākuma datumu kā neobligātu lauku.
            migrationBuilder.AddColumn<DateOnly>(
                name: "SakumaDatums",
                table: "Ieradumi",
                type: "date",
                nullable: true);

            // Esošajiem ieradumiem izmanto izveidošanas datumu.
            migrationBuilder.Sql(
                """
        UPDATE Ieradumi
        SET SakumaDatums = CAST(Izveidots AS date)
        WHERE SakumaDatums IS NULL
        """
            );

            // Pēc datu aizpildīšanas lauks kļūst obligāts.
            migrationBuilder.AlterColumn<DateOnly>(
                name: "SakumaDatums",
                table: "Ieradumi",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SakumaDatums",
                table: "Ieradumi");
        }
    }
}
