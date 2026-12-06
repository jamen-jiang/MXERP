using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Stores.Queries;
using MXERP.Common.Responses;
using MXERP.Domain.Companies;
using MXERP.Domain.Stores;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Stores;

/// <summary>
/// 门店查询服务实现: 对应 Java 侧 StoreQueryServiceImpl + StoreQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>Java 用 LEFT JOIN Company 取 CompanyCode/CompanyName; 这里同样左连接, 先把连接结果投影成
/// <see cref="StoreJoinShape"/>, 再由 StoreMappingProfile 摊平成 <see cref="StoreDto"/>。</para>
/// <para>Java 用 MyBatis 嵌套 select 拉联系人; 这里在分页取出主表后一次性按 StoreId 批量取联系人再回填, 避免 N+1。</para>
/// <para>过滤与条件判断用 Snow 的 <c>WhereIf</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class StoreQueryService : IStoreQueryService
{
    private readonly IReadOnlyRepository<Store> _storeRepository;
    private readonly IReadOnlyRepository<StoreContact> _storeContactRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="storeRepository">门店仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    /// <param name="storeContactRepository">门店联系人仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    public StoreQueryService(
        IReadOnlyRepository<Store> storeRepository,
        IReadOnlyRepository<StoreContact> storeContactRepository,
        IReadOnlyRepository<Company> companyRepository)
    {
        _storeRepository = storeRepository;
        _storeContactRepository = storeContactRepository;
        _companyRepository = companyRepository;
    }

    /// <inheritdoc />
    public async Task<StoreDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Store> queryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        StoreDto? dto = await BuildQuery(queryable.Where(x => x.Id == id), companies)
            .ProjectToType<StoreDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        dto.StoreContacts = await GetContactsAsync(new List<long> { dto.Id }, cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<StoreDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        if (code.IsNullOrWhiteSpace())
        {
            return null;
        }

        IQueryable<Store> queryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        string trimmedCode = code.Trim();

        StoreDto? dto = await BuildQuery(queryable.Where(x => x.Code == trimmedCode), companies)
            .ProjectToType<StoreDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        dto.StoreContacts = await GetContactsAsync(new List<long> { dto.Id }, cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧排序: 先按 uniqueValues 里命中的 Id, 再按命中的代码, 最后按代码升序。
    /// <para>Java 那边 getList 用的是不分页的 Page(借排序), 所以这里只取排序结果, 不截断。</para>
    /// </remarks>
    public async Task<List<StoreDto>> GetListAsync(GetStoresQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Store> queryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        List<long> ids = query.ParseIds();
        List<string> codes = query.ParseCodes();

        // Java: AND (s.Code LIKE '%'+code+'%' OR s.Id IN (ids) OR s.Code IN (codes))
        if (!query.Code.IsNullOrWhiteSpace())
        {
            string code = query.Code!.Trim();
            queryable = queryable.Where(x => x.Code.Contains(code) || ids.Contains(x.Id) || codes.Contains(x.Code));
        }

        // Java: ORDER BY CASE WHEN s.Id IN (ids) THEN 0 ELSE 1 END, CASE WHEN s.Code IN (codes) THEN 0 ELSE 1 END, s.Code
        // 空集合时 Contains 恒假, 退化成纯按 Code 排序, 与 Java 的 choose 分支等价
        List<StoreDto> list = await BuildQuery(queryable, companies)
            .OrderByDescending(x => ids.Contains(x.Store.Id))
            .ThenByDescending(x => codes.Contains(x.Store.Code))
            .ThenBy(x => x.Store.Code)
            .ProjectToType<StoreDto>()
            .ToListAsync(cancellationToken);

        await FillContactsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<StoreDto>> GetPageAsync(GetPageStoresQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Store> queryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(query.CompanyId.HasValue && query.CompanyId!.Value > 0, x => x.CompanyId == query.CompanyId!.Value)
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<StoreDto> list = await BuildQuery(queryable, companies)
            .OrderByDescending(x => x.Store.CreationTime)
            .PageBy(query)
            .ProjectToType<StoreDto>()
            .ToListAsync(cancellationToken);

        await FillContactsAsync(list, cancellationToken);
        return new PagedResultDto<StoreDto>(totalCount, list);
    }

    /// <summary>
    /// 组装「门店左连接公司」的中间投影
    /// </summary>
    /// <param name="queryable">门店查询</param>
    /// <param name="companies">公司查询</param>
    /// <returns>带公司实体的中间形状</returns>
    private static IQueryable<StoreJoinShape> BuildQuery(IQueryable<Store> queryable, IQueryable<Company> companies)
    {
        return from store in queryable
               join company in companies on store.CompanyId equals company.Id into companyJoin
               from company in companyJoin.DefaultIfEmpty()
               select new StoreJoinShape
               {
                   Store = store,
                   Company = company,
               };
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
    private async Task<List<StoreContactDto>> GetContactsAsync(List<long> storeIds, CancellationToken cancellationToken)
    {
        if (storeIds.Count == 0)
        {
            return new List<StoreContactDto>();
        }

        IQueryable<StoreContact> queryable = await _storeContactRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        return await (from contact in queryable.Where(x => x.StoreId.HasValue && storeIds.Contains(x.StoreId!.Value))
                      join company in companies on contact.CompanyId equals company.Id into companyJoin
                      from company in companyJoin.DefaultIfEmpty()
                      select new StoreContactJoinShape
                      {
                          Contact = contact,
                          Company = company,
                      })
            .OrderBy(x => x.Contact.Id)
            .ProjectToType<StoreContactDto>()
            .ToListAsync(cancellationToken);
    }
}
