using Mapster;
using MXERP.Application.PurchasePlans.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.PurchasePlans;

/// <summary>
/// 采购计划查询映射: 把采购计划视图摊平成采购计划与采购计划项 DTO
/// <para>采购计划主体和采购计划项都由 <see cref="PurchasePlanSummary"/> / <see cref="PurchasePlanItemSummary"/> 直接投影,
/// 关联缺失时对应字段为 null(与 Java 侧 Mapper 一致, 没有 IFNULL 兜底)。</para>
/// </summary>
public sealed class PurchasePlanRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<PurchasePlanSummary, PurchasePlanDto>()
            .Map(dest => dest.Id, src => src.PurchasePlan.Id)
            .Map(dest => dest.ProductType, src => src.PurchasePlan.ProductType)
            .Map(dest => dest.RelationType, src => src.PurchasePlan.RelationType)
            .Map(dest => dest.RelationId, src => src.PurchasePlan.RelationId)
            .Map(dest => dest.RelationItemId, src => src.PurchasePlan.RelationItemId)
            .Map(dest => dest.RelationNumber, src => src.PurchasePlan.RelationNumber)
            .Map(dest => dest.RelationCustomerOrderNumber, src => src.PurchasePlan.RelationCustomerOrderNumber)
            .Map(dest => dest.RelationCustomerPONumber, src => src.PurchasePlan.RelationCustomerPONumber)
            .Map(dest => dest.RelationOrderRef, src => src.PurchasePlan.RelationOrderRef)
            .Map(dest => dest.DepartmentId, src => src.PurchasePlan.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? null : src.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? null : src.Department.Name)
            .Map(dest => dest.StoreCode, src => src.Store == null ? null : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? null : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.PurchasePlan.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? null : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? null : src.Company.Name)
            .Map(dest => dest.Qty, src => src.PurchasePlan.Qty)
            .Map(dest => dest.Remark, src => src.PurchasePlan.Remark)
            .Map(dest => dest.CreatorId, src => src.PurchasePlan.CreatorId)
            .Map(dest => dest.Creator, src => src.PurchasePlan.Creator)
            .Map(dest => dest.CreationTime, src => src.PurchasePlan.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.PurchasePlan.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.PurchasePlan.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.PurchasePlan.LastModificationTime)
            .Map(dest => dest.SkuInfos, src => src.PurchasePlanItemViews.OrderBy(x => x.PurchasePlanItem.Id));

        config.ForType<PurchasePlanItemSummary, PurchasePlanItemDto>()
            .Map(dest => dest.Id, src => src.PurchasePlanItem.Id)
            .Map(dest => dest.PurchasePlanId, src => src.PurchasePlanItem.PurchasePlanId)
            .Map(dest => dest.RelationItemId, src => src.PurchasePlanItem.RelationItemId)
            .Map(dest => dest.CustomerSpuId, src => src.PurchasePlanItem.CustomerSpuId)
            .Map(dest => dest.CustomerSpuCode, src => src.CustomerSpu == null ? null : src.CustomerSpu.Code)
            .Map(dest => dest.CustomerSpuBagNumber, src => src.CustomerSpu == null ? null : src.CustomerSpu.BagNumber)
            .Map(dest => dest.BrandId, src => src.CustomerSpu == null ? null : (long?)src.CustomerSpu.BrandId)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name)
            .Map(dest => dest.SalesSpuId, src => src.PurchasePlanItem.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? null : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.SkuId, src => src.PurchasePlanItem.SkuId)
            .Map(dest => dest.SpuId, src => src.PurchasePlanItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : (long?)src.SkuSummary.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SkuSummary == null || src.SkuSummary.Supplier == null ? null : src.SkuSummary.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.SkuSummary == null || src.SkuSummary.Supplier == null ? null : src.SkuSummary.Supplier.Name)
            .Map(dest => dest.WarehouseId, src => src.PurchasePlanItem.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.PurchasePlanItem.Qty)
            .Map(dest => dest.SpuAttributes, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Attributes)
            .Map(dest => dest.SpecAttributes, src => src.PurchasePlanItem.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.PurchasePlanItem.OtherAttributes);
    }
}
