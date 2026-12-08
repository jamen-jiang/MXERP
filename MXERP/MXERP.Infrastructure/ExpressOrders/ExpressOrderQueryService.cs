using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.ExpressOrders.Queries;
using MXERP.Domain.ExpressOrders;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.ExpressOrders;

/// <summary>
/// 快递单查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 ExpressOrderQueryServiceImpl + ExpressOrderQueryMapper.xml。
/// 详情/按单号查询带出快递单项(Java 用嵌套 select), 分页不返回子项。
/// Java 的 XML 手写 IsDeleted = 0, C# 由全局软删过滤器负责。
/// </remarks>
[ScopedService]
public sealed class ExpressOrderQueryService : IExpressOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public ExpressOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<ExpressOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        ExpressOrder? model = await _context.ExpressOrder
            .Include(x => x.ExpressOrderItems)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return model is null ? null : MapDetail(model);
    }

    /// <inheritdoc />
    public async Task<ExpressOrderDto?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        ExpressOrder? model = await _context.ExpressOrder
            .Include(x => x.ExpressOrderItems)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Number == number, cancellationToken);

        return model is null ? null : MapDetail(model);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExpressOrderDto>> GetPageAsync(GetPageExpressOrdersQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<ExpressOrder> queryable = _context.ExpressOrder
            .WhereIf(!string.IsNullOrWhiteSpace(query.Number), x => x.Number.Contains(query.Number!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.CustomerCode), x => x.CustomerCode.Contains(query.CustomerCode!));

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<ExpressOrderDto> items = await queryable
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .PageBy(query)
            .ProjectToType<ExpressOrderDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ExpressOrderDto>(totalCount, items);
    }

    /// <inheritdoc />
    public async Task<List<string>> GetNumbersByCustomerPONumberAsync(string customerPONumber, CancellationToken cancellationToken = default)
    {
        IQueryable<ExpressOrder> orders = _context.ExpressOrder;
        IQueryable<ExpressOrderItem> items = orders.SelectMany(x => x.ExpressOrderItems);

        return await (from order in orders
                      join item in items on order.Id equals item.ExpressOrderId
                      where item.CustomerPONumber == customerPONumber
                      select order.Number)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync(cancellationToken);
    }

    private static ExpressOrderDto MapDetail(ExpressOrder model)
    {
        ExpressOrderDto dto = model.Adapt<ExpressOrderDto>();
        dto.ExpressOrderItems = [.. model.ExpressOrderItems.OrderBy(x => x.Id).Select(x => x.Adapt<ExpressOrderItemDto>())];

        return dto;
    }
}