using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Skus.Queries;
using MXERP.Application.Views;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;

using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.EntityFrameworkCore;
using Snow.Exceptions;

namespace MXERP.Infrastructure.Skus;

/// <summary>
/// Sku 查询服务
/// </summary>
/// <remarks>
/// <para>区间查询部分对应 Java 侧 BasicQueryServiceImpl 的 getListBySpuIds / getListBySalesSpuIds,
/// SQL 是 Sku LEFT JOIN Spu(或 SalesSku LEFT JOIN SalesSpu) 后把度数属性原样带出, 没有 ORDER BY,
/// 这里用同样的 LEFT JOIN 形态, 也不加排序。</para>
/// <para>模块查询部分对应 Java 侧 SkuQueryService, SQL 是 Sku LEFT JOIN Spu / Supplier / SpuBrand
/// 以及 COALESCE 后的 Currency / Unit / TaxRate。</para>
/// </remarks>
[ScopedService]
public sealed class SkuQueryService : ISkuQueryService
{
    /// <summary>
    /// 属性键名白名单, 防止拼接到 JSON_VALUE 路径时被注入
    /// </summary>
    private static readonly Regex AttributeKeyPattern = new("^[A-Za-z0-9_]+$", RegexOptions.Compiled);

    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public SkuQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySpuIdsAsync(long spuId, CancellationToken cancellationToken = default)
    {
        List<SkuSummary> rows = await _context.SkuSummary.AsNoTracking()
            .Where(x => x.Sku.SpuId == spuId)
            .ToListAsync(cancellationToken);
        return rows.Adapt<List<SkuRangeDto>>();
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySalesSpuIdsAsync(long salesSpuId, CancellationToken cancellationToken = default)
    {
        List<SalesSkuSummary> rows = await _context.SalesSkuSummary.AsNoTracking()
            .Where(x => x.SalesSku.SalesSpuId == salesSpuId)
            .ToListAsync(cancellationToken);
        return rows.Adapt<List<SkuRangeDto>>();
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySpuIdListAsync(IReadOnlyCollection<long> spuIds, CancellationToken cancellationToken = default)
    {
        if (spuIds.Count == 0)
        {
            return [];
        }

        List<SkuSummary> rows = await _context.SkuSummary.AsNoTracking()
            .Where(x => spuIds.Contains(x.Sku.SpuId))
            .ToListAsync(cancellationToken);
        return rows.Adapt<List<SkuRangeDto>>();
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySalesSpuIdListAsync(IReadOnlyCollection<long> salesSpuIds, CancellationToken cancellationToken = default)
    {
        if (salesSpuIds.Count == 0)
        {
            return [];
        }

        List<SalesSkuSummary> rows = await _context.SalesSkuSummary.AsNoTracking()
            .Where(x => salesSpuIds.Contains(x.SalesSku.SalesSpuId))
            .ToListAsync(cancellationToken);
        return rows.Adapt<List<SkuRangeDto>>();
    }

    /// <inheritdoc />
    public async Task<SpuSummaryDto> GetSpuSummaryAsync(long? spuId, CancellationToken cancellationToken = default)
    {
        Spu? spu = spuId is null ? null : await _context.Spu.FirstOrDefaultAsync(x => x.Id == spuId.Value, cancellationToken);

        if (spu is null)
        {
            throw new UserFriendlyException("产品不存在!");
        }

        return new SpuSummaryDto
        {
            ProductType = spu.ProductType,
            Code = spu.Code,
            Name = spu.Name,
            Skus = await GetListBySpuIdsAsync(spu.Id, cancellationToken),
        };
    }

    /// <inheritdoc />
    public async Task<SpuSummaryDto> GetSalesSpuSummaryAsync(long? salesSpuId, CancellationToken cancellationToken = default)
    {
        SalesSpu? salesSpu = salesSpuId is null ? null : await _context.SalesSpu.FirstOrDefaultAsync(x => x.Id == salesSpuId.Value, cancellationToken);

        if (salesSpu is null)
        {
            throw new UserFriendlyException("销售产品不存在!");
        }

        return new SpuSummaryDto
        {
            ProductType = salesSpu.ProductType,
            Code = salesSpu.Code,
            Name = salesSpu.Name,
            Skus = await GetListBySalesSpuIdsAsync(salesSpu.Id, cancellationToken),
        };
    }

    /// <inheritdoc />
    public async Task<SkuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        SkuSummary? view = await _context.SkuSummary.AsNoTracking()
            .Where(x => x.Sku.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        return view?.Adapt<SkuDto>();
    }

    /// <inheritdoc />
    public async Task<List<SkuDto>> GetListBySpuIdAsync(long spuId, CancellationToken cancellationToken = default)
    {
        // 与 Java 一致: 无排序
        List<SkuSummary> rows = await _context.SkuSummary.AsNoTracking()
            .Where(x => x.Sku.SpuId == spuId)
            .ToListAsync(cancellationToken);
        return rows.Adapt<List<SkuDto>>();
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SkuDto>> GetPageAsync(GetPageSkusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SkuSummary> queryable = _context.SkuSummary.AsNoTracking();

        queryable = queryable.WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.Sku.ProductType == query.ProductType!);

        queryable = queryable.WhereIf(query.SpuId is > 0, x => x.Sku.SpuId == query.SpuId.GetValueOrDefault());

        queryable = queryable.WhereIf(!query.Opc.IsNullOrWhiteSpace(), x => x.Sku.Opc != null && x.Sku.Opc.Contains(query.Opc!));

        queryable = queryable.WhereIf(query.SupplierId is > 0, x => x.Spu != null && x.Spu.SupplierId == query.SupplierId.GetValueOrDefault());

        if (query.SpecAttributes is { Count: > 0 })
        {
            foreach (KeyValuePair<string, string?> pair in query.SpecAttributes)
            {
                if (pair.Key.IsNullOrWhiteSpace() || !AttributeKeyPattern.IsMatch(pair.Key) || pair.Value.IsNullOrWhiteSpace())
                {
                    continue;
                }

                string path = SpecAttributeJsonPath.Current(pair.Key);
                string value = pair.Value!;
                queryable = queryable.Where(x => JsonFunctions.JsonValue(EF.Property<string>(x.Sku, "SpecAttributes"), path) == value);
            }
        }

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<SkuSummary> rows = await queryable
            .OrderByDescending(x => x.Sku.CreationTime)
            .ThenByDescending(x => x.Sku.Id)
            .PageBy(query)
            .ToListAsync(cancellationToken);
        List<SkuDto> items = rows.Adapt<List<SkuDto>>();

        return new PagedResultDto<SkuDto>(totalCount, items);
    }
}
