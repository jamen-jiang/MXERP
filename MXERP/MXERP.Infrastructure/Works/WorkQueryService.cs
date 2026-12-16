using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Works.Queries;
using MXERP.Domain.Works;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Users;

namespace MXERP.Infrastructure.Works;

/// <summary>
/// 工作查询服务
/// </summary>
/// <remarks>
/// <para>对齐 Java 侧 WorkQueryMapper.getPage:</para>
/// <para>type=ToDo 时按 CurrentTaskAssigner 里是否包含当前用户过滤; type=Done 时按存在当前用户的工作日志过滤;
/// 其余情况按创建人过滤。排序固定为创建时间倒序。</para>
/// </remarks>
[ScopedService]
public sealed class WorkQueryService : IWorkQueryService
{
    private readonly MXERPReadOnlyDbContext _context;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="currentUser">当前用户</param>
    /// <param name="context">只读数据库上下文</param>
    public WorkQueryService(MXERPReadOnlyDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<WorkDto>> GetPageAsync(
        GetPageWorksQuery query,
        CancellationToken cancellationToken = default
    )
    {
        long userId = _currentUser.Id ?? 0;
        string userIdText = userId.ToString();

        IQueryable<Work> workQueryable = _context.Work;

        if (query.Type == nameof(WorkTypeEnum.ToDo))
        {
            workQueryable = workQueryable.Where(x =>
                x.CurrentTaskAssigner != null
                && ("," + x.CurrentTaskAssigner + ",").Contains("," + userIdText + ",")
            );
        }
        else if (query.Type == nameof(WorkTypeEnum.Done))
        {
            workQueryable = workQueryable.Where(x =>
                _context.WorkLog.Any(log => log.WorkId == x.Id && log.HandlerId == userId)
            );
        }
        else
        {
            workQueryable = workQueryable.Where(x => x.CreatorId == userId);
        }

        workQueryable = workQueryable.WhereIf(
            !query.Status.IsNullOrWhiteSpace(),
            x => x.Status == query.Status!
        );
        workQueryable = workQueryable.WhereIf(
            !query.Name.IsNullOrWhiteSpace(),
            x => x.Name.Contains(query.Name!)
        );
        workQueryable = workQueryable.WhereIf(
            !query.BusinessType.IsNullOrWhiteSpace(),
            x => x.BusinessType == query.BusinessType!
        );
        workQueryable = workQueryable.WhereIf(
            !query.BusinessNumber.IsNullOrWhiteSpace(),
            x => x.BusinessNumber.Contains(query.BusinessNumber!)
        );
        workQueryable = workQueryable.WhereIf(
            query.CreationTimeStart.HasValue,
            x => x.CreationTime >= query.CreationTimeStart!.Value
        );
        workQueryable = workQueryable.WhereIf(
            query.CreationTimeEnd.HasValue,
            x => x.CreationTime <= query.CreationTimeEnd!.Value
        );

        int totalCount = await workQueryable.CountAsync(cancellationToken);

        List<WorkDto> items = await workQueryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<WorkDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<WorkDto>(totalCount, items);
    }
}
