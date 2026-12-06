using Microsoft.EntityFrameworkCore;
using MXERP.Application.Works.Queries;
using MXERP.Domain.Works;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Security.Users;

namespace MXERP.Infrastructure.Works;

/// <summary>
/// 工作查询服务
/// </summary>
/// <remarks>
/// <para>对齐 Java 侧 WorkQueryMapper.getPage:</para>
/// <para>type=ToDo 时按 CurrentTaskAssigner 里是否包含当前用户过滤; type=Done 时按存在当前用户的工作日志过滤;
/// 其余情况按创建人过滤。排序固定为创建时间倒序。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class WorkQueryService : IWorkQueryService
{
    private readonly IReadOnlyRepository<Work> _workRepository;
    private readonly IReadOnlyRepository<WorkLog> _workLogRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workRepository">工作仓储</param>
    /// <param name="workLogRepository">工作日志仓储</param>
    /// <param name="currentUser">当前用户</param>
    public WorkQueryService(
        IReadOnlyRepository<Work> workRepository,
        IReadOnlyRepository<WorkLog> workLogRepository,
        ICurrentUser currentUser)
    {
        _workRepository = workRepository;
        _workLogRepository = workLogRepository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<WorkDto>> GetPageAsync(GetPageWorksQuery query, CancellationToken cancellationToken = default)
    {
        long userId = _currentUser.Id ?? 0L;
        string userIdText = userId.ToString();

        IQueryable<Work> workQueryable = await _workRepository.GetQueryableAsync();
        IQueryable<WorkLog> workLogQueryable = await _workLogRepository.GetQueryableAsync();

        if (string.Equals(query.Type, "ToDo", StringComparison.Ordinal))
        {
            workQueryable = workQueryable.Where(x => x.CurrentTaskAssigner != null && ("," + x.CurrentTaskAssigner + ",").Contains("," + userIdText + ","));
        }
        else if (string.Equals(query.Type, "Done", StringComparison.Ordinal))
        {
            workQueryable = workQueryable.Where(x => workLogQueryable.Any(log => log.WorkId == x.Id && log.HandlerId == userId));
        }
        else
        {
            workQueryable = workQueryable.Where(x => x.CreatorId == userId);
        }

        workQueryable = workQueryable.WhereIf(!string.IsNullOrWhiteSpace(query.Status), x => x.Status == query.Status!);
        workQueryable = workQueryable.WhereIf(!string.IsNullOrWhiteSpace(query.Name), x => x.Name.Contains(query.Name!));
        workQueryable = workQueryable.WhereIf(!string.IsNullOrWhiteSpace(query.BusinessType), x => x.BusinessType == query.BusinessType!);
        workQueryable = workQueryable.WhereIf(!string.IsNullOrWhiteSpace(query.BusinessNumber), x => x.BusinessNumber.Contains(query.BusinessNumber!));
        workQueryable = workQueryable.WhereIf(query.CreatedOnStart.HasValue, x => x.CreationTime >= query.CreatedOnStart!.Value);
        workQueryable = workQueryable.WhereIf(query.CreatedOnEnd.HasValue, x => x.CreationTime <= query.CreatedOnEnd!.Value);

        int totalCount = await workQueryable.CountAsync(cancellationToken);

        List<WorkDto> items = await workQueryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .Select(x => new WorkDto
            {
                Id = x.Id,
                WorkflowId = x.WorkflowId,
                Name = x.Name,
                BusinessType = x.BusinessType,
                BusinessId = x.BusinessId,
                BusinessNumber = x.BusinessNumber,
                CurrentTask = x.CurrentTask,
                CurrentTaskAssigner = x.CurrentTaskAssigner,
                Status = x.Status,
                FinishedTime = x.FinishedTime,
                CreatorId = x.CreatorId,
                Creator = x.Creator,
                CreationTime = x.CreationTime,
                LastModifierId = x.LastModifierId,
                LastModifier = x.LastModifier,
                LastModificationTime = x.LastModificationTime,
            })
            .ToListAsync(cancellationToken);

        if (items.Count > 0)
        {
            List<long> workIds = [.. items.Select(x => x.Id)];
            List<WorkLog> logs = await workLogQueryable
                .Where(x => x.WorkId != null && workIds.Contains(x.WorkId.Value))
                .OrderByDescending(x => x.HandledTime)
                .ToListAsync(cancellationToken);

            ILookup<long, WorkLog> lookup = logs.ToLookup(x => x.WorkId!.Value);
            foreach (WorkDto item in items)
            {
                item.WorkLogs = [.. lookup[item.Id].Select(log => new WorkLogDto
                {
                    Id = log.Id,
                    WorkId = log.WorkId,
                    TaskName = log.TaskName,
                    HandlerId = log.HandlerId,
                    Handler = log.Handler,
                    Status = log.Status,
                    Remark = log.Remark,
                    HandledTime = log.HandledTime,
                })];
            }
        }

        return new PagedResultDto<WorkDto>(totalCount, items);
    }
}
