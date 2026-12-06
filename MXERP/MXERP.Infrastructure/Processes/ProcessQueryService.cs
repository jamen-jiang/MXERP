using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Processes.Queries;
using MXERP.Domain.Processes;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Processes;

/// <summary>
/// 工序查询服务实现: 对应 Java 侧 ProcessQueryServiceImpl + ProcessQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>工序不关联任何维表, 所以不需要 JOIN; 投影走 <c>ProjectToType</c>, 成员名与实体完全对齐。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class ProcessQueryService : IProcessQueryService
{
    private readonly IReadOnlyRepository<Process> _processRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="processRepository">工序仓储: 查询侧只依赖只读契约</param>
    public ProcessQueryService(IReadOnlyRepository<Process> processRepository)
    {
        _processRepository = processRepository;
    }

    /// <inheritdoc />
    public async Task<ProcessDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Process> queryable = await _processRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == id)
            .ProjectToType<ProcessDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧 getList 的 SQL 没有 ORDER BY, 这里也保持不加排序。
    /// </remarks>
    public async Task<List<ProcessDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Process> queryable = await _processRepository.GetQueryableAsync();

        return await queryable
            .ProjectToType<ProcessDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ProcessDto>> GetPageAsync(GetPageProcessesQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Process> queryable = await _processRepository.GetQueryableAsync();

        // Java 侧 Type 是等值过滤, Code/Name 是 LIKE
        queryable = queryable
            .WhereIf(!query.Type.IsNullOrWhiteSpace(), x => x.Type == query.Type)
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<ProcessDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<ProcessDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ProcessDto>(totalCount, list);
    }
}
