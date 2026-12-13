using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Suppliers.Queries;
using MXERP.Application.Views;
using MXERP.Common.Responses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Suppliers;

/// <summary>
/// 供应商查询服务实现: 对应 Java 侧 SupplierQueryServiceImpl + SupplierQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>供应商与税率从 <see cref="SupplierSummary"/> 直接投影(税率缺失时为空串)。</para>
/// <para>过滤与条件判断用 Snow 的 <c>WhereIf</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class SupplierQueryService : ISupplierQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public SupplierQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<SupplierDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.SupplierSummary
            .Where(x => x.Supplier.Id == id)
            .ProjectToType<SupplierDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧 getList 的 SQL 没有 ORDER BY, 这里也保持不加排序。
    /// </remarks>
    public async Task<List<SupplierDto>> GetListAsync(GetSuppliersQuery query, CancellationToken cancellationToken = default)
    {
        return await _context.SupplierSummary
            .ProjectToType<SupplierDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SupplierDto>> GetPageAsync(GetPageSuppliersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<SupplierSummary> queryable = _context.SupplierSummary;

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Supplier.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Supplier.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<SupplierDto> list = await queryable
            .OrderByDescending(x => x.Supplier.CreationTime)
            .PageBy(query)
            .ProjectToType<SupplierDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SupplierDto>(totalCount, list);
    }
}
