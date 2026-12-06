using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SignInLogs.Queries;
using MXERP.Domain.SignInLogs;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.SignInLogs;

/// <summary>
/// 登录日志查询服务实现: 对应 Java 侧 SignInLogQueryServiceImpl + SignInLogQueryMapper.xml
/// <para>Java 的 XML 只有单表 SignInLog, 没有 JOIN; 软删条件 AND IsDeleted = 0 由全局过滤器负责, 这里不再重复。</para>
/// <para>过滤条件与 Java 侧一一对应: type / isSuccess 等值, userCode / userName 模糊;
/// 时间区间两端都作用在 StartedTime 上(Java 的 endedOn 也是 &lt;= l.StartedOn), 不是 EndedTime。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class SignInLogQueryService : ISignInLogQueryService
{
    private readonly IReadOnlyRepository<SignInLog> _signInLogRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="signInLogRepository">登录日志仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    public SignInLogQueryService(IReadOnlyRepository<SignInLog> signInLogRepository)
    {
        _signInLogRepository = signInLogRepository;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SignInLogDto>> GetPageAsync(GetPageSignInLogsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<SignInLog> queryable = (await _signInLogRepository.GetQueryableAsync())
            .WhereIf(!query.Type.IsNullOrWhiteSpace(), x => x.Type == query.Type)
            .WhereIf(!query.UserCode.IsNullOrWhiteSpace(), x => x.UserCode != null && x.UserCode.Contains(query.UserCode!))
            .WhereIf(!query.UserName.IsNullOrWhiteSpace(), x => x.UserName != null && x.UserName.Contains(query.UserName!))
            .WhereIf(query.StartedTime is not null, x => x.StartedTime >= query.StartedTime!.Value)
            .WhereIf(query.EndedTime is not null, x => x.StartedTime <= query.EndedTime!.Value)
            .WhereIf(query.IsSuccess is not null, x => x.IsSuccess == query.IsSuccess!.Value);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY l.StartedOn DESC
        List<SignInLogDto> list = await queryable
            .OrderByDescending(x => x.StartedTime)
            .PageBy(query)
            .ProjectToType<SignInLogDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SignInLogDto>(totalCount, list);
    }
}

