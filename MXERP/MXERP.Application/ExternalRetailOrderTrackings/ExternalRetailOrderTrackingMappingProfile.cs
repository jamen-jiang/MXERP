using Mapster;
using MXERP.Application.ExternalRetailOrderTrackings.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.ExternalRetailOrderTrackings;

/// <summary>
/// 外部散镜订单跟踪查询映射: 把「跟踪左连接出部门/入部门/工序/员工」的视图摊平成 <see cref="ExternalRetailOrderTrackingDto"/>
/// <para>部门/工序/员工缺失时名称为空串, 与 Java 侧 Mapper 的 IFNULL 语义一致。</para>
/// </summary>
public sealed class ExternalRetailOrderTrackingMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<ExternalRetailOrderTrackingView, ExternalRetailOrderTrackingDto>()
            .Map(dest => dest.Id, src => src.ExternalRetailOrderTracking.Id)
            .Map(dest => dest.OutDepartmentId, src => src.ExternalRetailOrderTracking.OutDepartmentId)
            .Map(dest => dest.OutDepartmentName, src => src.OutDepartment == null ? string.Empty : src.OutDepartment.Name)
            .Map(dest => dest.InDepartmentId, src => src.ExternalRetailOrderTracking.InDepartmentId)
            .Map(dest => dest.InDepartmentName, src => src.InDepartment == null ? string.Empty : src.InDepartment.Name)
            .Map(dest => dest.WorkStepId, src => src.ExternalRetailOrderTracking.WorkStepId)
            .Map(dest => dest.WorkStepName, src => src.RetailOrderWorkStep == null ? string.Empty : src.RetailOrderWorkStep.Name)
            .Map(dest => dest.Reason, src => src.ExternalRetailOrderTracking.Reason)
            .Map(dest => dest.ExternalRetailOrderNumber, src => src.ExternalRetailOrderTracking.ExternalRetailOrderNumber)
            .Map(dest => dest.EmployeeId, src => src.ExternalRetailOrderTracking.EmployeeId)
            .Map(dest => dest.EmployeeName, src => src.Employee == null ? string.Empty : src.Employee.Name)
            .Map(dest => dest.CreatorId, src => src.ExternalRetailOrderTracking.CreatorId)
            .Map(dest => dest.Creator, src => src.ExternalRetailOrderTracking.Creator)
            .Map(dest => dest.CreationTime, src => src.ExternalRetailOrderTracking.CreationTime);
    }
}
