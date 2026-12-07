using FluentMigrator;

namespace MXERP.Migrations;

/// <summary>
/// 新建销售预测(含产品行) / 半成品采购申请(含明细行) / 成品申请三组表。
/// </summary>
[Migration(202612060001, "新建销售预测/半成品采购申请/成品申请表")]

public sealed class CreateSalesForecastTables : Migration
{
    /// <inheritdoc />
    public override void Up()
    {
        Create.Table("SalesForecast")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("Number").AsString(30).NotNullable()
            .WithColumn("LaunchDate").AsDateTime2().NotNullable()
            .WithColumn("CustomerId").AsInt64().NotNullable()
            .WithColumn("ProjectName").AsString(200).Nullable()
            .WithColumn("SalesRegion").AsString(200).NotNullable()
            .WithColumn("Salesperson").AsString(40).NotNullable()
            .WithColumn("Status").AsString(50).NotNullable()
            .WithColumn("CreatorId").AsInt64().NotNullable()
            .WithColumn("Creator").AsString(50).NotNullable()
            .WithColumn("CreationTime").AsDateTime2().NotNullable()
            .WithColumn("LastModifierId").AsInt64().Nullable()
            .WithColumn("LastModifier").AsString(50).Nullable()
            .WithColumn("LastModificationTime").AsDateTime2().Nullable()
            .WithColumn("IsDeleted").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Index("IX_SalesForecast_LaunchDate").OnTable("SalesForecast").OnColumn("LaunchDate");
        Create.Index("IX_SalesForecast_Status").OnTable("SalesForecast").OnColumn("Status");

        Create.Table("SalesForecastItem")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("SalesForecastId").AsInt64().NotNullable()
            .WithColumn("SalesCode").AsString(100).NotNullable()
            .WithColumn("SalesName").AsString(200).NotNullable()
            .WithColumn("BrandCode").AsString(50).NotNullable()
            .WithColumn("Type").AsString(50).NotNullable()
            .WithColumn("Month1Qty").AsDouble().NotNullable()
            .WithColumn("Month2Qty").AsDouble().NotNullable()
            .WithColumn("Month3Qty").AsDouble().NotNullable()
            .WithColumn("Month4Qty").AsDouble().NotNullable()
            .WithColumn("Month5Qty").AsDouble().NotNullable()
            .WithColumn("Month6Qty").AsDouble().NotNullable()
            .WithColumn("CreatorId").AsInt64().NotNullable()
            .WithColumn("Creator").AsString(50).NotNullable()
            .WithColumn("CreationTime").AsDateTime2().NotNullable()
            .WithColumn("LastModifierId").AsInt64().Nullable()
            .WithColumn("LastModifier").AsString(50).Nullable()
            .WithColumn("LastModificationTime").AsDateTime2().Nullable()
            .WithColumn("IsDeleted").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Index("IX_SalesForecastItem_SalesForecastId").OnTable("SalesForecastItem").OnColumn("SalesForecastId");
        Create.Index("IX_SalesForecastItem_SalesCode").OnTable("SalesForecastItem").OnColumn("SalesCode");

        Create.ForeignKey("FK_SalesForecastItem_SalesForecast")
            .FromTable("SalesForecastItem").ForeignColumn("SalesForecastId")
            .ToTable("SalesForecast").PrimaryColumn("Id")
            .OnDelete(System.Data.Rule.Cascade);

        Create.Table("SemiProductRequisition")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("Number").AsString(30).NotNullable()
            .WithColumn("SalesForecastId").AsInt64().NotNullable()
            .WithColumn("CustomerId").AsInt64().NotNullable()
            .WithColumn("Applicant").AsString(40).NotNullable()
            .WithColumn("ApplicationRegion").AsString(200).NotNullable()
            .WithColumn("StorageRegion").AsString(50).NotNullable()
            .WithColumn("RequestDeliveryDate").AsDateTime2().NotNullable()
            .WithColumn("ApplicationReason").AsString(1000).Nullable()
            .WithColumn("Remark").AsString(500).Nullable()
            .WithColumn("Status").AsString(50).NotNullable()
            .WithColumn("CreatorId").AsInt64().NotNullable()
            .WithColumn("Creator").AsString(50).NotNullable()
            .WithColumn("CreationTime").AsDateTime2().NotNullable()
            .WithColumn("LastModifierId").AsInt64().Nullable()
            .WithColumn("LastModifier").AsString(50).Nullable()
            .WithColumn("LastModificationTime").AsDateTime2().Nullable()
            .WithColumn("IsDeleted").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Index("IX_SemiProductRequisition_SalesForecastId").OnTable("SemiProductRequisition").OnColumn("SalesForecastId");
        Create.Index("IX_SemiProductRequisition_StorageRegion").OnTable("SemiProductRequisition").OnColumn("StorageRegion");
        Create.Index("IX_SemiProductRequisition_Status").OnTable("SemiProductRequisition").OnColumn("Status");

        Create.Table("SemiProductRequisitionItem")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("SemiProductRequisitionId").AsInt64().NotNullable()
            .WithColumn("SemiFinishCode").AsString(60).NotNullable()
            .WithColumn("Diameter").AsInt32().NotNullable()
            .WithColumn("Base").AsInt32().NotNullable()
            .WithColumn("SupplierId").AsInt64().NotNullable()
            .WithColumn("Forecast").AsDouble().NotNullable()
            .WithColumn("RequisitionNumber").AsString(60).NotNullable()
            .WithColumn("Price").AsDecimal(18, 2).NotNullable()
            .WithColumn("CreatorId").AsInt64().NotNullable()
            .WithColumn("Creator").AsString(50).NotNullable()
            .WithColumn("CreationTime").AsDateTime2().NotNullable()
            .WithColumn("LastModifierId").AsInt64().Nullable()
            .WithColumn("LastModifier").AsString(50).Nullable()
            .WithColumn("LastModificationTime").AsDateTime2().Nullable()
            .WithColumn("IsDeleted").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Index("IX_SemiProductRequisitionItem_SemiProductRequisitionId").OnTable("SemiProductRequisitionItem").OnColumn("SemiProductRequisitionId");

        Create.ForeignKey("FK_SemiProductRequisitionItem_SemiProductRequisition")
            .FromTable("SemiProductRequisitionItem").ForeignColumn("SemiProductRequisitionId")
            .ToTable("SemiProductRequisition").PrimaryColumn("Id")
            .OnDelete(System.Data.Rule.Cascade);

        Create.Table("EndProductRequisition")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("Number").AsString(30).NotNullable()
            .WithColumn("ApplicationDepartment").AsString(200).NotNullable()
            .WithColumn("CustomerId").AsInt64().NotNullable()
            .WithColumn("Applicant").AsString(40).NotNullable()
            .WithColumn("StorageRegion").AsString(50).NotNullable()
            .WithColumn("ApplicationReason").AsString(1000).NotNullable()
            .WithColumn("Package").AsString(100).NotNullable()
            .WithColumn("Engraving").AsString(100).NotNullable()
            .WithColumn("RequestDeliveryDate").AsDateTime2().NotNullable()
            .WithColumn("LaunchDate").AsDateTime2().NotNullable()
            .WithColumn("Remark").AsString(500).Nullable()
            .WithColumn("Status").AsString(50).NotNullable()
            .WithColumn("CreatorId").AsInt64().NotNullable()
            .WithColumn("Creator").AsString(50).NotNullable()
            .WithColumn("CreationTime").AsDateTime2().NotNullable()
            .WithColumn("LastModifierId").AsInt64().Nullable()
            .WithColumn("LastModifier").AsString(50).Nullable()
            .WithColumn("LastModificationTime").AsDateTime2().Nullable()
            .WithColumn("IsDeleted").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Index("IX_EndProductRequisition_StorageRegion").OnTable("EndProductRequisition").OnColumn("StorageRegion");
        Create.Index("IX_EndProductRequisition_Status").OnTable("EndProductRequisition").OnColumn("Status");

        Create.Table("EndProductRequisitionItem")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey().NotNullable()
            .WithColumn("EndProductRequisitionId").AsInt64().NotNullable()
            .WithColumn("LensCode").AsString(100).NotNullable()
            .WithColumn("Description").AsString(200).NotNullable()
            .WithColumn("Month1Qty").AsDouble().NotNullable()
            .WithColumn("Month2Qty").AsDouble().NotNullable()
            .WithColumn("Month3Qty").AsDouble().NotNullable()
            .WithColumn("Month4Qty").AsDouble().NotNullable()
            .WithColumn("Month5Qty").AsDouble().NotNullable()
            .WithColumn("Month6Qty").AsDouble().NotNullable()
            .WithColumn("Price").AsDecimal(18, 2).NotNullable()
            .WithColumn("MinSph").AsInt32().NotNullable()
            .WithColumn("MaxSph").AsInt32().NotNullable()
            .WithColumn("MinCyl").AsInt32().NotNullable()
            .WithColumn("MaxCyl").AsInt32().NotNullable()
            .WithColumn("CreatorId").AsInt64().NotNullable()
            .WithColumn("Creator").AsString(50).NotNullable()
            .WithColumn("CreationTime").AsDateTime2().NotNullable()
            .WithColumn("LastModifierId").AsInt64().Nullable()
            .WithColumn("LastModifier").AsString(50).Nullable()
            .WithColumn("LastModificationTime").AsDateTime2().Nullable()
            .WithColumn("IsDeleted").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Index("IX_EndProductRequisitionItem_EndProductRequisitionId").OnTable("EndProductRequisitionItem").OnColumn("EndProductRequisitionId");
        Create.Index("IX_EndProductRequisitionItem_LensCode").OnTable("EndProductRequisitionItem").OnColumn("LensCode");

        Create.ForeignKey("FK_EndProductRequisitionItem_EndProductRequisition")
            .FromTable("EndProductRequisitionItem").ForeignColumn("EndProductRequisitionId")
            .ToTable("EndProductRequisition").PrimaryColumn("Id")
            .OnDelete(System.Data.Rule.Cascade);
    }

    /// <inheritdoc />
    public override void Down()
    {
        Delete.Table("EndProductRequisitionItem");
        Delete.Table("EndProductRequisition");
        Delete.Table("SemiProductRequisitionItem");
        Delete.Table("SemiProductRequisition");
        Delete.Table("SalesForecastItem");
        Delete.Table("SalesForecast");
    }
}
