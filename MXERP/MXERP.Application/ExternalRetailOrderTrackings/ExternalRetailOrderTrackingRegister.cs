using Mapster;
using MXERP.Application.ExternalRetailOrderTrackings.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.ExternalRetailOrderTrackings;

/// <summary>
/// 外部散镜订单跟踪查询映射: 把「跟踪左连接出部门/入部门/工序/员工」的视图摊平成 <see cref="ExternalRetailOrderTrackingDto"/>
/// <para>部门/工序/员工缺失时名称为空串, 与 Java 侧 Mapper 的 IFNULL 语义一致。</para>
/// </summary>
public sealed class ExternalRetailOrderTrackingRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<ExternalRetailOrderTrackingSummary, ExternalRetailOrderTrackingDto>()
            .Map(dest => dest, src => src.ExternalRetailOrderTracking)
            .Map(
                dest => dest.OutDepartmentName,
                src => src.OutDepartment == null ? string.Empty : src.OutDepartment.Name
            )
            .Map(
                dest => dest.InDepartmentName,
                src => src.InDepartment == null ? string.Empty : src.InDepartment.Name
            )
            .Map(
                dest => dest.WorkStepName,
                src => src.RetailOrderWorkStep == null ? string.Empty : src.RetailOrderWorkStep.Name
            )
            .Map(
                dest => dest.EmployeeName,
                src => src.Employee == null ? string.Empty : src.Employee.Name
            );
    }
}
