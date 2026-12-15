using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Routings.Queries;
using MXERP.Domain.Departments;
using MXERP.Domain.Routings;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using RoutingStepEntity = MXERP.Domain.Routings.RoutingStep;
using WorkStepEntity = MXERP.Domain.WorkSteps.WorkStep;

namespace MXERP.Infrastructure.Routings;

/// <summary>
/// 工艺路线查询服务
/// </summary>
/// <remarks>
/// 对应 Java RoutingQueryServiceImpl + RoutingQueryMapper.xml。
/// Java 的 ResultMap 用嵌套 select 带出工序行, 这里改为按路线Id批量取工序行再分组填充;
/// Java XML 手写的 IsDeleted = 0 由全局软删过滤器负责。
/// </remarks>
[ScopedService]
public sealed class RoutingQueryService : IRoutingQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public RoutingQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<RoutingDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        Routing? model = await _context.Routing.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken
        );

        if (model is null)
        {
            return null;
        }

        RoutingDto dto = model.Adapt<RoutingDto>();
        dto.RoutingSteps = await GetStepsByRoutingIdAsync(id, cancellationToken);

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<RoutingDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        List<RoutingDto> list = await _context
            .Routing.Where(x => !x.Disabled)
            .OrderBy(x => x.Code)
            .ProjectToType<RoutingDto>()
            .ToListAsync(cancellationToken);

        await FillStepsAsync(list, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<RoutingDto>> GetPageAsync(
        GetPageRoutingsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<Routing> queryable = _context
            .Routing.WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!))
            .WhereIf(query.Disabled.HasValue, x => x.Disabled == query.Disabled!.Value);

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<RoutingDto> items = await queryable
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .PageBy(query)
            .ProjectToType<RoutingDto>()
            .ToListAsync(cancellationToken);

        await FillStepsAsync(items, cancellationToken);

        return new PagedResultDto<RoutingDto>(totalCount, items);
    }

    /// <inheritdoc />
    public async Task<List<RoutingStepDto>> GetStepsByRoutingIdAsync(
        long routingId,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<RoutingStepJoinShape> shapes = await BuildStepJoinQueryAsync();

        return await shapes
            .Where(x => x.RoutingStep.RoutingId == routingId)
            .OrderBy(x => x.RoutingStep.Sequence)
            .ThenBy(x => x.RoutingStep.Id)
            .ProjectToType<RoutingStepDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 批量填充工序行(按路线Id分组, 避免逐条查询)
    /// </summary>
    /// <param name="routings">路线列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillStepsAsync(
        List<RoutingDto> routings,
        CancellationToken cancellationToken
    )
    {
        if (routings.Count == 0)
        {
            return;
        }

        List<long> ids = [.. routings.Select(x => x.Id)];
        IQueryable<RoutingStepJoinShape> shapes = await BuildStepJoinQueryAsync();

        List<RoutingStepDto> steps = await shapes
            .Where(x => ids.Contains(x.RoutingStep.RoutingId))
            .OrderBy(x => x.RoutingStep.Sequence)
            .ThenBy(x => x.RoutingStep.Id)
            .ProjectToType<RoutingStepDto>()
            .ToListAsync(cancellationToken);

        Dictionary<long, List<RoutingStepDto>> grouped = steps
            .GroupBy(x => x.RoutingId ?? 0L)
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (RoutingDto routing in routings)
        {
            routing.RoutingSteps = grouped.TryGetValue(routing.Id, out List<RoutingStepDto>? list)
                ? list
                : [];
        }
    }

    /// <summary>
    /// 中间形状: 工序行左连接工序, 再左连接工序所属部门
    /// </summary>
    /// <returns>中间形状查询</returns>
    private async Task<IQueryable<RoutingStepJoinShape>> BuildStepJoinQueryAsync()
    {
        IQueryable<RoutingStepEntity> steps = _context.RoutingStep;
        IQueryable<WorkStepEntity> workSteps = _context.WorkStep;
        IQueryable<Department> departments = _context.Department;

        return from step in steps
            join workStep in workSteps on step.WorkStepId equals workStep.Id into workStepJoined
            from workStep in workStepJoined.DefaultIfEmpty()
            join department in departments
                on workStep.DepartmentId equals department.Id
                into departmentJoined
            from department in departmentJoined.DefaultIfEmpty()
            select new RoutingStepJoinShape
            {
                RoutingStep = step,
                WorkStep = workStep,
                Department = department,
            };
    }
}
