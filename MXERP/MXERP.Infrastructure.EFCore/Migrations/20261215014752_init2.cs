using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261215014752_init2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        //migrationBuilder.DropColumn(
        //    name: "SalesSkuId",
        //    table: "BulkOrderItemRange");

        migrationBuilder.RenameColumn(name: "Disabled", table: "Spu", newName: "IsDisabled");

        migrationBuilder.RenameColumn(name: "Disabled", table: "Sku", newName: "IsDisabled");

        //migrationBuilder.AlterColumn<string>(
        //    name: "Applicant",
        //    table: "SemiProductRequisition",
        //    type: "nvarchar(50)",
        //    maxLength: 50,
        //    nullable: false,
        //    oldClrType: typeof(string),
        //    oldType: "nvarchar(40)",
        //    oldMaxLength: 40);

        //migrationBuilder.AlterColumn<string>(
        //    name: "Salesperson",
        //    table: "SalesForecast",
        //    type: "nvarchar(50)",
        //    maxLength: 50,
        //    nullable: false,
        //    oldClrType: typeof(string),
        //    oldType: "nvarchar(40)",
        //    oldMaxLength: 40);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(name: "IsDisabled", table: "Spu", newName: "Disabled");

        migrationBuilder.RenameColumn(name: "IsDisabled", table: "Sku", newName: "Disabled");

        //migrationBuilder.AlterColumn<string>(
        //    name: "Applicant",
        //    table: "SemiProductRequisition",
        //    type: "nvarchar(40)",
        //    maxLength: 40,
        //    nullable: false,
        //    oldClrType: typeof(string),
        //    oldType: "nvarchar(50)",
        //    oldMaxLength: 50);

        //migrationBuilder.AlterColumn<string>(
        //    name: "Salesperson",
        //    table: "SalesForecast",
        //    type: "nvarchar(40)",
        //    maxLength: 40,
        //    nullable: false,
        //    oldClrType: typeof(string),
        //    oldType: "nvarchar(50)",
        //    oldMaxLength: 50);

        //migrationBuilder.AddColumn<long>(
        //    name: "SalesSkuId",
        //    table: "BulkOrderItemRange",
        //    type: "bigint",
        //    nullable: false,
        //    defaultValue: 0L);
    }
}
