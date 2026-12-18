using Mapster;
using MXERP.Application.PurchasePlans.Queries;
using MXERP.Application.Summarys;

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
        config
            .ForType<PurchasePlanSummary, PurchasePlanDto>()
            .Map(dto => dto, domain => domain.PurchasePlan)
            .Map(dto => dto.DepartmentCode, domain => domain.Department.Code)
            .Map(dto => dto.DepartmentName, domain => domain.Department.Name)
            .Map(dto => dto.StoreCode, domain => domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store.Name)
            .Map(dto => dto.CompanyCode, domain => domain.Company == null ? null : domain.Company.Code)
            .Map(dto => dto.CompanyName, domain => domain.Company == null ? null : domain.Company.Name)
            .Map(dto => dto.CustomerGroupCode, domain => domain.CustomerGroup == null ? null : domain.CustomerGroup.Code)
            .Map(dto => dto.CustomerGroupName, domain => domain.CustomerGroup == null ? null : domain.CustomerGroup.Name)
            .Map(dto => dto.SkuInfos, domain => domain.PurchasePlanItemSummarys);

        config
            .ForType<PurchasePlanItemSummary, PurchasePlanItemDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto, domain => domain.PurchasePlanItem)
            .Map(dto => dto.SalesSpuCode, domain => domain.SalesSpu.Code)
            .Map(dto => dto.SalesSpuName, domain => domain.SalesSpu.Name)
            .Map(dto => dto.SalesSpuDescription, domain => domain.SalesSpu.Description)
            .Map(dto => dto.CustomerSpuCode, domain => domain.CustomerSpu.Code)
            .Map(dto => dto.CustomerSpuBagNumber, domain => domain.CustomerSpu.BagNumber)
            .Map(dto => dto.BrandCode, domain => domain.Brand.Code)
            .Map(dto => dto.BrandName, domain => domain.Brand.Name);
        ;
    }
}
