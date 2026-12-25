using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MXERP.Infrastructure.EFCore.Migrations;

/// <inheritdoc />
public partial class _20261225041701_init7 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SpecAttribute",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProductType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                InputType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                DataType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Sort = table.Column<int>(type: "int", nullable: true),
                Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                CreatorId = table.Column<long>(type: "bigint", nullable: false),
                Creator = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastModifierId = table.Column<long>(type: "bigint", nullable: true),
                LastModifier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SpecAttribute", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SpecAttributeItem",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SpecAttributeId = table.Column<long>(type: "bigint", nullable: false),
                Value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                IsDefault = table.Column<bool>(type: "bit", nullable: false),
                Sort = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SpecAttributeItem", x => x.Id);
                table.ForeignKey(
                    name: "FK_SpecAttributeItem_SpecAttribute_SpecAttributeId",
                    column: x => x.SpecAttributeId,
                    principalTable: "SpecAttribute",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SpecAttributeValidateRule",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SpecAttributeId = table.Column<long>(type: "bigint", nullable: false),
                Expression = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                ErrorMessage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Sort = table.Column<int>(type: "int", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SpecAttributeValidateRule", x => x.Id);
                table.ForeignKey(
                    name: "FK_SpecAttributeValidateRule_SpecAttribute_SpecAttributeId",
                    column: x => x.SpecAttributeId,
                    principalTable: "SpecAttribute",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttribute_Code",
            table: "SpecAttribute",
            column: "Code");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttribute_CreationTime",
            table: "SpecAttribute",
            column: "CreationTime",
            descending: new bool[0]);

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttribute_IsDeleted",
            table: "SpecAttribute",
            column: "IsDeleted");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttribute_Name",
            table: "SpecAttribute",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttribute_ProductType",
            table: "SpecAttribute",
            column: "ProductType");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttribute_Sort",
            table: "SpecAttribute",
            column: "Sort");

        migrationBuilder.CreateIndex(
            name: "UX_SpecAttribute_ProductType_Code",
            table: "SpecAttribute",
            columns: new[] { "ProductType", "Code" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttributeItem_IsDeleted",
            table: "SpecAttributeItem",
            column: "IsDeleted");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttributeItem_Sort",
            table: "SpecAttributeItem",
            column: "Sort");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttributeItem_SpecAttributeId",
            table: "SpecAttributeItem",
            column: "SpecAttributeId");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttributeItem_Value",
            table: "SpecAttributeItem",
            column: "Value");

        migrationBuilder.CreateIndex(
            name: "UX_SpecAttributeItem_SpecAttributeId_Value",
            table: "SpecAttributeItem",
            columns: new[] { "SpecAttributeId", "Value" },
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttributeValidateRule_IsDeleted",
            table: "SpecAttributeValidateRule",
            column: "IsDeleted");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttributeValidateRule_Sort",
            table: "SpecAttributeValidateRule",
            column: "Sort");

        migrationBuilder.CreateIndex(
            name: "IX_SpecAttributeValidateRule_SpecAttributeId",
            table: "SpecAttributeValidateRule",
            column: "SpecAttributeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SpecAttributeItem");

        migrationBuilder.DropTable(
            name: "SpecAttributeValidateRule");

        migrationBuilder.DropTable(
            name: "SpecAttribute");
    }
}
