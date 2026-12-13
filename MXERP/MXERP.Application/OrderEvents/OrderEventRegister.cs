using Mapster;
using MXERP.Application.OrderEvents.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.OrderEvents;

/// <summary>
/// 订单事件查询映射: 把 <see cref="OrderEventSummary"/> 的嵌套集合摊平成 <see cref="OrderEventDto"/>
/// <para>部门由 <see cref="MXERP.Application.Departments.DepartmentRegister"/> 的 DepartmentSummary→DepartmentDto 规则投影;
/// 事件项公司由 CompanyRegister 的 CompanySummary→CompanyDto 规则投影, 排序与 Java 侧 OrderEventQueryMapper.xml 对齐。</para>
/// </summary>
public sealed class OrderEventRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        // 事件项: 标量字段来自内嵌 OrderEventItem 实体; 公司按 Java 侧 ORDER BY c.CreationTime DESC 再按 Id DESC 排序
        config.ForType<OrderEventItemSummary, OrderEventItemDto>()
            .Map(dest => dest.Id, src => src.OrderEventItem.Id)
            .Map(dest => dest.OrderEventId, src => src.OrderEventItem.OrderEventId)
            .Map(dest => dest.To, src => src.OrderEventItem.To)
            .Map(dest => dest.Cc, src => src.OrderEventItem.Cc)
            .Map(dest => dest.Remark, src => src.OrderEventItem.Remark)
            .Map(
                dest => dest.Companies,
                src => src.Companies.OrderByDescending(x => x.Company.CreationTime).ThenByDescending(x => x.Company.Id));

        // 主表: 标量来自内嵌 OrderEvent 实体; 事件项按 Java 侧 ORDER BY i.Id 排序; 部门保持视图默认顺序(与 Java 一致)
        config.ForType<OrderEventSummary, OrderEventDto>()
            .Map(dest => dest.Id, src => src.OrderEvent.Id)
            .Map(dest => dest.OrderType, src => src.OrderEvent.OrderType)
            .Map(dest => dest.OrderStatus, src => src.OrderEvent.OrderStatus)
            .Map(dest => dest.To, src => src.OrderEvent.To)
            .Map(dest => dest.Cc, src => src.OrderEvent.Cc)
            .Map(dest => dest.Subject, src => src.OrderEvent.Subject)
            .Map(dest => dest.Template, src => src.OrderEvent.Template)
            .Map(dest => dest.Remark, src => src.OrderEvent.Remark)
            .Map(dest => dest.CreatorId, src => src.OrderEvent.CreatorId)
            .Map(dest => dest.Creator, src => src.OrderEvent.Creator)
            .Map(dest => dest.CreationTime, src => src.OrderEvent.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.OrderEvent.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.OrderEvent.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.OrderEvent.LastModificationTime)
            .Map(dest => dest.Departments, src => src.Departments)
            .Map(dest => dest.OrderEventItems, src => src.OrderEventItemViews.OrderBy(x => x.OrderEventItem.Id));
    }
}