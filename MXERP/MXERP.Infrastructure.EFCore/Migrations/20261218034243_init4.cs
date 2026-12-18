using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261218034243_init4 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ApplicationDepartment", table: "EndProductRequisition");

        migrationBuilder.RenameColumn(
            name: "Description",
            table: "EndProductRequisitionItem",
            newName: "SpuDescription"
        );

        migrationBuilder.AddColumn<long>(
            name: "ApplicantId",
            table: "SemiProductRequisition",
            type: "bigint",
            nullable: false,
            defaultValue: 0L
        );

        migrationBuilder.AddColumn<double>(
            name: "TotalQty",
            table: "SalesForecast",
            type: "float",
            nullable: false,
            defaultValue: 0.0
        );

        migrationBuilder.AlterColumn<string>(
            name: "Package",
            table: "EndProductRequisition",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100
        );

        migrationBuilder.AlterColumn<string>(
            name: "Engraving",
            table: "EndProductRequisition",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100
        );

        migrationBuilder.AlterColumn<string>(
            name: "ApplicationReason",
            table: "EndProductRequisition",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(1000)",
            oldMaxLength: 1000
        );

        migrationBuilder.AddColumn<long>(
            name: "DepartmentId",
            table: "EndProductRequisition",
            type: "bigint",
            nullable: false,
            defaultValue: 0L
        );

        migrationBuilder.AddColumn<double>(
            name: "TotalQty",
            table: "EndProductRequisition",
            type: "float",
            nullable: false,
            defaultValue: 0.0
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ApplicantId", table: "SemiProductRequisition");

        migrationBuilder.DropColumn(name: "TotalQty", table: "SalesForecast");

        migrationBuilder.DropColumn(name: "DepartmentId", table: "EndProductRequisition");

        migrationBuilder.DropColumn(name: "TotalQty", table: "EndProductRequisition");

        migrationBuilder.RenameColumn(
            name: "SpuDescription",
            table: "EndProductRequisitionItem",
            newName: "Description"
        );

        migrationBuilder.AlterColumn<string>(
            name: "Package",
            table: "EndProductRequisition",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50
        );

        migrationBuilder.AlterColumn<string>(
            name: "Engraving",
            table: "EndProductRequisition",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50
        );

        migrationBuilder.AlterColumn<string>(
            name: "ApplicationReason",
            table: "EndProductRequisition",
            type: "nvarchar(1000)",
            maxLength: 1000,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500
        );

        migrationBuilder.AddColumn<string>(
            name: "ApplicationDepartment",
            table: "EndProductRequisition",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: ""
        );
    }
}
