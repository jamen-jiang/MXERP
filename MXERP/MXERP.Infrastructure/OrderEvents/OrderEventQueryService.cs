using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.OrderEvents.Queries;
using MXERP.Application.Summarys;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.OrderEvents;

/// <summary>
/// 订单事件查询服务实现: 对应 Java 侧 OrderEventQueryServiceImpl + OrderEventQueryMapper.xml
/// <para>Java 用 MyBatis 的嵌套 collection(eager) 一次性拉出 departments / orderEventItems / companies;
/// C# 侧由 <see cref="MXERPReadOnlyDbContext.OrderEventSummary"/> 一次性带出三层集合:
/// 部门用 DepartmentRegister 的 DepartmentSummary→DepartmentDto 规则,
/// 事件项公司用 CompanyRegister 的 CompanySummary→CompanyDto 规则(与 DepartmentQueryService/CompanyQueryService 同一套映射)。</para>
/// <para>Java XML 里每处 AND IsDeleted = 0 由 Snow 的全局软删过滤器负责, 这里不重复。</para>
/// </summary>
[ScopedService]
public class OrderEventQueryService : IOrderEventQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<OrderEventSummary, OrderEventDto>().Ignore(dest => dest.OrderEventItems);
        }
    );

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public OrderEventQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<OrderEventDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .OrderEventSummary.Where(x => x.OrderEvent.Id == id)
            .ProjectToType<OrderEventDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<OrderEventDto>> GetPageAsync(
        GetPageOrderEventsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<OrderEventSummary> orderEvents = _context.OrderEventSummary;

        // 与 Java 侧 getPage 一致: 无过滤条件, ORDER BY e.CreationTime DESC
        int totalCount = await orderEvents.CountAsync(cancellationToken);

        List<OrderEventDto> items = await orderEvents
            .OrderByDescending(x => x.OrderEvent.CreationTime)
            .ThenByDescending(x => x.OrderEvent.Id)
            .PageBy(query)
            .ProjectToType<OrderEventDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<OrderEventDto>(totalCount, items);
    }
}
