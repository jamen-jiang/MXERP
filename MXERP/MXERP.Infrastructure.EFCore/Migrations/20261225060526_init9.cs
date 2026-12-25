using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261225060526_init9 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "UX_Attribute_EntityType_Code",
            table: "Attribute");

        migrationBuilder.AddColumn<string>(
            name: "ProductType",
            table: "Attribute",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateIndex(
            name: "IX_Attribute_ProductType",
            table: "Attribute",
            column: "ProductType");

        migrationBuilder.CreateIndex(
            name: "UX_Attribute_ProductType_EntityType_Code",
            table: "Attribute",
            columns: new[] { "ProductType", "EntityType", "Code" },
            unique: true,
            filter: "[IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Attribute_ProductType",
            table: "Attribute");

        migrationBuilder.DropIndex(
            name: "UX_Attribute_ProductType_EntityType_Code",
            table: "Attribute");

        migrationBuilder.DropColumn(
            name: "ProductType",
            table: "Attribute");

        migrationBuilder.CreateIndex(
            name: "UX_Attribute_EntityType_Code",
            table: "Attribute",
            columns: new[] { "EntityType", "Code" },
            unique: true,
            filter: "[IsDeleted] = 0");
    }
}
