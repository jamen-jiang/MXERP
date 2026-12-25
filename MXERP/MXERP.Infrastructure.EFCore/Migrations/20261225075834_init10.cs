using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261225075834_init10 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "OtherAttributes",
            table: "Sku",
            newName: "Attributes");

        migrationBuilder.RenameColumn(
            name: "OtherAttributes",
            table: "SalesSku",
            newName: "Attributes");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Attributes",
            table: "Sku",
            newName: "OtherAttributes");

        migrationBuilder.RenameColumn(
            name: "Attributes",
            table: "SalesSku",
            newName: "OtherAttributes");
    }
}
