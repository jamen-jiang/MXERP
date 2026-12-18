using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.CustomersSpus.Queries;
using MXERP.Application.Summarys;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.CustomersSpus;

/// <summary>
/// 客人产品查询服务实现: 对应 Java 侧 CustomerSpuQueryServiceImpl + CustomerSpuQueryMapper.xml
/// <para>Java XML 的 FROM 段是 CustomerSpu cs LEFT JOIN SalesSpu s LEFT JOIN CustomerGroup c ON c.Id = s.CustomerGroupId LEFT JOIN Brand b,
/// 这里直接使用 <c>MXERPReadOnlyDbContext.CustomerSpuSummary</c>, 由 <see cref="MXERP.Application.CustomersSpus.CustomerSpuRegister"/> 摊平成 DTO。</para>
/// <para>Java 每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>attachmentIds 由 CustomerSpuSummary 内的相关子查询直接带出, 不再单独回填。</para>
/// </summary>
[ScopedService]
public class CustomerSpuQueryService : ICustomerSpuQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public CustomerSpuQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<CustomerSpuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.CustomerSpuSummary
            .Where(x => x.CustomerSpu.Id == id)
            .ProjectToType<CustomerSpuDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<CustomerSpuDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.CustomerSpuSummary
            .OrderByDescending(x => x.CustomerSpu.CreationTime)
            .ThenByDescending(x => x.CustomerSpu.Id)
            .ProjectToType<CustomerSpuDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<CustomerSpuDto>> GetPageAsync(GetPageCustomerSpusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        // WhereIf: 条件不成立时原样返回, 与 Java XML 里的 <if> 分支一一对应
        IQueryable<CustomerSpuSummary> queryable = _context.CustomerSpuSummary
            .Where(x => x.CustomerSpu.ProductType == query.ProductType)
            .WhereIf(query.CustomerGroupId.HasValue && query.CustomerGroupId.Value > 0, x => x.SalesSpu != null && x.SalesSpu.CustomerGroupId == query.CustomerGroupId!.Value)
            .WhereIf(!query.SalesSpuCode.IsNullOrWhiteSpace(), x => x.SalesSpu != null && x.SalesSpu.Code.Contains(query.SalesSpuCode!))
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.CustomerSpu.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.CustomerSpu.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<CustomerSpuDto> list = await queryable
            .OrderByDescending(x => x.CustomerSpu.CreationTime)
            .ThenByDescending(x => x.CustomerSpu.Id)
            .PageBy(query)
            .ProjectToType<CustomerSpuDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<CustomerSpuDto>(totalCount, list);
    }
}
