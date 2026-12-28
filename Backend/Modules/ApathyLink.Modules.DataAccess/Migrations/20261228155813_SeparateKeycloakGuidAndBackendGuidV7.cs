using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApathyLink.Modules.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261228155813_SeparateKeycloakGuidAndBackendGuidV7 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "KeycloakId",
            table: "Users",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_Users_KeycloakId",
            table: "Users",
            column: "KeycloakId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Users_KeycloakId",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "KeycloakId",
            table: "Users");
    }
}
