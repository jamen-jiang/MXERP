using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SalesSkus.Queries;
using MXERP.Application.Views;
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
        return await _context.SalesSkuView
            .Where(x => x.SalesSku.Id == id)
            .ProjectToType<SalesSkuDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SalesSkuDto>> GetPageAsync(GetPageSalesSkusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SalesSkuView> queryable = _context.SalesSkuView;

        string productType = query.ProductType;
        queryable = queryable.Where(x => x.SalesSku.ProductType == productType);

        queryable = queryable.WhereIf(query.CompanyId is > 0, x => x.SalesSku.CompanyId == query.CompanyId.GetValueOrDefault());

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.SalesSpuCode), x => x.SalesSpuCode != null && x.SalesSpuCode.Contains(query.SalesSpuCode!));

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
                queryable = queryable.Where(x => JsonFunctions.JsonValue(EF.Property<string>(x.SalesSku, "KeyAttributes"), path) == value);
            }
        }

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<SalesSkuDto> items = await queryable
            .OrderByDescending(x => x.SalesSku.CreationTime)
            .ThenByDescending(x => x.SalesSku.Id)
            .PageBy(query)
            .ProjectToType<SalesSkuDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SalesSkuDto>(totalCount, items);
    }
}
