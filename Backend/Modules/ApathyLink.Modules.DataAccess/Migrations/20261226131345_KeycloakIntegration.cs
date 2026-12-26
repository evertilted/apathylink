using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApathyLink.Modules.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261226131345_KeycloakIntegration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Name",
            table: "Users");

        migrationBuilder.RenameColumn(
            name: "ID",
            table: "Users",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "PasswordHash",
            table: "Users",
            newName: "Login");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Id",
            table: "Users",
            newName: "ID");

        migrationBuilder.RenameColumn(
            name: "Login",
            table: "Users",
            newName: "PasswordHash");

        migrationBuilder.AddColumn<string>(
            name: "Name",
            table: "Users",
            type: "text",
            nullable: true);
    }
}
