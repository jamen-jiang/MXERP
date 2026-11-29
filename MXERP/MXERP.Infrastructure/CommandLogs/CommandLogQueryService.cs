using Microsoft.EntityFrameworkCore;
using MXERP.Application.CommandLogs.Queries;
using MXERP.Domain.CommandLogs;
using MXERP.Domain.OperationLogs;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.CommandLogs;

/// <summary>
/// 命令日志查询服务实现: 对应 Java 侧 CommandLogQueryServiceImpl + CommandLogQueryMapper.xml
/// <para>Java 的 XML 是 CommandLog LEFT JOIN OperationLog ON TraceId(取接口模块/名称/地址), C# 用 join ... into + DefaultIfEmpty 表达同一语义。</para>
/// <para>Java 的 XML 里手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>大字段(Request/Response/ErrorMessage/Exception)列表查询不返回内容, 只算 Has* 标记(对应 Java 的
/// <c>CASE WHEN ... IS NOT NULL AND LEN(...) &gt; 0 THEN 1 ELSE 0 END</c>); 详情查询才带原值。</para>
/// <para>投影没有用 Mapster 的 ProjectToType: 要摊平 OperationLog 的字段并计算 Has* 标记, 直接 Select 到 <see cref="CommandLogDto"/>。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class CommandLogQueryService : ICommandLogQueryService
{
    private readonly IReadOnlyRepository<CommandLog> _commandLogRepository;
    private readonly IReadOnlyRepository<OperationLog> _operationLogRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandLogRepository">命令日志仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    /// <param name="operationLogRepository">操作日志仓储: 只用于补接口模块/名称/地址</param>
    public CommandLogQueryService(
        IReadOnlyRepository<CommandLog> commandLogRepository,
        IReadOnlyRepository<OperationLog> operationLogRepository)
    {
        _commandLogRepository = commandLogRepository;
        _operationLogRepository = operationLogRepository;
    }

    /// <inheritdoc />
    public async Task<CommandLogDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<CommandLog> commandLogs = await _commandLogRepository.GetQueryableAsync();
        IQueryable<OperationLog> operationLogs = await _operationLogRepository.GetQueryableAsync();

        return await (
                from commandLog in commandLogs
                join operationLog in operationLogs on commandLog.TraceId equals operationLog.TraceId into operationLogJoin
                from operationLog in operationLogJoin.DefaultIfEmpty()
                where commandLog.Id == id
                select new CommandLogDto
                {
                    Id = commandLog.Id,
                    TraceId = commandLog.TraceId,
                    UserId = commandLog.UserId,
                    UserName = commandLog.UserName,
                    StartedOn = commandLog.StartedOn,
                    EndedOn = commandLog.EndedOn,
                    ElapsedMilliseconds = commandLog.ElapsedMilliseconds,
                    ApiModule = operationLog == null ? null : operationLog.ApiModule,
                    ApiName = operationLog == null ? null : operationLog.ApiName,
                    ApiUrl = operationLog == null ? null : operationLog.ApiUrl,
                    Name = commandLog.Name,
                    TypeName = commandLog.TypeName,
                    Request = commandLog.Request,
                    HasRequest = commandLog.Request != null && commandLog.Request.Length > 0,
                    Response = commandLog.Response,
                    HasResponse = commandLog.Response != null && commandLog.Response.Length > 0,
                    IsSuccess = commandLog.IsSuccess,
                    ErrorMessage = commandLog.ErrorMessage,
                    HasErrorMessage = commandLog.ErrorMessage != null && commandLog.ErrorMessage.Length > 0,
                    Exception = commandLog.Exception,
                    HasException = commandLog.Exception != null && commandLog.Exception.Length > 0,
                })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<CommandLogDto>> GetPageAsync(GetPageCommandLogsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<CommandLog> commandLogs = await _commandLogRepository.GetQueryableAsync();
        IQueryable<OperationLog> operationLogs = await _operationLogRepository.GetQueryableAsync();

        // 过滤条件与 Java 侧 Mapper 一一对应: traceId/isSuccess 等值, 文本模糊; apiModule/apiName 走 OperationLog 关联
        IQueryable<CommandLogDto> queryable = (
                from commandLog in commandLogs
                join operationLog in operationLogs on commandLog.TraceId equals operationLog.TraceId into operationLogJoin
                from operationLog in operationLogJoin.DefaultIfEmpty()
                select new { commandLog, operationLog })
            .WhereIf(!query.TraceId.IsNullOrWhiteSpace(), x => x.commandLog.TraceId == query.TraceId)
            .WhereIf(!query.UserName.IsNullOrWhiteSpace(), x => x.commandLog.UserName!.Contains(query.UserName!))
            .WhereIf(!query.ApiModule.IsNullOrWhiteSpace(), x => x.operationLog != null && x.operationLog.ApiModule.Contains(query.ApiModule!))
            .WhereIf(!query.ApiName.IsNullOrWhiteSpace(), x => x.operationLog != null && x.operationLog.ApiName.Contains(query.ApiName!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.commandLog.Name.Contains(query.Name!))
            .WhereIf(!query.TypeName.IsNullOrWhiteSpace(), x => x.commandLog.TypeName.Contains(query.TypeName!))
            .WhereIf(query.StartedOn is not null, x => x.commandLog.StartedOn >= query.StartedOn!.Value)
            .WhereIf(query.EndedOn is not null, x => x.commandLog.StartedOn <= query.EndedOn!.Value)
            .WhereIf(query.IsSuccess is not null, x => x.commandLog.IsSuccess == query.IsSuccess!.Value)
            // 列表查询不返回大字段内容, 只算 Has* 标记
            .Select(x => new CommandLogDto
            {
                Id = x.commandLog.Id,
                TraceId = x.commandLog.TraceId,
                UserId = x.commandLog.UserId,
                UserName = x.commandLog.UserName,
                StartedOn = x.commandLog.StartedOn,
                EndedOn = x.commandLog.EndedOn,
                ElapsedMilliseconds = x.commandLog.ElapsedMilliseconds,
                ApiModule = x.operationLog == null ? null : x.operationLog.ApiModule,
                ApiName = x.operationLog == null ? null : x.operationLog.ApiName,
                ApiUrl = x.operationLog == null ? null : x.operationLog.ApiUrl,
                Name = x.commandLog.Name,
                TypeName = x.commandLog.TypeName,
                HasRequest = x.commandLog.Request != null && x.commandLog.Request.Length > 0,
                HasResponse = x.commandLog.Response != null && x.commandLog.Response.Length > 0,
                IsSuccess = x.commandLog.IsSuccess,
                HasErrorMessage = x.commandLog.ErrorMessage != null && x.commandLog.ErrorMessage.Length > 0,
                HasException = x.commandLog.Exception != null && x.commandLog.Exception.Length > 0,
            });

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY cl.StartedOn DESC
        List<CommandLogDto> list = await queryable
            .OrderByDescending(x => x.StartedOn)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<CommandLogDto>(totalCount, list);
    }
}
