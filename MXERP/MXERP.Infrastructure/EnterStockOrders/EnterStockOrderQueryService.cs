using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.EnterStockOrders;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.EnterStockOrders;

/// <summary>
/// 入库单查询服务实现: 对应 Java 侧 EnterStockOrderQueryServiceImpl + 两个 Mapper
/// </summary>
/// <remarks>
/// 主体、产品项、审计日志和产品列表由 <see cref="EnterStockOrderSummary"/> 带出;
/// 关联号(RelationNumber)仍由入库单项关联号查询后在内存中去重拼接。
/// </remarks>
[ScopedService]
public sealed class EnterStockOrderQueryService : IEnterStockOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<EnterStockOrderSummary, EnterStockOrderDto>()
                .Ignore(dest => dest.SkuInfos)
                .Ignore(dest => dest.AuditLogs);
        }
    );

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public EnterStockOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<EnterStockOrderDto?> GetByIdOrNumberAsync(
        long? id,
        string? number,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<EnterStockOrderSummary> queryable = _context.EnterStockOrderSummary;

        // 与 Java 的 choose 一致: 两个都传时命中任一即可, 都没传时返回空
        if (id is > 0 && !number.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x =>
                x.EnterStockOrder.Id == id!.Value || x.EnterStockOrder.Number == number
            );
        }
        else if (id is > 0)
        {
            queryable = queryable.Where(x => x.EnterStockOrder.Id == id!.Value);
        }
        else if (!number.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x => x.EnterStockOrder.Number == number);
        }
        else
        {
            return null;
        }

        EnterStockOrderDto? dto = await queryable
            .ProjectToType<EnterStockOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is not null)
        {
            await FillRelationNumbersAsync([dto], cancellationToken);
        }

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<EnterStockOrderDto>> GetListByIdsAsync(
        IEnumerable<long> ids,
        CancellationToken cancellationToken = default
    )
    {
        List<long> idList = ids?.ToList() ?? [];
        if (idList.Count == 0)
        {
            return [];
        }

        List<EnterStockOrderDto> list = await _context
            .EnterStockOrderSummary.Where(x => idList.Contains(x.EnterStockOrder.Id))
            .OrderByDescending(x => x.EnterStockOrder.CreationTime)
            .ProjectToType<EnterStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillRelationNumbersAsync(list, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EnterStockOrderDto>> GetPageAsync(
        GetPageEnterStockOrdersQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<EnterStockOrderSummary> queryable = _context.EnterStockOrderSummary;

        // 供应商过滤要借产品表: 先把该供应商的产品Id捞出来, 再用 IN 过滤, 与 Java 的 EXISTS + JOIN 等价
        List<long> matchedSpuIds = [];
        if (query.SupplierId is > 0)
        {
            IQueryable<Spu> spus = _context.Spu;
            matchedSpuIds = await spus.Where(x => x.SupplierId == query.SupplierId!.Value)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        queryable = queryable
            .WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.EnterStockOrder.ProductType == query.ProductType
            )
            .WhereIf(
                !query.Number.IsNullOrWhiteSpace(),
                x => x.EnterStockOrder.Number.Contains(query.Number!)
            )
            .WhereIf(
                !query.RelationType.IsNullOrWhiteSpace(),
                x => x.EnterStockOrder.RelationType == query.RelationType
            )
            .WhereIf(
                !query.RelationNumber.IsNullOrWhiteSpace(),
                x =>
                    x.EnterStockOrderItemSummarys.Any(item =>
                        item.EnterStockOrderItem.EnterStockOrderRelations.Any(relation =>
                            relation.RelationNumber == query.RelationNumber
                        )
                    )
            )
            .WhereIf(
                !query.BusinessType.IsNullOrWhiteSpace(),
                x => x.EnterStockOrder.BusinessType == query.BusinessType
            )
            .WhereIf(
                !query.Creator.IsNullOrWhiteSpace(),
                x => x.EnterStockOrder.Creator.Contains(query.Creator!)
            )
            .WhereIf(
                query.CreationTimeStart is not null,
                x => x.EnterStockOrder.CreationTime >= query.CreationTimeStart!.Value
            )
            .WhereIf(
                query.CreationTimeEnd is not null,
                x => x.EnterStockOrder.CreationTime <= query.CreationTimeEnd!.Value
            )
            .WhereIf(
                !query.Status.IsNullOrWhiteSpace(),
                x => x.EnterStockOrder.Status == query.Status
            )
            // Java 用 choose: 传了 status 就等值, 没传就排除 Canceled
            .WhereIf(
                query.Status.IsNullOrWhiteSpace(),
                x => x.EnterStockOrder.Status != nameof(EnterStockOrderStatusEnum.Canceled)
            )
            .WhereIf(
                query.SpuId is > 0,
                x =>
                    x.EnterStockOrderItemSummarys.Any(item =>
                        item.EnterStockOrderItem.SpuId == query.SpuId!.Value
                    )
            )
            .WhereIf(
                query.WarehouseId is > 0,
                x =>
                    x.EnterStockOrderItemSummarys.Any(item =>
                        item.EnterStockOrderItem.WarehouseId == query.WarehouseId!.Value
                    )
            )
            .WhereIf(
                query.SupplierId is > 0,
                x =>
                    x.EnterStockOrderItemSummarys.Any(item =>
                        matchedSpuIds.Contains(item.EnterStockOrderItem.SpuId)
                    )
            );

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<EnterStockOrderDto> list = await queryable
            .OrderByDescending(x => x.EnterStockOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<EnterStockOrderDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);

        await FillRelationNumbersAsync(list, cancellationToken);

        return new PagedResultDto<EnterStockOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<EnterStockOrderItemDto>> GetItemListAsync(
        long enterStockOrderId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .EnterStockOrderItemSummary.Where(x =>
                x.EnterStockOrderItem.EnterStockOrderId == enterStockOrderId
            )
            .OrderBy(x => x.EnterStockOrderItem.Id)
            .ProjectToType<EnterStockOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 回填关联号串
    /// </summary>
    /// <param name="list">入库单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillRelationNumbersAsync(
        List<EnterStockOrderDto> list,
        CancellationToken cancellationToken
    )
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();
        ILookup<long, string> relationNumbers = await BuildRelationNumberLookupAsync(
            ids,
            cancellationToken
        );

        foreach (EnterStockOrderDto dto in list)
        {
            List<string> numbers = relationNumbers[dto.Id].ToList();
            dto.RelationNumber = numbers.Count == 0 ? null : string.Join(" , ", numbers);
        }
    }

    /// <summary>
    /// 按入库单Id汇总关联号(去重)
    /// </summary>
    /// <param name="ids">入库单Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>入库单Id → 关联号集合</returns>
    private async Task<ILookup<long, string>> BuildRelationNumberLookupAsync(
        List<long> ids,
        CancellationToken cancellationToken
    )
    {
        IQueryable<EnterStockOrderItem> items = _context.EnterStockOrderItem.Where(x =>
            ids.Contains(x.EnterStockOrderId)
        );

        IQueryable<EnterStockOrderRelation> relations = _context.EnterStockOrderRelation;

        List<RelationNumberRow> rows = await (
            from item in items
            join relation in relations on item.Id equals relation.EnterStockOrderItemId
            where !string.IsNullOrEmpty(relation.RelationNumber)
            select new RelationNumberRow
            {
                EnterStockOrderId = item.EnterStockOrderId,
                RelationNumber = relation.RelationNumber,
            }
        ).ToListAsync(cancellationToken);

        return rows.DistinctBy(x => (x.EnterStockOrderId, x.RelationNumber))
            .ToLookup(x => x.EnterStockOrderId, x => x.RelationNumber);
    }

    /// <summary>
    /// 关联号查询中间形状
    /// </summary>
    private sealed class RelationNumberRow
    {
        /// <summary>
        /// 入库单Id
        /// </summary>
        public long EnterStockOrderId { get; set; }

        /// <summary>
        /// 关联号
        /// </summary>
        public string RelationNumber { get; set; } = string.Empty;
    }
}
