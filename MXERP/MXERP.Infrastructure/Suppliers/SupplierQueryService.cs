using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Suppliers.Queries;
using MXERP.Common.Responses;
using MXERP.Domain.Suppliers;
using MXERP.Domain.TaxRates;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Suppliers;

/// <summary>
/// 供应商查询服务实现: 对应 Java 侧 SupplierQueryServiceImpl + SupplierQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>Java 用 LEFT JOIN TaxRate 取 TaxRateCode/TaxRateName; 这里同样左连接, 先把连接结果投影成
/// <see cref="SupplierJoinShape"/>, 再由 SupplierMappingProfile 摊平成 <see cref="SupplierDto"/>(税率缺失时为空串)。</para>
/// <para>过滤与条件判断用 Snow 的 <c>WhereIf</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class SupplierQueryService : ISupplierQueryService
{
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<TaxRate> _taxRateRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="supplierRepository">供应商仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    /// <param name="taxRateRepository">税率仓储: 只用于补税率代码/名称</param>
    public SupplierQueryService(
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<TaxRate> taxRateRepository)
    {
        _supplierRepository = supplierRepository;
        _taxRateRepository = taxRateRepository;
    }

    /// <inheritdoc />
    public async Task<SupplierDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Supplier> queryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<TaxRate> taxRates = await _taxRateRepository.GetQueryableAsync();

        return await BuildQuery(queryable.Where(x => x.Id == id), taxRates)
            .ProjectToType<SupplierDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧 getList 的 SQL 没有 ORDER BY, 这里也保持不加排序。
    /// </remarks>
    public async Task<List<SupplierDto>> GetListAsync(GetSuppliersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Supplier> queryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<TaxRate> taxRates = await _taxRateRepository.GetQueryableAsync();

        return await BuildQuery(queryable, taxRates)
            .ProjectToType<SupplierDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SupplierDto>> GetPageAsync(GetPageSuppliersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Supplier> queryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<TaxRate> taxRates = await _taxRateRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<SupplierDto> list = await BuildQuery(queryable, taxRates)
            .OrderByDescending(x => x.Supplier.CreationTime)
            .PageBy(query)
            .ProjectToType<SupplierDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SupplierDto>(totalCount, list);
    }

    /// <summary>
    /// 组装「供应商左连接税率」的中间投影
    /// </summary>
    /// <param name="queryable">供应商查询</param>
    /// <param name="taxRates">税率查询</param>
    /// <returns>带税率实体的中间形状</returns>
    private static IQueryable<SupplierJoinShape> BuildQuery(IQueryable<Supplier> queryable, IQueryable<TaxRate> taxRates)
    {
        return from supplier in queryable
               join taxRate in taxRates on supplier.TaxRateId equals taxRate.Id into taxRateJoin
               from taxRate in taxRateJoin.DefaultIfEmpty()
               select new SupplierJoinShape
               {
                   Supplier = supplier,
                   TaxRate = taxRate,
               };
    }
}
