using Mapster;
using MXERP.Application.ExternalRetailOrderTrackings.Queries;
using Snow.ObjectMapping;

namespace MXERP.Application.ExternalRetailOrderTrackings;

/// <summary>
/// 外部散镜订单跟踪查询映射: 把「跟踪左连接出部门/入部门/工序/员工」的中间形状摊平成 <see cref="ExternalRetailOrderTrackingDto"/>
/// <para>部门/工序/员工缺失时名称为空串, 与 Java 侧 Mapper 的 IFNULL 语义一致。</para>
/// </summary>
public sealed class ExternalRetailOrderTrackingMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<ExternalRetailOrderTrackingJoinShape, ExternalRetailOrderTrackingDto>()
            .Map(dest => dest.Id, src => src.Tracking.Id)
            .Map(dest => dest.OutDepartmentId, src => src.Tracking.OutDepartmentId)
            .Map(dest => dest.OutDepartmentName, src => src.OutDepartment == null ? string.Empty : src.OutDepartment.Name)
            .Map(dest => dest.InDepartmentId, src => src.Tracking.InDepartmentId)
            .Map(dest => dest.InDepartmentName, src => src.InDepartment == null ? string.Empty : src.InDepartment.Name)
            .Map(dest => dest.WorkStepId, src => src.Tracking.WorkStepId)
            .Map(dest => dest.WorkStepName, src => src.WorkStep == null ? string.Empty : src.WorkStep.Name)
            .Map(dest => dest.Reason, src => src.Tracking.Reason)
            .Map(dest => dest.ExternalRetailOrderNumber, src => src.Tracking.ExternalRetailOrderNumber)
            .Map(dest => dest.EmployeeId, src => src.Tracking.EmployeeId)
            .Map(dest => dest.EmployeeName, src => src.Employee == null ? string.Empty : src.Employee.Name)
            .Map(dest => dest.CreatorId, src => src.Tracking.CreatorId)
            .Map(dest => dest.Creator, src => src.Tracking.Creator)
            .Map(dest => dest.CreationTime, src => src.Tracking.CreationTime);
    }
}
