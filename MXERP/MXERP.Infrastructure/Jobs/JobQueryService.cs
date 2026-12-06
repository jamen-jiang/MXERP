using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Jobs;
using MXERP.Application.Jobs.Queries;
using MXERP.Domain.Jobs;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Jobs;

/// <summary>
/// 定时任务查询服务实现: 对应 Java 侧 JobQueryServiceImpl + JobQueryMapper.xml
/// </summary>
/// <remarks>
/// <para>Java 的 XML 里写死 <c>AND j.IsDeleted = 0</c>, C# 由全局软删过滤器负责。</para>
/// <para>NextTime 不在 SQL 里算: Java 的 JobResponse 是在 getter 里用 Spring CronExpression 现算的,
/// 这里同样在投影之后补算, 语义一致(未启用或表达式无效返回 null)。</para>
/// <para>排序与 Java 一致: ORDER BY j.CreatedOn DESC。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public class JobQueryService : IJobQueryService
{
    private readonly IReadOnlyRepository<Job> _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">任务仓储</param>
    public JobQueryService(IReadOnlyRepository<Job> repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<JobDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Job> jobs = await _repository.GetQueryableAsync();
        JobDto? dto = await jobs.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new JobDto
            {
                Id = x.Id,
                Name = x.Name,
                BeanName = x.BeanName,
                MethodName = x.MethodName,
                Cron = x.Cron,
                Remark = x.Remark,
                IsEnable = x.IsEnable,
                CreatorId = x.CreatorId,
                Creator = x.Creator,
                CreationTime = x.CreationTime,
                LastModifierId = x.LastModifierId,
                LastModifier = x.LastModifier,
                LastModificationTime = x.LastModificationTime,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is not null)
        {
            dto.NextTime = CronExpressionHelper.GetNextTime(dto.Cron, dto.IsEnable);
        }

        return dto;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<JobDto>> GetPageAsync(GetPageJobsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<Job> jobs = await _repository.GetQueryableAsync();
        jobs = jobs.AsNoTracking()
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        long totalCount = await jobs.LongCountAsync(cancellationToken);

        List<JobDto> items = await jobs
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .PageBy(query)
            .Select(x => new JobDto
            {
                Id = x.Id,
                Name = x.Name,
                BeanName = x.BeanName,
                MethodName = x.MethodName,
                Cron = x.Cron,
                Remark = x.Remark,
                IsEnable = x.IsEnable,
                CreatorId = x.CreatorId,
                Creator = x.Creator,
                CreationTime = x.CreationTime,
                LastModifierId = x.LastModifierId,
                LastModifier = x.LastModifier,
                LastModificationTime = x.LastModificationTime,
            })
            .ToListAsync(cancellationToken);

        DateTime now = DateTime.Now;
        foreach (JobDto item in items)
        {
            item.NextTime = CronExpressionHelper.GetNextTime(item.Cron, item.IsEnable, now);
        }

        return new PagedResultDto<JobDto>(totalCount, items);
    }
}
