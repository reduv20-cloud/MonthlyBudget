using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonthlyBudget.Web.Migrations;

/// <inheritdoc />
public partial class _20261215103632_AddIsSavingsToGroup : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsSaving",
            table: "Groups",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.UpdateData(
            table: "Groups",
            keyColumn: "Id",
            keyValue: 1,
            column: "IsSaving",
            value: false);

        migrationBuilder.UpdateData(
            table: "Groups",
            keyColumn: "Id",
            keyValue: 2,
            column: "IsSaving",
            value: false);

        migrationBuilder.UpdateData(
            table: "Groups",
            keyColumn: "Id",
            keyValue: 3,
            column: "IsSaving",
            value: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsSaving",
            table: "Groups");
    }
}
