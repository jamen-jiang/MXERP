using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261221014654_init5 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "CompanyId",
            table: "TripleInvoice",
            newName: "CustomerGroupId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_TripleInvoice_CompanyId",
            table: "TripleInvoice",
            newName: "IX_TripleInvoice_CustomerGroupId"
        );

        migrationBuilder.RenameColumn(
            name: "CompanyId",
            table: "Store",
            newName: "CustomerGroupId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_Store_CompanyId",
            table: "Store",
            newName: "IX_Store_CustomerGroupId"
        );

        migrationBuilder.RenameColumn(
            name: "CompanyId",
            table: "SalesSpu",
            newName: "CustomerGroupId"
        );

        //migrationBuilder.RenameIndex(
        //    name: "UX_SalesSpu_ProductType_CompanyId_Code",
        //    table: "SalesSpu",
        //    newName: "UX_SalesSpu_ProductType_CustomerGroupId_Code"
        //);

        migrationBuilder.RenameIndex(
            name: "IX_SalesSpu_CompanyId",
            table: "SalesSpu",
            newName: "IX_SalesSpu_CustomerGroupId"
        );

        migrationBuilder.RenameColumn(
            name: "CompanyId",
            table: "SalesSku",
            newName: "CustomerGroupId"
        );

        //migrationBuilder.RenameIndex(
        //    name: "UX_SalesSku_CompanyId_Opc",
        //    table: "SalesSku",
        //    newName: "UX_SalesSku_CustomerGroupId_Opc"
        //);

        migrationBuilder.RenameIndex(
            name: "IX_SalesSku_CompanyId",
            table: "SalesSku",
            newName: "IX_SalesSku_CustomerGroupId"
        );

        migrationBuilder.RenameColumn(
            name: "CompanyId",
            table: "RetailOrder",
            newName: "CustomerGroupId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_RetailOrder_CompanyId",
            table: "RetailOrder",
            newName: "IX_RetailOrder_CustomerGroupId"
        );

        migrationBuilder.RenameColumn(
            name: "CompanyId",
            table: "OrderEventItem_Company",
            newName: "CustomerGroupId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_OrderEventItem_Company_CompanyId",
            table: "OrderEventItem_Company",
            newName: "IX_OrderEventItem_Company_CustomerGroupId"
        );

        migrationBuilder.RenameColumn(
            name: "CompanyId",
            table: "LeaveWarehouseOrder",
            newName: "CustomerGroupId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_LeaveWarehouseOrder_CompanyId",
            table: "LeaveWarehouseOrder",
            newName: "IX_LeaveWarehouseOrder_CustomerGroupId"
        );

        migrationBuilder.RenameColumn(
            name: "CompanyId",
            table: "ExternalLeaveStockOrder",
            newName: "CustomerGroupId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_ExternalLeaveStockOrder_CompanyId",
            table: "ExternalLeaveStockOrder",
            newName: "IX_ExternalLeaveStockOrder_CustomerGroupId"
        );

        migrationBuilder.RenameColumn(
            name: "CompanyId",
            table: "BulkOrder",
            newName: "CustomerGroupId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_BulkOrder_CompanyId",
            table: "BulkOrder",
            newName: "IX_BulkOrder_CustomerGroupId"
        );

        migrationBuilder.AlterColumn<long>(
            name: "CompanyId",
            table: "PurchasePlan",
            type: "bigint",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "bigint"
        );

        migrationBuilder.AddColumn<long>(
            name: "CustomerGroupId",
            table: "PurchasePlan",
            type: "bigint",
            nullable: true
        );

        migrationBuilder.AlterColumn<long>(
            name: "CompanyId",
            table: "PurchaseBatch",
            type: "bigint",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "bigint"
        );

        migrationBuilder.AddColumn<long>(
            name: "CustomerGroupId",
            table: "PurchaseBatch",
            type: "bigint",
            nullable: true
        );

        migrationBuilder.AlterColumn<long>(
            name: "CompanyId",
            table: "LeaveStockPlan",
            type: "bigint",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "bigint"
        );

        migrationBuilder.AddColumn<long>(
            name: "CustomerGroupId",
            table: "LeaveStockPlan",
            type: "bigint",
            nullable: true
        );

        migrationBuilder.AlterColumn<long>(
            name: "CompanyId",
            table: "LeaveStockBatch",
            type: "bigint",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "bigint"
        );

        migrationBuilder.AddColumn<long>(
            name: "CustomerGroupId",
            table: "LeaveStockBatch",
            type: "bigint",
            nullable: true
        );

        migrationBuilder.CreateTable(
            name: "CustomerGroup",
            columns: table => new
            {
                Id = table
                    .Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                PayMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                Address = table.Column<string>(
                    type: "nvarchar(800)",
                    maxLength: 800,
                    nullable: true
                ),
                Remark = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                CreatorId = table.Column<long>(type: "bigint", nullable: false),
                Creator = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false
                ),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastModifierId = table.Column<long>(type: "bigint", nullable: true),
                LastModifier = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: true
                ),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomerGroup", x => x.Id);
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_PurchasePlan_CustomerGroupId",
            table: "PurchasePlan",
            column: "CustomerGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseBatch_CustomerGroupId",
            table: "PurchaseBatch",
            column: "CustomerGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LeaveStockPlan_CustomerGroupId",
            table: "LeaveStockPlan",
            column: "CustomerGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LeaveStockBatch_CustomerGroupId",
            table: "LeaveStockBatch",
            column: "CustomerGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CustomerGroup_CreationTime",
            table: "CustomerGroup",
            column: "CreationTime",
            descending: new bool[0]
        );

        migrationBuilder.CreateIndex(
            name: "IX_CustomerGroup_IsDeleted",
            table: "CustomerGroup",
            column: "IsDeleted"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CustomerGroup_Name",
            table: "CustomerGroup",
            column: "Name"
        );

        migrationBuilder.CreateIndex(
            name: "UX_CustomerGroup_Code",
            table: "CustomerGroup",
            column: "Code",
            unique: true,
            filter: "[IsDeleted] = 0"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "CustomerGroup");

        migrationBuilder.DropIndex(name: "IX_PurchasePlan_CustomerGroupId", table: "PurchasePlan");

        migrationBuilder.DropIndex(
            name: "IX_PurchaseBatch_CustomerGroupId",
            table: "PurchaseBatch"
        );

        migrationBuilder.DropIndex(
            name: "IX_LeaveStockPlan_CustomerGroupId",
            table: "LeaveStockPlan"
        );

        migrationBuilder.DropIndex(
            name: "IX_LeaveStockBatch_CustomerGroupId",
            table: "LeaveStockBatch"
        );

        migrationBuilder.DropColumn(name: "CustomerGroupId", table: "PurchasePlan");

        migrationBuilder.DropColumn(name: "CustomerGroupId", table: "PurchaseBatch");

        migrationBuilder.DropColumn(name: "CustomerGroupId", table: "LeaveStockPlan");

        migrationBuilder.DropColumn(name: "CustomerGroupId", table: "LeaveStockBatch");

        migrationBuilder.RenameColumn(
            name: "CustomerGroupId",
            table: "TripleInvoice",
            newName: "CompanyId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_TripleInvoice_CustomerGroupId",
            table: "TripleInvoice",
            newName: "IX_TripleInvoice_CompanyId"
        );

        migrationBuilder.RenameColumn(
            name: "CustomerGroupId",
            table: "Store",
            newName: "CompanyId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_Store_CustomerGroupId",
            table: "Store",
            newName: "IX_Store_CompanyId"
        );

        migrationBuilder.RenameColumn(
            name: "CustomerGroupId",
            table: "SalesSpu",
            newName: "CompanyId"
        );

        migrationBuilder.RenameIndex(
            name: "UX_SalesSpu_ProductType_CustomerGroupId_Code",
            table: "SalesSpu",
            newName: "UX_SalesSpu_ProductType_CompanyId_Code"
        );

        migrationBuilder.RenameIndex(
            name: "IX_SalesSpu_CustomerGroupId",
            table: "SalesSpu",
            newName: "IX_SalesSpu_CompanyId"
        );

        migrationBuilder.RenameColumn(
            name: "CustomerGroupId",
            table: "SalesSku",
            newName: "CompanyId"
        );

        migrationBuilder.RenameIndex(
            name: "UX_SalesSku_CustomerGroupId_Opc",
            table: "SalesSku",
            newName: "UX_SalesSku_CompanyId_Opc"
        );

        migrationBuilder.RenameIndex(
            name: "IX_SalesSku_CustomerGroupId",
            table: "SalesSku",
            newName: "IX_SalesSku_CompanyId"
        );

        migrationBuilder.RenameColumn(
            name: "CustomerGroupId",
            table: "RetailOrder",
            newName: "CompanyId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_RetailOrder_CustomerGroupId",
            table: "RetailOrder",
            newName: "IX_RetailOrder_CompanyId"
        );

        migrationBuilder.RenameColumn(
            name: "CustomerGroupId",
            table: "OrderEventItem_Company",
            newName: "CompanyId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_OrderEventItem_Company_CustomerGroupId",
            table: "OrderEventItem_Company",
            newName: "IX_OrderEventItem_Company_CompanyId"
        );

        migrationBuilder.RenameColumn(
            name: "CustomerGroupId",
            table: "LeaveWarehouseOrder",
            newName: "CompanyId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_LeaveWarehouseOrder_CustomerGroupId",
            table: "LeaveWarehouseOrder",
            newName: "IX_LeaveWarehouseOrder_CompanyId"
        );

        migrationBuilder.RenameColumn(
            name: "CustomerGroupId",
            table: "ExternalLeaveStockOrder",
            newName: "CompanyId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_ExternalLeaveStockOrder_CustomerGroupId",
            table: "ExternalLeaveStockOrder",
            newName: "IX_ExternalLeaveStockOrder_CompanyId"
        );

        migrationBuilder.RenameColumn(
            name: "CustomerGroupId",
            table: "BulkOrder",
            newName: "CompanyId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_BulkOrder_CustomerGroupId",
            table: "BulkOrder",
            newName: "IX_BulkOrder_CompanyId"
        );

        migrationBuilder.AlterColumn<long>(
            name: "CompanyId",
            table: "PurchasePlan",
            type: "bigint",
            nullable: false,
            defaultValue: 0L,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<long>(
            name: "CompanyId",
            table: "PurchaseBatch",
            type: "bigint",
            nullable: false,
            defaultValue: 0L,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<long>(
            name: "CompanyId",
            table: "LeaveStockPlan",
            type: "bigint",
            nullable: false,
            defaultValue: 0L,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<long>(
            name: "CompanyId",
            table: "LeaveStockBatch",
            type: "bigint",
            nullable: false,
            defaultValue: 0L,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true
        );
    }
}
