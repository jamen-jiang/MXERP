using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.PackingSlips.Queries;
using MXERP.Domain.PackingSlips;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using PackingSlipEntity = MXERP.Domain.PackingSlips.PackingSlip;
using StoreEntity = MXERP.Domain.Stores.Store;

namespace MXERP.Infrastructure.PackingSlips;

/// <summary>
/// 装箱单查询服务: 对应 Java PackingSlipQueryServiceImpl + PackingSlipQueryMapper.xml
/// </summary>
/// <remarks>
/// <para>主表左连接门店取门店代码/名称/城市/地区, Java XML 里手写的 IsDeleted = 0 由全局软删过滤器负责。</para>
/// <para>排序与 Java 一致: UpdatedOn DESC, CreatedOn DESC。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class PackingSlipQueryService : IPackingSlipQueryService
{
    private readonly IReadOnlyRepository<PackingSlipEntity> _packingSlipRepository;
    private readonly IReadOnlyRepository<StoreEntity> _storeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipRepository">装箱单只读仓储</param>
    /// <param name="storeRepository">门店只读仓储</param>
    public PackingSlipQueryService(
        IReadOnlyRepository<PackingSlipEntity> packingSlipRepository,
        IReadOnlyRepository<StoreEntity> storeRepository)
    {
        _packingSlipRepository = packingSlipRepository;
        _storeRepository = storeRepository;
    }

    /// <inheritdoc />
    public async Task<PackingSlipDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await BuildJoinQueryAsync())
            .Where(x => x.PackingSlip.Id == id)
            .ProjectToType<PackingSlipDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PackingSlipDto>> GetPageAsync(GetPagePackingSlipsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<PackingSlipJoinShape> filtered = ApplyFilter(await BuildJoinQueryAsync(), query);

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
        IQueryable<PackingSlipJoinShape> filtered = ApplyFilter(await BuildJoinQueryAsync(), query);

        return await filtered
            .OrderByDescending(x => x.PackingSlip.LastModificationTime)
            .ThenByDescending(x => x.PackingSlip.CreationTime)
            .ThenByDescending(x => x.PackingSlip.Id)
            .ProjectToType<PackingSlipDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 拼装主表与门店的左连接查询
    /// </summary>
    private async Task<IQueryable<PackingSlipJoinShape>> BuildJoinQueryAsync()
    {
        IQueryable<PackingSlipEntity> packingSlips = await _packingSlipRepository.GetQueryableAsync();
        IQueryable<StoreEntity> stores = await _storeRepository.GetQueryableAsync();

        return from packingSlip in packingSlips
               join store in stores on packingSlip.StoreId equals store.Id into storeJoin
               from store in storeJoin.DefaultIfEmpty()
               select new PackingSlipJoinShape
               {
                   PackingSlip = packingSlip,
                   Store = store,
               };
    }

    /// <summary>
    /// 应用查询条件: 与 Java PackingSlipQueryMapper 的 Where 段一一对应
    /// </summary>
    private static IQueryable<PackingSlipJoinShape> ApplyFilter(IQueryable<PackingSlipJoinShape> source, PackingSlipQueryRequest query)
    {
        IQueryable<PackingSlipJoinShape> filtered = source;

        if (query.UniqueValues is { Count: > 0 })
        {
            List<long> uniqueValues = query.UniqueValues;
            filtered = filtered.Where(x => uniqueValues.Contains(x.PackingSlip.Id));
        }

        filtered = filtered
            .WhereIf(!string.IsNullOrWhiteSpace(query.OrderNumber), x => x.PackingSlip.OrderNumber.Contains(query.OrderNumber!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.CustomerOrderNumber), x => x.PackingSlip.CustomerOrderNumber.Contains(query.CustomerOrderNumber!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.StoreCityCode), x => x.Store != null && x.Store.CityCode != null && x.Store.CityCode.Contains(query.StoreCityCode!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.SalesLensCodeR), x => x.PackingSlip.SalesLensCodeR.Contains(query.SalesLensCodeR!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.SalesLensCodeL), x => x.PackingSlip.SalesLensCodeL.Contains(query.SalesLensCodeL!))
            .WhereIf(query.StoreId.HasValue && query.StoreId.Value > 0, x => x.PackingSlip.StoreId == query.StoreId!.Value)
            .WhereIf(query.CreatedOnStart.HasValue, x => x.PackingSlip.CreationTime >= query.CreatedOnStart!.Value)
            .WhereIf(query.CreatedOnEnd.HasValue, x => x.PackingSlip.CreationTime <= query.CreatedOnEnd!.Value);

        return filtered;
    }
}
