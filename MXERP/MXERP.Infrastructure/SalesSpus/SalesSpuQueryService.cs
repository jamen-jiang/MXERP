using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Dtos;
using MXERP.Application.SalesSpus.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Routings;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Warehouses;
using MXERP.Domain.WorkSteps;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SalesSpus;

/// <summary>
/// 销售产品查询服务实现: 对应 Java 侧 SalesSpuQueryServiceImpl + SalesSpuQueryMapper.xml
/// <para>主表、公司币种、分配项、工序和附件统一从 SalesSpuSummary 读取; 路线按主表Id批量回填。</para>
/// </summary>
[ScopedService]
public sealed class SalesSpuQueryService : ISalesSpuQueryService
{
    private readonly MXERPReadOnlyDbContext _context;
    private readonly TypeAdapterConfig _mapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<SalesSpuSummary, SalesSpuDto>()
                .Ignore(dest => dest.SalesSpuAssignItems)
                .Ignore(dest => dest.SalesSpuWorkSteps);
        }
    );

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public SalesSpuQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<SalesSpuDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        SalesSpuDto? dto = await _context
            .SalesSpuSummary.Where(x => x.SalesSpu.Id == id)
            .ProjectToType<SalesSpuDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillRoutingsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<SalesSpuDto?> GetByProductTypeAndCustomerGroupIdAndCodeAsync(
        string productType,
        long customerGroupId,
        string code,
        CancellationToken cancellationToken = default
    )
    {
        SalesSpuDto? dto = await _context
            .SalesSpuSummary.Where(x =>
                x.SalesSpu.ProductType == productType
                && x.SalesSpu.CustomerGroupId == customerGroupId
                && x.SalesSpu.Code == code
            )
            .ProjectToType<SalesSpuDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillRoutingsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SalesSpuDto>> GetPageAsync(
        GetPageSalesSpusQuery query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        var queryable = _context.SalesSpuSummary;
        IQueryable<SalesSpuSummary> filtered = queryable
            .WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.SalesSpu.ProductType == query.ProductType!
            )
            .WhereIf(
                query.CustomerGroupId.HasValue && query.CustomerGroupId.Value > 0,
                x => x.SalesSpu.CustomerGroupId == query.CustomerGroupId!.Value
            )
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.SalesSpu.Code.Contains(query.Code!));

        IQueryable<SalesSpuAssignItem> assignItems = _context.SalesSpuAssignItem;
        filtered = filtered
            .WhereIf(
                query.SpuId.HasValue && query.SpuId.Value > 0,
                x =>
                    assignItems.Any(a =>
                        a.SalesSpuId == x.SalesSpu.Id && a.SpuId == query.SpuId.GetValueOrDefault()
                    )
            )
            .WhereIf(
                query.WarehouseId.HasValue && query.WarehouseId.Value > 0,
                x =>
                    assignItems.Any(a =>
                        a.SalesSpuId == x.SalesSpu.Id
                        && a.WarehouseId == query.WarehouseId.GetValueOrDefault()
                    )
            );

        long totalCount = await filtered.LongCountAsync(cancellationToken);

        List<SalesSpuDto> dtos = await filtered
            .OrderByDescending(x => x.SalesSpu.CreationTime)
            .ThenByDescending(x => x.SalesSpu.Id)
            .PageBy(query)
            .ProjectToType<SalesSpuDto>(_mapsterConfig)
            .ToListAsync(cancellationToken);

        await FillChildrenAsync(dtos, cancellationToken);
        await FillRoutingsAsync(dtos, cancellationToken);
        return new PagedResultDto<SalesSpuDto>(totalCount, dtos);
    }

    /// <inheritdoc />
    public async Task<List<SalesSpuDto>> GetListAsync(
        GetSalesSpusQuery query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        List<long> ids = query.ParseIds();
        List<string> codes = query.ParseCodes();

        var queryable = _context.SalesSpuSummary;
        IQueryable<SalesSpuSummary> filtered = queryable
            .WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.SalesSpu.ProductType == query.ProductType!
            )
            .WhereIf(
                query.CustomerGroupId.HasValue && query.CustomerGroupId.Value > 0,
                x => x.SalesSpu.CustomerGroupId == query.CustomerGroupId!.Value
            );

        bool hasIds = ids.Count > 0;
        filtered = filtered.WhereIf(
            !query.Code.IsNullOrWhiteSpace(),
            x => x.SalesSpu.Code.Contains(query.Code!) || (hasIds && ids.Contains(x.SalesSpu.Id))
        );

        List<SalesSpuDto> dtos = await filtered
            .OrderByDescending(x => ids.Contains(x.SalesSpu.Id))
            .ThenBy(x => x.SalesSpu.Code)
            .ProjectToType<SalesSpuDto>()
            .ToListAsync(cancellationToken);

        await FillRoutingsAsync(dtos, cancellationToken);
        return dtos;
    }

    /// <inheritdoc />
    public async Task<List<ComboBoxItemDto>> GetComboBoxItemsAsync(
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<SalesSpu> salesSpus = _context.SalesSpu;

        return await salesSpus
            .Select(x => x.Code)
            .Distinct()
            .OrderBy(x => x)
            .Select(x => new ComboBoxItemDto { Value = x, Label = x })
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SalesSpuSpecificInfoDto>> GetSpecificInfosAsync(
        IReadOnlyCollection<long> ids,
        CancellationToken cancellationToken = default
    )
    {
        if (ids.Count == 0)
        {
            return [];
        }

        List<long> idList = [.. ids];

        List<SalesSpuSpecificInfoDto> items = await _context
            .SalesSpuSpecificInfoSummary.Where(x => idList.Contains(x.SalesSpu.Id))
            .OrderBy(x => x.SalesSpu.Code)
            .ThenBy(x => x.SalesSpuAssignItem.Sequence)
            .ProjectToType<SalesSpuSpecificInfoDto>()
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
        {
            return items;
        }

        List<long> salesSpuIds = [.. items.Select(x => x.SalesSpuId).Distinct()];
        Dictionary<long, List<SalesSpuWorkStepDto>> workSteps = await GetWorkStepsAsync(
            salesSpuIds,
            cancellationToken
        );
        foreach (SalesSpuSpecificInfoDto item in items)
        {
            item.SalesSpuWorkSteps = workSteps.TryGetValue(
                item.SalesSpuId,
                out List<SalesSpuWorkStepDto>? steps
            )
                ? steps
                : [];
        }

        return items;
    }

    /// <summary>
    /// 批量回填分配项与工序
    /// </summary>
    /// <param name="dtos">销售产品响应</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillChildrenAsync(
        List<SalesSpuDto> dtos,
        CancellationToken cancellationToken
    )
    {
        if (dtos.Count == 0)
        {
            return;
        }

        List<long> salesSpuIds = [.. dtos.Select(x => x.Id).Distinct()];
        List<SalesSpuAssignItemSummary> assignItems = await _context
            .SalesSpuAssignItemSummary.Where(x =>
                salesSpuIds.Contains(x.SalesSpuAssignItem.SalesSpuId)
            )
            .OrderBy(x => x.SalesSpuAssignItem.Sequence)
            .ToListAsync(cancellationToken);
        List<SalesSpuWorkStepSummary> workSteps = await _context
            .SalesSpuWorkStepSummary.Where(x => salesSpuIds.Contains(x.SalesSpuWorkStep.SalesSpuId))
            .OrderBy(x => x.WorkStep == null ? 0 : x.WorkStep.Sequence)
            .ToListAsync(cancellationToken);

        ILookup<long?, SalesSpuAssignItemDto> assignLookup = assignItems
            .Adapt<List<SalesSpuAssignItemDto>>()
            .ToLookup(x => x.SalesSpuId);
        ILookup<long, SalesSpuWorkStepDto> workStepLookup = workSteps
            .Adapt<List<SalesSpuWorkStepDto>>()
            .ToLookup(x => x.SalesSpuId ?? 0);
        foreach (SalesSpuDto dto in dtos)
        {
            dto.SalesSpuAssignItems = assignLookup[dto.Id].ToList();
            dto.SalesSpuWorkSteps = workStepLookup[dto.Id].ToList();
        }
    }

    /// <summary>
    /// 批量回填路线
    /// </summary>
    /// <param name="dtos">销售产品响应</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillRoutingsAsync(
        List<SalesSpuDto> dtos,
        CancellationToken cancellationToken
    )
    {
        if (dtos.Count == 0)
        {
            return;
        }

        List<long> salesSpuIds = [.. dtos.Select(x => x.Id).Distinct()];
        Dictionary<long, List<SalesSpuRoutingDto>> routingMap = await GetRoutingsAsync(
            salesSpuIds,
            cancellationToken
        );

        foreach (SalesSpuDto dto in dtos)
        {
            dto.SalesSpuRoutings = routingMap.TryGetValue(
                dto.Id,
                out List<SalesSpuRoutingDto>? routings
            )
                ? routings
                : [];
        }
    }

    /// <summary>
    /// 按销售产品Id分组取工序行(序列取工序表上的序列, 与 Java 一致)
    /// </summary>
    /// <param name="salesSpuIds">销售产品Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品Id -> 工序行</returns>
    private async Task<Dictionary<long, List<SalesSpuWorkStepDto>>> GetWorkStepsAsync(
        IReadOnlyCollection<long> salesSpuIds,
        CancellationToken cancellationToken
    )
    {
        if (salesSpuIds.Count == 0)
        {
            return [];
        }

        List<long> idList = [.. salesSpuIds];

        List<SalesSpuWorkStepDto> rows = await _context
            .SalesSpuWorkStepSummary.Where(x => idList.Contains(x.SalesSpuWorkStep.SalesSpuId))
            .OrderBy(x => x.WorkStep == null ? 0 : x.WorkStep.Sequence)
            .ProjectToType<SalesSpuWorkStepDto>()
            .ToListAsync(cancellationToken);

        return rows.Where(x => x.SalesSpuId.HasValue)
            .GroupBy(x => x.SalesSpuId!.Value)
            .ToDictionary(x => x.Key, x => x.ToList());
    }

    /// <summary>
    /// 按销售产品Id分组取路线行
    /// </summary>
    /// <param name="salesSpuIds">销售产品Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品Id -> 路线行</returns>
    private async Task<Dictionary<long, List<SalesSpuRoutingDto>>> GetRoutingsAsync(
        IReadOnlyCollection<long> salesSpuIds,
        CancellationToken cancellationToken
    )
    {
        if (salesSpuIds.Count == 0)
        {
            return [];
        }

        List<long> idList = [.. salesSpuIds];

        List<SalesSpuRoutingDto> rows = await _context
            .SalesSpuRoutingSummary.Where(x => idList.Contains(x.SalesSpuRouting.SalesSpuId))
            .OrderBy(x => x.Spu == null ? string.Empty : x.Spu.Code)
            .ThenBy(x => x.SalesSpuRouting.Id)
            .ProjectToType<SalesSpuRoutingDto>()
            .ToListAsync(cancellationToken);

        return rows.Where(x => x.SalesSpuId.HasValue)
            .GroupBy(x => x.SalesSpuId!.Value)
            .ToDictionary(x => x.Key, x => x.ToList());
    }
}
