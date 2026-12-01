using Mapster;
using MXERP.Application.Routings.Queries;
using MXERP.Domain.Routings;
using Snow.ObjectMapping;

namespace MXERP.Infrastructure.Routings;

/// <summary>
/// 工艺路线查询映射
/// </summary>
public sealed class RoutingMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<Routing, RoutingDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Code, src => src.Code)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Disabled, src => src.Disabled)
            .Map(dest => dest.Remark, src => src.Remark)
            .Map(dest => dest.RoutingSteps, src => new List<RoutingStepDto>())
            .Map(dest => dest.CreatorId, src => src.CreatorId)
            .Map(dest => dest.Creator, src => src.Creator)
            .Map(dest => dest.CreationTime, src => src.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.LastModificationTime);

        config.ForType<RoutingStepJoinShape, RoutingStepDto>()
            .Map(dest => dest.Id, src => src.RoutingStep.Id)
            .Map(dest => dest.RoutingId, src => src.RoutingStep.RoutingId)
            .Map(dest => dest.Sequence, src => src.RoutingStep.Sequence)
            .Map(dest => dest.WorkStepId, src => src.RoutingStep.WorkStepId)
            .Map(dest => dest.WorkStepCode, src => src.WorkStep == null ? string.Empty : src.WorkStep.Code)
            .Map(dest => dest.WorkStepName, src => src.WorkStep == null ? string.Empty : src.WorkStep.Name)
            .Map(dest => dest.DepartmentId, src => src.WorkStep == null ? (long?)null : src.WorkStep.DepartmentId)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? string.Empty : src.Department.Name)
            .Map(dest => dest.IsMust, src => src.RoutingStep.IsMust)
            .Map(dest => dest.TimeInMins, src => src.RoutingStep.TimeInMins)
            .Map(dest => dest.Remark, src => src.RoutingStep.Remark);
    }
}
