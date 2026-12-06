using Microsoft.EntityFrameworkCore;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Application.Statistics.Queries;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.Companies;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Statistics;

/// <summary>
/// 统计分析查询服务
/// </summary>
/// <remarks>
/// <para>对齐 Java 侧 BulkOrderQueryServiceImpl.getEveryDayQty(): 时间窗为当天 00:00 至 23:59:59,
/// 按公司组别统计来单量, SMD 公司单独一条。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class StatisticsQueryService : IStatisticsQueryService
{
    /// <summary>
    /// SMD 公司Id, 与 Java 侧一致
    /// </summary>
    private const long SmdCompanyId = 349L;

    private readonly IReadOnlyRepository<BulkOrder> _bulkOrderRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderRepository">批发订单仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    public StatisticsQueryService(
        IReadOnlyRepository<BulkOrder> bulkOrderRepository,
        IReadOnlyRepository<Company> companyRepository)
    {
        _bulkOrderRepository = bulkOrderRepository;
        _companyRepository = companyRepository;
    }

    /// <inheritdoc />
    public async Task<List<EveryDayOrderQtyDto>> GetBulkOrderEveryDayQtyAsync(CancellationToken cancellationToken = default)
    {
        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(1).AddTicks(-1);
        IQueryable<BulkOrder> orderQueryable = await _bulkOrderRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();

        double overseas = await SumQtyByGroupAsync(orderQueryable, companyQueryable, nameof(CompanyGroupEnum.Overseas), start, end, cancellationToken);
        double sea = await SumQtyByGroupAsync(orderQueryable, companyQueryable, nameof(CompanyGroupEnum.Sea), start, end, cancellationToken);
        double other = await SumQtyExcludeGroupsAsync(orderQueryable, companyQueryable, [nameof(CompanyGroupEnum.Overseas), nameof(CompanyGroupEnum.Sea)], start, end, cancellationToken);
        double smd = await SumQtyByCompanyAsync(orderQueryable, SmdCompanyId, start, end, cancellationToken);
        double domestic = await SumQtyByGroupAsync(orderQueryable, companyQueryable, nameof(CompanyGroupEnum.Domestic), start, end, cancellationToken);
        string smdName = await companyQueryable.Where(x => x.Id == SmdCompanyId).Select(x => x.Code).FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        return
        [
            new EveryDayOrderQtyDto { Name = "海外", Group = nameof(CompanyGroupEnum.Overseas), Value = overseas },
            new EveryDayOrderQtyDto { Name = "东南亚", Group = nameof(CompanyGroupEnum.Sea), Value = sea },
            new EveryDayOrderQtyDto { Name = "其他分工厂", Group = nameof(CompanyGroupEnum.Other), Value = other },
            new EveryDayOrderQtyDto { Name = smdName, CompanyId = SmdCompanyId, Value = smd },
            new EveryDayOrderQtyDto { Name = "国内", Group = nameof(CompanyGroupEnum.Domestic), Value = domestic },
        ];
    }

    /// <summary>
    /// 按公司组别统计来单量(排除 SMD 公司)
    /// </summary>
    private static async Task<double> SumQtyByGroupAsync(
        IQueryable<BulkOrder> orderQueryable,
        IQueryable<Company> companyQueryable,
        string groupName,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken)
    {
        double? value = await (from order in orderQueryable
                               join company in companyQueryable on order.CompanyId equals company.Id
                               where order.CreationTime >= start
                                   && order.CreationTime <= end
                                   && company.Group == groupName
                                   && company.Id != SmdCompanyId
                               select (double?)order.Qty).SumAsync(cancellationToken);
        return value ?? 0d;
    }

    /// <summary>
    /// 排除指定组别与 SMD 公司后的来单量
    /// </summary>
    private static async Task<double> SumQtyExcludeGroupsAsync(
        IQueryable<BulkOrder> orderQueryable,
        IQueryable<Company> companyQueryable,
        IReadOnlyCollection<string> excludeGroups,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken)
    {
        List<string> groups = [.. excludeGroups];
        double? value = await (from order in orderQueryable
                               join company in companyQueryable on order.CompanyId equals company.Id
                               where order.CreationTime >= start
                                   && order.CreationTime <= end
                                   && company.Id != SmdCompanyId
                                   && company.Group != null
                                   && !groups.Contains(company.Group)
                               select (double?)order.Qty).SumAsync(cancellationToken);
        return value ?? 0d;
    }

    /// <summary>
    /// 按公司Id统计来单量
    /// </summary>
    private static async Task<double> SumQtyByCompanyAsync(
        IQueryable<BulkOrder> orderQueryable,
        long companyId,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken)
    {
        double? value = await orderQueryable
            .Where(x => x.CreationTime >= start && x.CreationTime <= end && x.CompanyId == companyId)
            .Select(x => (double?)x.Qty)
            .SumAsync(cancellationToken);
        return value ?? 0d;
    }
}
