using Mapster;
using MXERP.Application.LeaveStockPlans.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.LeaveStockPlans;

/// <summary>
/// 出库计划查询映射: 把出库计划视图摊平成出库计划与出库计划项 DTO
/// </summary>
/// <remarks>
/// 出库计划主体、部门/门店/公司由 <see cref="LeaveStockPlanSummary"/> 摊平;
/// 出库计划项由 <see cref="LeaveStockPlanItemSummary"/> 摊平客人产品/品牌/销售产品/产品/供应商/仓库字段。
/// 关联缺失时对应字段为 null(与 Java 侧 Mapper 一致, 没有 IFNULL 兜底)。
/// </remarks>
public sealed class LeaveStockPlanRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<LeaveStockPlanSummary, LeaveStockPlanDto>()
            .Map(dest => dest.Id, src => src.LeaveStockPlan.Id)
            .Map(dest => dest.ProductType, src => src.LeaveStockPlan.ProductType)
            .Map(dest => dest.RelationType, src => src.LeaveStockPlan.RelationType)
            .Map(dest => dest.RelationId, src => src.LeaveStockPlan.RelationId)
            .Map(dest => dest.RelationItemId, src => src.LeaveStockPlan.RelationItemId)
            .Map(dest => dest.RelationNumber, src => src.LeaveStockPlan.RelationNumber)
            .Map(dest => dest.RelationCustomerOrderNumber, src => src.LeaveStockPlan.RelationCustomerOrderNumber)
            .Map(dest => dest.RelationCustomerPONumber, src => src.LeaveStockPlan.RelationCustomerPONumber)
            .Map(dest => dest.RelationOrderRef, src => src.LeaveStockPlan.RelationOrderRef)
            .Map(dest => dest.DepartmentId, src => src.LeaveStockPlan.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? null : src.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? null : src.Department.Name)
            .Map(dest => dest.StoreCode, src => src.Store == null ? null : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? null : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.LeaveStockPlan.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? null : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? null : src.Company.Name)
            .Map(dest => dest.Qty, src => src.LeaveStockPlan.Qty)
            .Map(dest => dest.Remark, src => src.LeaveStockPlan.Remark)
            .Map(dest => dest.SkuInfos, src => src.LeaveStockPlanItemSummarys.OrderBy(x => x.LeaveStockPlanItem.Id))
            .Map(dest => dest.CreatorId, src => src.LeaveStockPlan.CreatorId)
            .Map(dest => dest.Creator, src => src.LeaveStockPlan.Creator)
            .Map(dest => dest.CreationTime, src => src.LeaveStockPlan.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.LeaveStockPlan.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.LeaveStockPlan.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.LeaveStockPlan.LastModificationTime);

        config.ForType<LeaveStockPlanItemSummary, LeaveStockPlanItemDto>()
            .Map(dest => dest.Id, src => src.LeaveStockPlanItem.Id)
            .Map(dest => dest.LeaveStockPlanId, src => src.LeaveStockPlanItem.LeaveStockPlanId)
            .Map(dest => dest.RelationItemId, src => src.LeaveStockPlanItem.RelationItemId)
            .Map(dest => dest.CustomerSpuId, src => src.LeaveStockPlanItem.CustomerSpuId)
            .Map(dest => dest.CustomerSpuCode, src => src.CustomerSpu == null ? null : src.CustomerSpu.Code)
            .Map(dest => dest.CustomerSpuBagNumber, src => src.CustomerSpu == null ? null : src.CustomerSpu.BagNumber)
            .Map(dest => dest.BrandId, src => src.CustomerSpu == null ? null : (long?)src.CustomerSpu.BrandId)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name)
            .Map(dest => dest.SalesSpuId, src => src.LeaveStockPlanItem.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? null : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.SkuId, src => src.LeaveStockPlanItem.SkuId)
            .Map(dest => dest.SpuId, src => src.LeaveStockPlanItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : (long?)src.SkuSummary.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SkuSummary == null || src.SkuSummary.Supplier == null ? null : src.SkuSummary.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.SkuSummary == null || src.SkuSummary.Supplier == null ? null : src.SkuSummary.Supplier.Name)
            .Map(dest => dest.WarehouseId, src => src.LeaveStockPlanItem.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.LeaveStockPlanItem.Qty)
            .Map(dest => dest.SpuAttributes, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Attributes)
            .Map(dest => dest.SpecAttributes, src => src.LeaveStockPlanItem.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.LeaveStockPlanItem.OtherAttributes);
    }
}
