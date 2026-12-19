using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketsMVC.Migrations;

/// <inheritdoc />
public partial class _20261219123551_MigracionTickets : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Tickets",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Titulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Prioridad = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tickets", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Tickets");
    }
}
