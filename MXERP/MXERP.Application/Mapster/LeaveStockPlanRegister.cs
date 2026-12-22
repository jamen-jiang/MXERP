using Mapster;
using MXERP.Application.LeaveStockPlans;
using MXERP.Application.LeaveStockPlans.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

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
        config
            .ForType<LeaveStockPlanSummary, LeaveStockPlanDto>()
            .Map(dto => dto, domain => domain.LeaveStockPlan)
            .Map(dto => dto.DepartmentCode, domain => domain.Department.Code)
            .Map(dto => dto.DepartmentName, domain => domain.Department.Name)
            .Map(dto => dto.StoreCode, domain => domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store.Name)
            .Map(dto => dto.CompanyCode, domain => domain.Company.Code)
            .Map(dto => dto.CompanyName, domain => domain.Company.Name)
            .Map(dto => dto.CustomerGroupCode, domain => domain.CustomerGroup.Code)
            .Map(dto => dto.CustomerGroupName, domain => domain.CustomerGroup.Name)
            .Map(dto => dto.SkuInfos, domain => domain.LeaveStockPlanItemSummarys);

        config
            .ForType<LeaveStockPlanItemSummary, LeaveStockPlanItemDto>()
            .Map(dto => dto, domain => domain.LeaveStockPlanItem);
    }
}
