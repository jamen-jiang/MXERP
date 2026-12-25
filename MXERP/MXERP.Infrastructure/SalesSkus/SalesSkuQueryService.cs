using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SalesSkus.Queries;
using MXERP.Application.Summarys;
using MXERP.Infrastructure.EFCore;

using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SalesSkus;

/// <summary>
/// 销售SKU查询服务
/// </summary>
[ScopedService]
public sealed class SalesSkuQueryService : ISalesSkuQueryService
{
    /// <summary>
    /// 属性键名白名单, 防止拼接到 JSON_VALUE 路径时被注入
    /// </summary>
    private static readonly Regex AttributeKeyPattern = new("^[A-Za-z0-9_]+$", RegexOptions.Compiled);

    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public SalesSkuQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<SalesSkuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        SalesSkuSummary? view = await _context.SalesSkuSummary.AsNoTracking()
            .Where(x => x.SalesSku.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        return view?.Adapt<SalesSkuDto>();
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SalesSkuDto>> GetPageAsync(GetPageSalesSkusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SalesSkuSummary> queryable = _context.SalesSkuSummary.AsNoTracking();

        string productType = query.ProductType;
        queryable = queryable.Where(x => x.SalesSku.ProductType == productType);

        queryable = queryable.WhereIf(query.CustomerGroupId is > 0, x => x.SalesSku.CustomerGroupId == query.CustomerGroupId.GetValueOrDefault());

        queryable = queryable.WhereIf(!query.SalesSpuCode.IsNullOrWhiteSpace(), x => x.SalesSpu != null && x.SalesSpu.Code.Contains(query.SalesSpuCode!));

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
                queryable = queryable.Where(x => JsonFunctions.JsonValue(EF.Property<string>(x.SalesSku, "SpecAttributes"), path) == value);
            }
        }

        if (query.Attributes is { Count: > 0 })
        {
            foreach (KeyValuePair<string, string?> pair in query.Attributes)
            {
                if (pair.Key.IsNullOrWhiteSpace() || !AttributeKeyPattern.IsMatch(pair.Key) || pair.Value.IsNullOrWhiteSpace())
                {
                    continue;
                }

                string path = "$." + pair.Key;
                string value = pair.Value!;
                queryable = queryable.Where(x => JsonFunctions.JsonValue(EF.Property<string>(x.SalesSku, "Attributes"), path) == value);
            }
        }

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<SalesSkuSummary> rows = await queryable
            .OrderByDescending(x => x.SalesSku.CreationTime)
            .ThenByDescending(x => x.SalesSku.Id)
            .PageBy(query)
            .ToListAsync(cancellationToken);
        List<SalesSkuDto> items = rows.Adapt<List<SalesSkuDto>>();

        return new PagedResultDto<SalesSkuDto>(totalCount, items);
    }
}
