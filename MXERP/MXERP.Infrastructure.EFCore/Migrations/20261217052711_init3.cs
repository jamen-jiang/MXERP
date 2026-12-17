using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261217052711_init3 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Base", table: "SemiProductRequisitionItem");

        migrationBuilder.DropColumn(name: "Diameter", table: "SemiProductRequisitionItem");

        migrationBuilder.DropColumn(name: "Price", table: "SemiProductRequisitionItem");

        migrationBuilder.DropColumn(name: "RequisitionNumber", table: "SemiProductRequisitionItem");

        migrationBuilder.DropColumn(name: "SupplierId", table: "SemiProductRequisitionItem");

        migrationBuilder.DropColumn(name: "ApplicationRegion", table: "SemiProductRequisition");

        migrationBuilder.DropColumn(name: "Salesperson", table: "SalesForecast");

        migrationBuilder.DropColumn(name: "Applicant", table: "EndProductRequisition");

        migrationBuilder.RenameColumn(
            name: "SpuCode",
            table: "SemiProductRequisitionItem",
            newName: "SalesCode"
        );

        migrationBuilder.RenameColumn(
            name: "Forecast",
            table: "SemiProductRequisitionItem",
            newName: "Qty"
        );

        migrationBuilder.RenameColumn(
            name: "RequestDeliveryDate",
            table: "SemiProductRequisition",
            newName: "DeliveryTime"
        );

        migrationBuilder.RenameColumn(
            name: "LaunchDate",
            table: "SalesForecast",
            newName: "LaunchTime"
        );

        migrationBuilder.RenameIndex(
            name: "IX_SalesForecast_LaunchDate",
            table: "SalesForecast",
            newName: "IX_SalesForecast_LaunchTime"
        );

        migrationBuilder.RenameColumn(
            name: "RequestDeliveryDate",
            table: "EndProductRequisition",
            newName: "LaunchTime"
        );

        migrationBuilder.RenameColumn(
            name: "LaunchDate",
            table: "EndProductRequisition",
            newName: "DeliveryTime"
        );

        migrationBuilder.AddColumn<double>(
            name: "ForecastQty",
            table: "SemiProductRequisitionItem",
            type: "float",
            nullable: false,
            defaultValue: 0.0
        );

        migrationBuilder.AlterColumn<string>(
            name: "Applicant",
            table: "SemiProductRequisition",
            type: "nvarchar(40)",
            maxLength: 40,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50
        );

        migrationBuilder.AddColumn<long>(
            name: "ApplicationDepartmentId",
            table: "SemiProductRequisition",
            type: "bigint",
            nullable: false,
            defaultValue: 0L
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "ApplicationTime",
            table: "SemiProductRequisition",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );

        migrationBuilder.AddColumn<double>(
            name: "ForecastQty",
            table: "SemiProductRequisition",
            type: "float",
            nullable: false,
            defaultValue: 0.0
        );

        migrationBuilder.AddColumn<double>(
            name: "Qty",
            table: "SemiProductRequisition",
            type: "float",
            nullable: false,
            defaultValue: 0.0
        );

        migrationBuilder.AddColumn<string>(
            name: "SalesForecastNumber",
            table: "SemiProductRequisition",
            type: "nvarchar(30)",
            maxLength: 30,
            nullable: true
        );

        migrationBuilder.AddColumn<long>(
            name: "DepartmentId",
            table: "SalesForecast",
            type: "bigint",
            nullable: false,
            defaultValue: 0L
        );

        migrationBuilder.CreateTable(
            name: "SemiProductRequisitionItemSku",
            columns: table => new
            {
                Id = table
                    .Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SemiProductRequisitionItemId = table.Column<long>(type: "bigint", nullable: false),
                SpuCode = table.Column<string>(
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false
                ),
                SpuDescription = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                SupplierId = table.Column<long>(type: "bigint", nullable: false),
                SpecAttributes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Qty = table.Column<double>(type: "float", nullable: false),
                Price = table.Column<decimal>(
                    type: "decimal(18,2)",
                    precision: 18,
                    scale: 2,
                    nullable: false
                ),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SemiProductRequisitionItemSku", x => x.Id);
                table.ForeignKey(
                    name: "FK_SemiProductRequisitionItemSku_SemiProductRequisitionItem_SemiProductRequisitionItemId",
                    column: x => x.SemiProductRequisitionItemId,
                    principalTable: "SemiProductRequisitionItem",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisitionItem_SalesCode",
            table: "SemiProductRequisitionItem",
            column: "SalesCode"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisitionItemSku_IsDeleted",
            table: "SemiProductRequisitionItemSku",
            column: "IsDeleted"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisitionItemSku_SemiProductRequisitionItemId",
            table: "SemiProductRequisitionItemSku",
            column: "SemiProductRequisitionItemId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "SemiProductRequisitionItemSku");

        migrationBuilder.DropIndex(
            name: "IX_SemiProductRequisitionItem_SalesCode",
            table: "SemiProductRequisitionItem"
        );

        migrationBuilder.DropColumn(name: "ForecastQty", table: "SemiProductRequisitionItem");

        migrationBuilder.DropColumn(
            name: "ApplicationDepartmentId",
            table: "SemiProductRequisition"
        );

        migrationBuilder.DropColumn(name: "ApplicationTime", table: "SemiProductRequisition");

        migrationBuilder.DropColumn(name: "ForecastQty", table: "SemiProductRequisition");

        migrationBuilder.DropColumn(name: "Qty", table: "SemiProductRequisition");

        migrationBuilder.DropColumn(name: "SalesForecastNumber", table: "SemiProductRequisition");

        migrationBuilder.DropColumn(name: "DepartmentId", table: "SalesForecast");

        migrationBuilder.RenameColumn(
            name: "SalesCode",
            table: "SemiProductRequisitionItem",
            newName: "SpuCode"
        );

        migrationBuilder.RenameColumn(
            name: "Qty",
            table: "SemiProductRequisitionItem",
            newName: "Forecast"
        );

        migrationBuilder.RenameColumn(
            name: "DeliveryTime",
            table: "SemiProductRequisition",
            newName: "RequestDeliveryDate"
        );

        migrationBuilder.RenameColumn(
            name: "LaunchTime",
            table: "SalesForecast",
            newName: "LaunchDate"
        );

        migrationBuilder.RenameIndex(
            name: "IX_SalesForecast_LaunchTime",
            table: "SalesForecast",
            newName: "IX_SalesForecast_LaunchDate"
        );

        migrationBuilder.RenameColumn(
            name: "LaunchTime",
            table: "EndProductRequisition",
            newName: "RequestDeliveryDate"
        );

        migrationBuilder.RenameColumn(
            name: "DeliveryTime",
            table: "EndProductRequisition",
            newName: "LaunchDate"
        );

        migrationBuilder.AddColumn<int>(
            name: "Base",
            table: "SemiProductRequisitionItem",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<int>(
            name: "Diameter",
            table: "SemiProductRequisitionItem",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<decimal>(
            name: "Price",
            table: "SemiProductRequisitionItem",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: false,
            defaultValue: 0m
        );

        migrationBuilder.AddColumn<string>(
            name: "RequisitionNumber",
            table: "SemiProductRequisitionItem",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<long>(
            name: "SupplierId",
            table: "SemiProductRequisitionItem",
            type: "bigint",
            nullable: false,
            defaultValue: 0L
        );

        migrationBuilder.AlterColumn<string>(
            name: "Applicant",
            table: "SemiProductRequisition",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(40)",
            oldMaxLength: 40
        );

        migrationBuilder.AddColumn<string>(
            name: "ApplicationRegion",
            table: "SemiProductRequisition",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "Salesperson",
            table: "SalesForecast",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "Applicant",
            table: "EndProductRequisition",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: ""
        );
    }
}
