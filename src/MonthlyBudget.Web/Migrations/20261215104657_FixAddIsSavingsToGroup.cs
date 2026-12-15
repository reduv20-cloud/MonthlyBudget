using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonthlyBudget.Web.Migrations;

/// <inheritdoc />
public partial class _20261215104657_FixAddIsSavingsToGroup : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "IsSaving",
            table: "Groups",
            newName: "IsSavings");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "IsSavings",
            table: "Groups",
            newName: "IsSaving");
    }
}
