using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Companies.Queries;
using MXERP.Common.Responses;
using MXERP.Domain.Companies;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using CurrencyEntity = MXERP.Domain.Currencies.Currency;

namespace MXERP.Infrastructure.Companies;

/// <summary>
/// 公司查询服务实现: 对应 Java 侧 CompanyQueryServiceImpl + CompanyQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>Java 用 LEFT JOIN Currency 取 CurrencyCode; 这里同样左连接, 先把连接结果投影成
/// <see cref="CompanyJoinShape"/>, 再由 CompanyMappingProfile 摊平成 <see cref="CompanyDto"/>(币种缺失时为空串)。</para>
/// <para>Java 用 MyBatis 嵌套 select 拉联系人; 这里在分页取出主表后一次性按 CompanyId 批量取联系人再回填, 避免 N+1。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class CompanyQueryService : ICompanyQueryService
{
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<CompanyContact> _companyContactRepository;
    private readonly IReadOnlyRepository<CurrencyEntity> _currencyRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyRepository">公司仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    /// <param name="companyContactRepository">公司联系人仓储</param>
    /// <param name="currencyRepository">币种仓储: 只用于补币种代码</param>
    public CompanyQueryService(
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<CompanyContact> companyContactRepository,
        IReadOnlyRepository<CurrencyEntity> currencyRepository)
    {
        _companyRepository = companyRepository;
        _companyContactRepository = companyContactRepository;
        _currencyRepository = currencyRepository;
    }

    /// <inheritdoc />
    public async Task<CompanyDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Company> queryable = await _companyRepository.GetQueryableAsync();
        IQueryable<CurrencyEntity> currencies = await _currencyRepository.GetQueryableAsync();

        CompanyDto? dto = await BuildQuery(queryable.Where(x => x.Id == id), currencies)
            .ProjectToType<CompanyDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        dto.CompanyContacts = await GetContactsAsync(new List<long> { dto.Id }, cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧排序: 有 Sort 的按 Sort 升序在前, 无 Sort 的排最后。
    /// </remarks>
    public async Task<List<CompanyDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Company> queryable = await _companyRepository.GetQueryableAsync();
        IQueryable<CurrencyEntity> currencies = await _currencyRepository.GetQueryableAsync();

        List<CompanyDto> list = await BuildQuery(queryable, currencies)
            .OrderBy(x => x.Company.Sort == null)
            .ThenBy(x => x.Company.Sort)
            .ThenByDescending(x => x.Company.CreationTime)
            .ProjectToType<CompanyDto>()
            .ToListAsync(cancellationToken);

        await FillContactsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<CompanyDto>> GetPageAsync(GetPageCompaniesQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Company> queryable = await _companyRepository.GetQueryableAsync();
        IQueryable<CurrencyEntity> currencies = await _currencyRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<CompanyDto> list = await BuildQuery(queryable, currencies)
            .OrderByDescending(x => x.Company.CreationTime)
            .PageBy(query)
            .ProjectToType<CompanyDto>()
            .ToListAsync(cancellationToken);

        await FillContactsAsync(list, cancellationToken);
        return new PagedResultDto<CompanyDto>(totalCount, list);
    }

    /// <summary>
    /// 公司左连接币种, 得到待摊平的中间形状
    /// <para>公司聚合上没有 Currency 导航属性, 所以币种只能在这里显式左连接进来。</para>
    /// </summary>
    /// <param name="queryable">公司查询</param>
    /// <param name="currencies">币种查询</param>
    /// <returns>中间形状查询</returns>
    private static IQueryable<CompanyJoinShape> BuildQuery(IQueryable<Company> queryable, IQueryable<CurrencyEntity> currencies)
    {
        return from company in queryable
               join currency in currencies on company.CurrencyId equals currency.Id into currencyJoin
               from currency in currencyJoin.DefaultIfEmpty()
               select new CompanyJoinShape
               {
                   Company = company,
                   Currency = currency,
               };
    }

    /// <summary>
    /// 批量回填联系人(按 CompanyId 一次查回, 避免逐条查)
    /// </summary>
    /// <param name="list">公司列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillContactsAsync(List<CompanyDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> companyIds = list.Select(x => x.Id).ToList();
        List<CompanyContactDto> contacts = await GetContactsAsync(companyIds, cancellationToken);

        ILookup<long, CompanyContactDto> lookup = contacts
            .Where(x => x.CompanyId.HasValue)
            .ToLookup(x => x.CompanyId!.Value);

        foreach (CompanyDto dto in list)
        {
            dto.CompanyContacts = lookup[dto.Id].ToList();
        }
    }

    /// <summary>
    /// 按公司Id集合取联系人(按Id升序, 与 Java 的 ORDER BY Id 一致)
    /// </summary>
    /// <param name="companyIds">公司Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>联系人列表</returns>
    private async Task<List<CompanyContactDto>> GetContactsAsync(List<long> companyIds, CancellationToken cancellationToken)
    {
        if (companyIds.Count == 0)
        {
            return new List<CompanyContactDto>();
        }

        IQueryable<CompanyContact> queryable = await _companyContactRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.CompanyId.HasValue && companyIds.Contains(x.CompanyId!.Value))
            .OrderBy(x => x.Id)
            .ProjectToType<CompanyContactDto>()
            .ToListAsync(cancellationToken);
    }
}
