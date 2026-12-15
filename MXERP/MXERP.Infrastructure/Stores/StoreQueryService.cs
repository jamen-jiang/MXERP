using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Stores.Queries;
using MXERP.Application.Views;
using MXERP.Common.Responses;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Stores;

/// <summary>
/// 门店查询服务实现: 对应 Java 侧 StoreQueryServiceImpl + StoreQueryMapper.xml
/// <para>门店与公司从 <see cref="StoreSummary"/> 直接投影; 联系人从 <see cref="StoreContactSummary"/> 批量回填, 避免 N+1。</para>
/// <para>过滤与条件判断用 Snow 的 <c>WhereIf</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class StoreQueryService : IStoreQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public StoreQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<StoreDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        StoreDto? dto = await _context
            .StoreSummary.Where(x => x.Store.Id == id)
            .ProjectToType<StoreDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        dto.StoreContacts = await GetContactsAsync([dto.Id], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<StoreDto?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken = default
    )
    {
        if (code.IsNullOrWhiteSpace())
        {
            return null;
        }

        string trimmedCode = code.Trim();

        StoreDto? dto = await _context
            .StoreSummary.Where(x => x.Store.Code == trimmedCode)
            .ProjectToType<StoreDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        dto.StoreContacts = await GetContactsAsync([dto.Id], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧排序: 先按 uniqueValues 里命中的 Id, 再按命中的代码, 最后按代码升序。
    /// <para>Java 那边 getList 用的是不分页的 Page(借排序), 所以这里只取排序结果, 不截断。</para>
    /// </remarks>
    public async Task<List<StoreDto>> GetListAsync(
        GetStoresQuery query,
        CancellationToken cancellationToken = default
    )
    {
        List<long> ids = query.ParseIds();
        List<string> codes = query.ParseCodes();

        IQueryable<StoreSummary> queryable = _context.StoreSummary;

        // Java: AND (s.Code LIKE '%'+code+'%' OR s.Id IN (ids) OR s.Code IN (codes))
        if (!query.Code.IsNullOrWhiteSpace())
        {
            string code = query.Code!.Trim();
            queryable = queryable.Where(x =>
                x.Store.Code.Contains(code)
                || ids.Contains(x.Store.Id)
                || codes.Contains(x.Store.Code)
            );
        }

        // Java: ORDER BY CASE WHEN s.Id IN (ids) THEN 0 ELSE 1 END, CASE WHEN s.Code IN (codes) THEN 0 ELSE 1 END, s.Code
        // 空集合时 Contains 恒假, 退化成纯按 Code 排序, 与 Java 的 choose 分支等价
        List<StoreDto> list = await queryable
            .OrderByDescending(x => ids.Contains(x.Store.Id))
            .ThenByDescending(x => codes.Contains(x.Store.Code))
            .ThenBy(x => x.Store.Code)
            .ProjectToType<StoreDto>()
            .ToListAsync(cancellationToken);

        await FillContactsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<StoreDto>> GetPageAsync(
        GetPageStoresQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<StoreSummary> queryable = _context.StoreSummary;

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(
                query.CompanyId.HasValue && query.CompanyId!.Value > 0,
                x => x.Store.CompanyId == query.CompanyId!.Value
            )
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Store.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Store.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<StoreDto> list = await queryable
            .OrderByDescending(x => x.Store.CreationTime)
            .PageBy(query)
            .ProjectToType<StoreDto>()
            .ToListAsync(cancellationToken);

        await FillContactsAsync(list, cancellationToken);
        return new PagedResultDto<StoreDto>(totalCount, list);
    }

    /// <summary>
    /// 批量回填联系人(按 StoreId 一次查回, 避免逐条查)
    /// </summary>
    /// <param name="list">门店列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillContactsAsync(List<StoreDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> storeIds = list.Select(x => x.Id).ToList();
        List<StoreContactDto> contacts = await GetContactsAsync(storeIds, cancellationToken);

        ILookup<long, StoreContactDto> lookup = contacts
            .Where(x => x.StoreId.HasValue)
            .ToLookup(x => x.StoreId!.Value);

        foreach (StoreDto item in list)
        {
            item.StoreContacts = lookup[item.Id].ToList();
        }
    }

    /// <summary>
    /// 按门店Id集合取联系人(左连接公司取公司代码/名称, 按Id升序, 与 Java 的 ORDER BY sc.Id 一致)
    /// </summary>
    /// <param name="storeIds">门店Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>联系人列表</returns>
    private async Task<List<StoreContactDto>> GetContactsAsync(
        List<long> storeIds,
        CancellationToken cancellationToken
    )
    {
        if (storeIds.Count == 0)
        {
            return [];
        }

        return await _context
            .StoreContactSummary.Where(x => storeIds.Contains(x.StoreContact.StoreId))
            .OrderBy(x => x.StoreContact.Id)
            .ProjectToType<StoreContactDto>()
            .ToListAsync(cancellationToken);
    }
}
