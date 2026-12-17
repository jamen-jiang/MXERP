using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261217152732_EndProductRequisitionDepartmentId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ApplicationDepartment",
            table: "EndProductRequisition");

        migrationBuilder.AddColumn<double>(
            name: "TotalQty",
            table: "SalesForecast",
            type: "float",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<long>(
            name: "DepartmentId",
            table: "EndProductRequisition",
            type: "bigint",
            nullable: false,
            defaultValue: 0L);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "TotalQty",
            table: "SalesForecast");

        migrationBuilder.DropColumn(
            name: "DepartmentId",
            table: "EndProductRequisition");

        migrationBuilder.AddColumn<string>(
            name: "ApplicationDepartment",
            table: "EndProductRequisition",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "");
    }
}
