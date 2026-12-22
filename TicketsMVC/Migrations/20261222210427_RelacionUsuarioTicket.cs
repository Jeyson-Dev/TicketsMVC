using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketsMVC.Migrations;

/// <inheritdoc />
public partial class _20261222210427_RelacionUsuarioTicket : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "UsuarioId",
            table: "Tickets",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "UsuarioId",
            table: "Tickets");
    }
}
