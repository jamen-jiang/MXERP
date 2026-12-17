using Mapster;
using MXERP.Application.EndProductRequisitions.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.EndProductRequisitions;

/// <summary>
/// 成品备货申请 Summary 与查询响应映射。
/// </summary>
public sealed class EndProductRequisitionRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<EndProductRequisitionSummary, EndProductRequisitionDto>()
            .Map(dest => dest, src => src.EndProductRequisition)
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? string.Empty : src.Department.Code)
            .Map(dest => dest.DepartmentNumberCode, src => src.Department == null ? null : src.Department.NumberCode)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? string.Empty : src.Department.Name)
            .Map(dest => dest.CustomerCode, src => src.Store == null ? null : src.Store.Code)
            .Map(dest => dest.CustomerName, src => src.Store == null ? null : src.Store.Name)
            .Map(dest => dest.TotalQty, src => src.EndProductRequisitionItemSummarys.Sum(x => x.EndProductRequisitionItem.TotalQty))
            .Map(dest => dest.Items, src => src.EndProductRequisitionItemSummarys);

        config.ForType<EndProductRequisitionItemSummary, EndProductRequisitionItemDto>()
            .Map(dest => dest, src => src.EndProductRequisitionItem);
    }
}
