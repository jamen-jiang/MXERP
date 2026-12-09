using Mapster;
using MXERP.Application.OrderEvents.Queries;
using MXERP.Domain.OrderEvents;
using Snow.ObjectMapping;

namespace MXERP.Application.OrderEvents;

/// <summary>
/// 订单事件查询映射: 把订单事件实体摊平成 <see cref="OrderEventDto"/>, 把事件项实体摊平成 <see cref="OrderEventItemDto"/>
/// <para>Departments / OrderEventItems / Companies 集合由 OrderEventQueryService 批量回填, 这里忽略。</para>
/// </summary>
public sealed class OrderEventMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<OrderEvent, OrderEventDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.OrderType, src => src.OrderType)
            .Map(dest => dest.OrderStatus, src => src.OrderStatus)
            .Map(dest => dest.To, src => src.To)
            .Map(dest => dest.Cc, src => src.Cc)
            .Map(dest => dest.Subject, src => src.Subject)
            .Map(dest => dest.Template, src => src.Template)
            .Map(dest => dest.Remark, src => src.Remark)
            .Map(dest => dest.CreatorId, src => src.CreatorId)
            .Map(dest => dest.Creator, src => src.Creator)
            .Map(dest => dest.CreationTime, src => src.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.LastModificationTime)
            .Ignore(dest => dest.Departments)
            .Ignore(dest => dest.OrderEventItems)
            .Ignore(dest => dest.DepartmentIds);

        config.ForType<OrderEventItem, OrderEventItemDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.OrderEventId, src => src.OrderEventId ?? 0L)
            .Map(dest => dest.To, src => src.To)
            .Map(dest => dest.Cc, src => src.Cc)
            .Map(dest => dest.Remark, src => src.Remark)
            .Ignore(dest => dest.Companies)
            .Ignore(dest => dest.CompanyIds);
    }
}