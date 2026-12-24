using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261224015329_init6 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "EndProductRequisitionItem");

        migrationBuilder.DropTable(name: "SalesForecastItem");

        migrationBuilder.DropTable(name: "SemiProductRequisitionItemSku");

        migrationBuilder.DropTable(name: "EndProductRequisition");

        migrationBuilder.DropTable(name: "SalesForecast");

        migrationBuilder.DropTable(name: "SemiProductRequisitionItem");

        migrationBuilder.DropTable(name: "SemiProductRequisition");

        //migrationBuilder.RenameIndex(
        //    name: "IX_Email_SendedOn",
        //    table: "Email",
        //    newName: "IX_Email_SendedTime");

        migrationBuilder.AddColumn<long>(
            name: "WarehouseId",
            table: "LeaveWarehouseOrderItem",
            type: "bigint",
            nullable: false,
            defaultValue: 0L
        );

        migrationBuilder.CreateIndex(
            name: "IX_LeaveWarehouseOrderItem_WarehouseId",
            table: "LeaveWarehouseOrderItem",
            column: "WarehouseId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_LeaveWarehouseOrderItem_WarehouseId",
            table: "LeaveWarehouseOrderItem"
        );

        migrationBuilder.DropColumn(name: "WarehouseId", table: "LeaveWarehouseOrderItem");

        //migrationBuilder.RenameIndex(
        //    name: "IX_Email_SendedTime",
        //    table: "Email",
        //    newName: "IX_Email_SendedOn");

        migrationBuilder.CreateTable(
            name: "EndProductRequisition",
            columns: table => new
            {
                Id = table
                    .Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ApplicationReason = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false
                ),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Creator = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false
                ),
                CreatorId = table.Column<long>(type: "bigint", nullable: false),
                CustomerId = table.Column<long>(type: "bigint", nullable: false),
                DeliveryTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                DepartmentId = table.Column<long>(type: "bigint", nullable: false),
                Engraving = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false
                ),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifier = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: true
                ),
                LastModifierId = table.Column<long>(type: "bigint", nullable: true),
                LaunchTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Number = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Package = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false
                ),
                Remark = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                StorageRegion = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false
                ),
                TotalQty = table.Column<double>(type: "float", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EndProductRequisition", x => x.Id);
            }
        );

        migrationBuilder.CreateTable(
            name: "SalesForecast",
            columns: table => new
            {
                Id = table
                    .Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Creator = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false
                ),
                CreatorId = table.Column<long>(type: "bigint", nullable: false),
                CustomerId = table.Column<long>(type: "bigint", nullable: false),
                DepartmentId = table.Column<long>(type: "bigint", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifier = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: true
                ),
                LastModifierId = table.Column<long>(type: "bigint", nullable: true),
                LaunchTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Number = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                ProjectName = table.Column<string>(
                    type: "nvarchar(200)",
                    maxLength: 200,
                    nullable: true
                ),
                SalesRegion = table.Column<string>(
                    type: "nvarchar(200)",
                    maxLength: 200,
                    nullable: false
                ),
                Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                TotalQty = table.Column<double>(type: "float", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesForecast", x => x.Id);
            }
        );

        migrationBuilder.CreateTable(
            name: "SemiProductRequisition",
            columns: table => new
            {
                Id = table
                    .Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Applicant = table.Column<string>(
                    type: "nvarchar(40)",
                    maxLength: 40,
                    nullable: false
                ),
                ApplicantId = table.Column<long>(type: "bigint", nullable: false),
                ApplicationDepartmentId = table.Column<long>(type: "bigint", nullable: false),
                ApplicationReason = table.Column<string>(
                    type: "nvarchar(1000)",
                    maxLength: 1000,
                    nullable: true
                ),
                ApplicationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Creator = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false
                ),
                CreatorId = table.Column<long>(type: "bigint", nullable: false),
                CustomerId = table.Column<long>(type: "bigint", nullable: false),
                DeliveryTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                ForecastQty = table.Column<double>(type: "float", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifier = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: true
                ),
                LastModifierId = table.Column<long>(type: "bigint", nullable: true),
                Number = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Qty = table.Column<double>(type: "float", nullable: false),
                Remark = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                SalesForecastId = table.Column<long>(type: "bigint", nullable: false),
                SalesForecastNumber = table.Column<string>(
                    type: "nvarchar(30)",
                    maxLength: 30,
                    nullable: true
                ),
                Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                StorageRegion = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SemiProductRequisition", x => x.Id);
            }
        );

        migrationBuilder.CreateTable(
            name: "EndProductRequisitionItem",
            columns: table => new
            {
                Id = table
                    .Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EndProductRequisitionId = table.Column<long>(type: "bigint", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                MaxCyl = table.Column<int>(type: "int", nullable: false),
                MaxSph = table.Column<int>(type: "int", nullable: false),
                MinCyl = table.Column<int>(type: "int", nullable: false),
                MinSph = table.Column<int>(type: "int", nullable: false),
                Month1Qty = table.Column<double>(type: "float", nullable: false),
                Month2Qty = table.Column<double>(type: "float", nullable: false),
                Month3Qty = table.Column<double>(type: "float", nullable: false),
                Month4Qty = table.Column<double>(type: "float", nullable: false),
                Month5Qty = table.Column<double>(type: "float", nullable: false),
                Month6Qty = table.Column<double>(type: "float", nullable: false),
                Price = table.Column<decimal>(
                    type: "decimal(18,2)",
                    precision: 18,
                    scale: 2,
                    nullable: false
                ),
                SpuCode = table.Column<string>(
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false
                ),
                SpuDescription = table.Column<string>(
                    type: "nvarchar(200)",
                    maxLength: 200,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EndProductRequisitionItem", x => x.Id);
                table.ForeignKey(
                    name: "FK_EndProductRequisitionItem_EndProductRequisition_EndProductRequisitionId",
                    column: x => x.EndProductRequisitionId,
                    principalTable: "EndProductRequisition",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SalesForecastItem",
            columns: table => new
            {
                Id = table
                    .Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BrandCode = table.Column<string>(
                    type: "nvarchar(50)",
                    maxLength: 50,
                    nullable: false
                ),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                Month1Qty = table.Column<double>(type: "float", nullable: false),
                Month2Qty = table.Column<double>(type: "float", nullable: false),
                Month3Qty = table.Column<double>(type: "float", nullable: false),
                Month4Qty = table.Column<double>(type: "float", nullable: false),
                Month5Qty = table.Column<double>(type: "float", nullable: false),
                Month6Qty = table.Column<double>(type: "float", nullable: false),
                SalesCode = table.Column<string>(
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false
                ),
                SalesForecastId = table.Column<long>(type: "bigint", nullable: false),
                SalesName = table.Column<string>(
                    type: "nvarchar(200)",
                    maxLength: 200,
                    nullable: false
                ),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesForecastItem", x => x.Id);
                table.ForeignKey(
                    name: "FK_SalesForecastItem_SalesForecast_SalesForecastId",
                    column: x => x.SalesForecastId,
                    principalTable: "SalesForecast",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SemiProductRequisitionItem",
            columns: table => new
            {
                Id = table
                    .Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ForecastQty = table.Column<double>(type: "float", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                Qty = table.Column<double>(type: "float", nullable: false),
                SalesCode = table.Column<string>(
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false
                ),
                SemiProductRequisitionId = table.Column<long>(type: "bigint", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SemiProductRequisitionItem", x => x.Id);
                table.ForeignKey(
                    name: "FK_SemiProductRequisitionItem_SemiProductRequisition_SemiProductRequisitionId",
                    column: x => x.SemiProductRequisitionId,
                    principalTable: "SemiProductRequisition",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SemiProductRequisitionItemSku",
            columns: table => new
            {
                Id = table
                    .Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                Price = table.Column<decimal>(
                    type: "decimal(18,2)",
                    precision: 18,
                    scale: 2,
                    nullable: false
                ),
                Qty = table.Column<double>(type: "float", nullable: false),
                SemiProductRequisitionItemId = table.Column<long>(type: "bigint", nullable: false),
                SpecAttributes = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
            name: "IX_EndProductRequisition_CreationTime",
            table: "EndProductRequisition",
            column: "CreationTime",
            descending: new bool[0]
        );

        migrationBuilder.CreateIndex(
            name: "IX_EndProductRequisition_IsDeleted",
            table: "EndProductRequisition",
            column: "IsDeleted"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EndProductRequisition_Status",
            table: "EndProductRequisition",
            column: "Status"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EndProductRequisition_StorageRegion",
            table: "EndProductRequisition",
            column: "StorageRegion"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EndProductRequisitionItem_EndProductRequisitionId",
            table: "EndProductRequisitionItem",
            column: "EndProductRequisitionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EndProductRequisitionItem_IsDeleted",
            table: "EndProductRequisitionItem",
            column: "IsDeleted"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EndProductRequisitionItem_SpuCode",
            table: "EndProductRequisitionItem",
            column: "SpuCode"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SalesForecast_CreationTime",
            table: "SalesForecast",
            column: "CreationTime",
            descending: new bool[0]
        );

        migrationBuilder.CreateIndex(
            name: "IX_SalesForecast_IsDeleted",
            table: "SalesForecast",
            column: "IsDeleted"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SalesForecast_LaunchTime",
            table: "SalesForecast",
            column: "LaunchTime"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SalesForecast_Status",
            table: "SalesForecast",
            column: "Status"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SalesForecastItem_IsDeleted",
            table: "SalesForecastItem",
            column: "IsDeleted"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SalesForecastItem_SalesCode",
            table: "SalesForecastItem",
            column: "SalesCode"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SalesForecastItem_SalesForecastId",
            table: "SalesForecastItem",
            column: "SalesForecastId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisition_CreationTime",
            table: "SemiProductRequisition",
            column: "CreationTime",
            descending: new bool[0]
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisition_IsDeleted",
            table: "SemiProductRequisition",
            column: "IsDeleted"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisition_SalesForecastId",
            table: "SemiProductRequisition",
            column: "SalesForecastId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisition_Status",
            table: "SemiProductRequisition",
            column: "Status"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisition_StorageRegion",
            table: "SemiProductRequisition",
            column: "StorageRegion"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisitionItem_IsDeleted",
            table: "SemiProductRequisitionItem",
            column: "IsDeleted"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisitionItem_SalesCode",
            table: "SemiProductRequisitionItem",
            column: "SalesCode"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SemiProductRequisitionItem_SemiProductRequisitionId",
            table: "SemiProductRequisitionItem",
            column: "SemiProductRequisitionId"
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
}
