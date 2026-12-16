using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.PackingSlips.Queries;
using MXERP.Application.Summarys;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.PackingSlips;

/// <summary>
/// 装箱单查询服务: 对应 Java PackingSlipQueryServiceImpl + PackingSlipQueryMapper.xml
/// </summary>
/// <remarks>
/// <para>主表左连接门店取门店代码/名称/城市/地区, 由 PackingSlipSummary 封装, Java XML 里手写的 IsDeleted = 0 由全局软删过滤器负责。</para>
/// <para>排序与 Java 一致: LastModificationTime DESC, CreationTime DESC。</para>
/// </remarks>
[ScopedService]
public sealed class PackingSlipQueryService : IPackingSlipQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public PackingSlipQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<PackingSlipDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.PackingSlipSummary
            .Where(x => x.PackingSlip.Id == id)
            .ProjectToType<PackingSlipDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PackingSlipDto>> GetPageAsync(GetPagePackingSlipsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<PackingSlipSummary> filtered = ApplyFilter(_context.PackingSlipSummary, query);

        long totalCount = await filtered.LongCountAsync(cancellationToken);

        List<PackingSlipDto> items = await filtered
            .OrderByDescending(x => x.PackingSlip.LastModificationTime)
            .ThenByDescending(x => x.PackingSlip.CreationTime)
            .ThenByDescending(x => x.PackingSlip.Id)
            .PageBy(query)
            .ProjectToType<PackingSlipDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<PackingSlipDto>(totalCount, items);
    }

    /// <inheritdoc />
    public async Task<List<PackingSlipDto>> GetListAsync(PackingSlipQueryRequest query, CancellationToken cancellationToken = default)
    {
        IQueryable<PackingSlipSummary> filtered = ApplyFilter(_context.PackingSlipSummary, query);

        return await filtered
            .OrderByDescending(x => x.PackingSlip.LastModificationTime)
            .ThenByDescending(x => x.PackingSlip.CreationTime)
            .ThenByDescending(x => x.PackingSlip.Id)
            .ProjectToType<PackingSlipDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 应用查询条件: 与 Java PackingSlipQueryMapper 的 Where 段一一对应
    /// </summary>
    private static IQueryable<PackingSlipSummary> ApplyFilter(IQueryable<PackingSlipSummary> source, PackingSlipQueryRequest query)
    {
        IQueryable<PackingSlipSummary> filtered = source;

        List<long> uniqueIds = [];
        foreach (string item in query.UniqueKeys ?? [])
        {
            if (long.TryParse(item, out long id))
            {
                uniqueIds.Add(id);
            }
        }

        filtered = filtered.WhereIf(uniqueIds.Count > 0, x => uniqueIds.Contains(x.PackingSlip.Id));

        filtered = filtered
            .WhereIf(!query.OrderNumber.IsNullOrWhiteSpace(), x => x.PackingSlip.OrderNumber.Contains(query.OrderNumber!))
            .WhereIf(!query.CustomerOrderNumber.IsNullOrWhiteSpace(), x => x.PackingSlip.CustomerOrderNumber.Contains(query.CustomerOrderNumber!))
            .WhereIf(!query.StoreCityCode.IsNullOrWhiteSpace(), x => x.Store != null && x.Store.CityCode != null && x.Store.CityCode.Contains(query.StoreCityCode!))
            .WhereIf(!query.SalesLensCodeR.IsNullOrWhiteSpace(), x => x.PackingSlip.SalesLensCodeR.Contains(query.SalesLensCodeR!))
            .WhereIf(!query.SalesLensCodeL.IsNullOrWhiteSpace(), x => x.PackingSlip.SalesLensCodeL.Contains(query.SalesLensCodeL!))
            .WhereIf(query.StoreId.HasValue && query.StoreId.Value > 0, x => x.PackingSlip.StoreId == query.StoreId!.Value)
            .WhereIf(query.CreationTimeStart.HasValue, x => x.PackingSlip.CreationTime >= query.CreationTimeStart!.Value)
            .WhereIf(query.CreationTimeEnd.HasValue, x => x.PackingSlip.CreationTime <= query.CreationTimeEnd!.Value);

        return filtered;
    }
}
