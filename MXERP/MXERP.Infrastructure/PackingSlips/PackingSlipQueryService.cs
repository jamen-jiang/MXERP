using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.PackingSlips.Queries;
using MXERP.Application.Views;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.PackingSlips;

/// <summary>
/// 装箱单查询服务: 对应 Java PackingSlipQueryServiceImpl + PackingSlipQueryMapper.xml
/// </summary>
/// <remarks>
/// <para>主表左连接门店取门店代码/名称/城市/地区, 由 PackingSlipView 封装, Java XML 里手写的 IsDeleted = 0 由全局软删过滤器负责。</para>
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
        return await _context.PackingSlipView
            .Where(x => x.PackingSlip.Id == id)
            .ProjectToType<PackingSlipDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PackingSlipDto>> GetPageAsync(GetPagePackingSlipsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<PackingSlipView> filtered = ApplyFilter(_context.PackingSlipView, query);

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
        IQueryable<PackingSlipView> filtered = ApplyFilter(_context.PackingSlipView, query);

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
    private static IQueryable<PackingSlipView> ApplyFilter(IQueryable<PackingSlipView> source, PackingSlipQueryRequest query)
    {
        IQueryable<PackingSlipView> filtered = source;

        filtered = filtered.WhereIf(query.UniqueValues is { Count: > 0 }, x => query.UniqueValues!.Contains(x.PackingSlip.Id));

        filtered = filtered
            .WhereIf(!string.IsNullOrWhiteSpace(query.OrderNumber), x => x.PackingSlip.OrderNumber.Contains(query.OrderNumber!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.CustomerOrderNumber), x => x.PackingSlip.CustomerOrderNumber.Contains(query.CustomerOrderNumber!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.StoreCityCode), x => x.Store != null && x.Store.CityCode != null && x.Store.CityCode.Contains(query.StoreCityCode!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.SalesLensCodeR), x => x.PackingSlip.SalesLensCodeR.Contains(query.SalesLensCodeR!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.SalesLensCodeL), x => x.PackingSlip.SalesLensCodeL.Contains(query.SalesLensCodeL!))
            .WhereIf(query.StoreId.HasValue && query.StoreId.Value > 0, x => x.PackingSlip.StoreId == query.StoreId!.Value)
            .WhereIf(query.CreationTimeStart.HasValue, x => x.PackingSlip.CreationTime >= query.CreationTimeStart!.Value)
            .WhereIf(query.CreationTimeEnd.HasValue, x => x.PackingSlip.CreationTime <= query.CreationTimeEnd!.Value);

        return filtered;
    }
}
