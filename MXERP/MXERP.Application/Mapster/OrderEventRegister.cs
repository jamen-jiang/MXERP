using Mapster;
using MXERP.Application.OrderEvents.Queries;
using MXERP.Application.Summarys;

using MXERP.Application.OrderEvents;

namespace MXERP.Application.Mapster;

/// <summary>
/// 订单事件查询映射: 把 <see cref="OrderEventSummary"/> 的嵌套集合摊平成 <see cref="OrderEventDto"/>
/// <para>部门由 <see cref="MXERP.Application.Mapster.DepartmentRegister"/> 的 DepartmentSummary→DepartmentDto 规则投影;
/// 事件项公司由 CompanyRegister 的 CompanySummary→CompanyDto 规则投影, 排序与 Java 侧 OrderEventQueryMapper.xml 对齐。</para>
/// </summary>
public sealed class OrderEventRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        // 主表: 标量来自内嵌 OrderEvent 实体; 事件项按 Java 侧 ORDER BY i.Id 排序; 部门保持视图默认顺序(与 Java 一致)
        config
            .ForType<OrderEventSummary, OrderEventDto>()
            .Map(dto => dto, domain => domain.OrderEvent)
            .Map(dto => dto.Departments, domain => domain.Departments)
            .Map(dto => dto.OrderEventItems, domain => domain.OrderEventItemSummarys);

        // 事件项: 标量字段来自内嵌 OrderEventItem 实体; 公司按 Java 侧 ORDER BY c.CreationTime DESC 再按 Id DESC 排序
        config
            .ForType<OrderEventItemSummary, OrderEventItemDto>()
            .Map(dto => dto, domain => domain.OrderEventItem)
            .Map(dto => dto.Companies, domain => domain.Companies);
    }
}
