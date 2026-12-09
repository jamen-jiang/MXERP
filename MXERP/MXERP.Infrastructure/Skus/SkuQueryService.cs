using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Contracts;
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
        return await _context.SkuView
            .Where(x => x.Sku.SpuId == spuId)
            .ProjectToType<SkuRangeDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySalesSpuIdsAsync(long salesSpuId, CancellationToken cancellationToken = default)
    {
        return await _context.SalesSkuView
            .Where(x => x.SalesSku.SalesSpuId == salesSpuId)
            .ProjectToType<SkuRangeDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySpuIdListAsync(IReadOnlyCollection<long> spuIds, CancellationToken cancellationToken = default)
    {
        if (spuIds.Count == 0)
        {
            return [];
        }

        return await _context.SkuView
            .Where(x => spuIds.Contains(x.Sku.SpuId))
            .ProjectToType<SkuRangeDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySalesSpuIdListAsync(IReadOnlyCollection<long> salesSpuIds, CancellationToken cancellationToken = default)
    {
        if (salesSpuIds.Count == 0)
        {
            return [];
        }

        return await _context.SalesSkuView
            .Where(x => salesSpuIds.Contains(x.SalesSku.SalesSpuId))
            .ProjectToType<SkuRangeDto>()
            .ToListAsync(cancellationToken);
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
        return await _context.SkuView
            .Where(x => x.Sku.Id == id)
            .ProjectToType<SkuDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SkuDto>> GetListBySpuIdAsync(long spuId, CancellationToken cancellationToken = default)
    {
        // 与 Java 一致: 无排序
        return await _context.SkuView
            .Where(x => x.Sku.SpuId == spuId)
            .ProjectToType<SkuDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SkuDto>> GetPageAsync(GetPageSkusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SkuView> queryable = _context.SkuView;

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.Sku.ProductType == query.ProductType!);

        queryable = queryable.WhereIf(query.SpuId is > 0, x => x.Sku.SpuId == query.SpuId.GetValueOrDefault());

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Opc), x => x.Sku.Opc != null && x.Sku.Opc.Contains(query.Opc!));

        queryable = queryable.WhereIf(query.SupplierId is > 0, x => x.Spu != null && x.Spu.SupplierId == query.SupplierId.GetValueOrDefault());

        if (query.KeyAttributes is { Count: > 0 })
        {
            foreach (KeyValuePair<string, string?> pair in query.KeyAttributes)
            {
                if (string.IsNullOrWhiteSpace(pair.Key) || !AttributeKeyPattern.IsMatch(pair.Key) || string.IsNullOrWhiteSpace(pair.Value))
                {
                    continue;
                }

                string path = "$." + pair.Key;
                string value = pair.Value!;
                queryable = queryable.Where(x => JsonFunctions.JsonValue(EF.Property<string>(x.Sku, "KeyAttributes"), path) == value);
            }
        }

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<SkuDto> items = await queryable
            .OrderByDescending(x => x.Sku.CreationTime)
            .ThenByDescending(x => x.Sku.Id)
            .PageBy(query)
            .ProjectToType<SkuDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SkuDto>(totalCount, items);
    }
}
