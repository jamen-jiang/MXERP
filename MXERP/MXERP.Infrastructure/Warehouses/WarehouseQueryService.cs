using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Warehouses.Queries;
using MXERP.Domain.Warehouses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Warehouses;

/// <summary>
/// 仓库查询服务实现: 对应 Java 侧 WarehouseQueryServiceImpl + WarehouseQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>仓库不关联任何维表, 所以不需要 JOIN; 投影走 <c>ProjectToType</c>, 成员名与实体完全对齐。</para>
/// </summary>
[ScopedService]
public class WarehouseQueryService : IWarehouseQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public WarehouseQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<WarehouseDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.Warehouse
            .Where(x => x.Id == id)
            .ProjectToType<WarehouseDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧 getList 的 SQL 没有 ORDER BY, 这里也保持不加排序。
    /// </remarks>
    public async Task<List<WarehouseDto>> GetListAsync(GetWarehousesQuery query, CancellationToken cancellationToken = default)
    {
        return await _context.Warehouse
            .ProjectToType<WarehouseDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<WarehouseDto>> GetPageAsync(GetPageWarehousesQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Warehouse> queryable = _context.Warehouse;

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<WarehouseDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<WarehouseDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<WarehouseDto>(totalCount, list);
    }
}