using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Companies.Queries;
using MXERP.Application.Views;
using MXERP.Common.Responses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Companies;

/// <summary>
/// 公司查询服务实现: 对应 Java 侧 CompanyQueryServiceImpl + CompanyQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>Java 用 LEFT JOIN Currency 取 CurrencyCode; 这里直接用 <c>MXERPReadOnlyDbContext.CompanySummary</c>,
/// 再由 CompanyRegister 摊平成 <see cref="CompanyDto"/>(币种缺失时为空串)。</para>
/// <para>联系人集合由 CompanySummary 中 Company 的 AutoInclude 自动带出, 由 CompanyRegister 直接投影。</para>
/// </summary>
[ScopedService]
public class CompanyQueryService : ICompanyQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public CompanyQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<CompanyDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.CompanySummary
            .Where(x => x.Company.Id == id)
            .ProjectToType<CompanyDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧排序: 有 Sort 的按 Sort 升序在前, 无 Sort 的排最后。
    /// </remarks>
    public async Task<List<CompanyDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        List<CompanyDto> list = await _context.CompanySummary
            .OrderBy(x => x.Company.Sort == null)
            .ThenBy(x => x.Company.Sort)
            .ThenByDescending(x => x.Company.CreationTime)
            .ProjectToType<CompanyDto>()
            .ToListAsync(cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<CompanyDto>> GetPageAsync(GetPageCompaniesQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<CompanySummary> queryable = _context.CompanySummary;

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Company.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Company.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<CompanyDto> list = await queryable
            .OrderByDescending(x => x.Company.CreationTime)
            .PageBy(query)
            .ProjectToType<CompanyDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<CompanyDto>(totalCount, list);
    }
}