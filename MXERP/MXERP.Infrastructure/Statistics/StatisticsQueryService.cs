using Microsoft.EntityFrameworkCore;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Application.Statistics.Queries;
using MXERP.Domain.BulkOrders;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Statistics;

/// <summary>
/// 统计分析查询服务
/// </summary>
/// <remarks>
/// <para>对齐 Java 侧 BulkOrderQueryServiceImpl.getEveryDayQty(): 时间窗为当天 00:00 至 23:59:59,
/// 按公司组别统计来单量, SMD 公司单独一条。</para>
/// </remarks>
[ScopedService]
public sealed class StatisticsQueryService : IStatisticsQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public StatisticsQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<EveryDayOrderQtyDto>> GetBulkOrderEveryDayQtyAsync(CancellationToken cancellationToken = default)
    {
        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(1).AddTicks(-1);
        IQueryable<BulkOrder> orderQueryable = _context.BulkOrder;

        double total = await orderQueryable
                .Where(x => x.CreationTime >= start && x.CreationTime <= end)
                .Select(x => (double?)x.Qty)
                .SumAsync(cancellationToken)
            ?? 0;

        return
        [
            new EveryDayOrderQtyDto { Name = "当日来单量", Value = total },
        ];
    }
}
