using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261225045001_init8 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Attribute_ProductType",
            table: "Attribute");

        migrationBuilder.DropIndex(
            name: "UX_Attribute_ProductType_Scope_Code",
            table: "Attribute");

        migrationBuilder.DropColumn(
            name: "IsKey",
            table: "Attribute");

        migrationBuilder.DropColumn(
            name: "ProductType",
            table: "Attribute");

        migrationBuilder.RenameColumn(
            name: "Scope",
            table: "Attribute",
            newName: "EntityType");

        migrationBuilder.RenameIndex(
            name: "IX_Attribute_Scope",
            table: "Attribute",
            newName: "IX_Attribute_EntityType");

        migrationBuilder.CreateIndex(
            name: "UX_Attribute_EntityType_Code",
            table: "Attribute",
            columns: new[] { "EntityType", "Code" },
            unique: true,
            filter: "[IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "UX_Attribute_EntityType_Code",
            table: "Attribute");

        migrationBuilder.RenameColumn(
            name: "EntityType",
            table: "Attribute",
            newName: "Scope");

        migrationBuilder.RenameIndex(
            name: "IX_Attribute_EntityType",
            table: "Attribute",
            newName: "IX_Attribute_Scope");

        migrationBuilder.AddColumn<bool>(
            name: "IsKey",
            table: "Attribute",
            type: "bit",
            nullable: false,
            defaultValue: false);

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
            name: "UX_Attribute_ProductType_Scope_Code",
            table: "Attribute",
            columns: new[] { "ProductType", "Scope", "Code" },
            unique: true,
            filter: "[IsDeleted] = 0");
    }
}
