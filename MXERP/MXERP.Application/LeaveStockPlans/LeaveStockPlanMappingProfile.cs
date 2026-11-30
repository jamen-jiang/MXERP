using Mapster;
using MXERP.Application.LeaveStockPlans.Queries;
using Snow.ObjectMapping;

namespace MXERP.Application.LeaveStockPlans;

/// <summary>
/// 出库计划查询映射: 把两个中间形状摊平成出库计划与出库计划项 DTO
/// <para>关联摊平后不能直接对实体用 ProjectToType(EF 翻译不了二次投影), 但换成具名的
/// <see cref="LeaveStockPlanJoinShape"/> / <see cref="LeaveStockPlanItemJoinShape"/> 再
/// ProjectToType 就可以完整翻译成单条 SQL, 与 Java 侧 Mapper 的 LEFT JOIN 语义一致。</para>
/// <para>关联缺失时对应字段为 null(与 Java 侧 Mapper 一致, 没有 IFNULL 兜底)。</para>
/// </summary>
public sealed class LeaveStockPlanMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<LeaveStockPlanJoinShape, LeaveStockPlanDto>()
            .Map(dest => dest.Id, src => src.Plan.Id)
            .Map(dest => dest.ProductType, src => src.Plan.ProductType)
            .Map(dest => dest.RelationType, src => src.Plan.RelationType)
            .Map(dest => dest.RelationId, src => src.Plan.RelationId)
            .Map(dest => dest.RelationItemId, src => src.Plan.RelationItemId)
            .Map(dest => dest.RelationNumber, src => src.Plan.RelationNumber)
            .Map(dest => dest.RelationCustomerOrderNumber, src => src.Plan.RelationCustomerOrderNumber)
            .Map(dest => dest.RelationCustomerPONumber, src => src.Plan.RelationCustomerPONumber)
            .Map(dest => dest.RelationOrderRef, src => src.Plan.RelationOrderRef)
            .Map(dest => dest.DepartmentId, src => src.Plan.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? null : src.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? null : src.Department.Name)
            .Map(dest => dest.StoreCode, src => src.Store == null ? null : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? null : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.Plan.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? null : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? null : src.Company.Name)
            .Map(dest => dest.Qty, src => src.Plan.Qty)
            .Map(dest => dest.Remark, src => src.Plan.Remark)
            .Map(dest => dest.CreatorId, src => src.Plan.CreatorId)
            .Map(dest => dest.Creator, src => src.Plan.Creator)
            .Map(dest => dest.CreationTime, src => src.Plan.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Plan.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Plan.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Plan.LastModificationTime);

        config.ForType<LeaveStockPlanItemJoinShape, LeaveStockPlanItemDto>()
            .Map(dest => dest.Id, src => src.Item.Id)
            .Map(dest => dest.LeaveStockPlanId, src => src.Item.LeaveStockPlanId)
            .Map(dest => dest.RelationItemId, src => src.Item.RelationItemId)
            .Map(dest => dest.CustomerSpuId, src => src.Item.CustomerSpuId)
            .Map(dest => dest.CustomerSpuCode, src => src.CustomerSpu == null ? null : src.CustomerSpu.Code)
            .Map(dest => dest.CustomerSpuBagNumber, src => src.CustomerSpu == null ? null : src.CustomerSpu.BagNumber)
            .Map(dest => dest.BrandId, src => src.CustomerSpu == null ? null : (long?)src.CustomerSpu.BrandId)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name)
            .Map(dest => dest.SalesSpuId, src => src.Item.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? null : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.SkuId, src => src.Item.SkuId)
            .Map(dest => dest.SpuId, src => src.Item.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? null : (long?)src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? null : src.Supplier.Name)
            .Map(dest => dest.WarehouseId, src => src.Item.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.Item.Qty)
            .Map(dest => dest.SpuAttributes, src => src.Spu == null ? null : src.Spu.Attributes)
            .Map(dest => dest.SkuAttributes, src => src.Item.SkuAttributes)
            .Map(dest => dest.OtherAttributes, src => src.Item.OtherAttributes);
    }
}
