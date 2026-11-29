using Snow.Application.Dtos;

namespace MXERP.Application.CommandLogs.Queries;

/// <summary>
/// 命令日志查询服务(对应 Java 的 CommandLogQueryService)
/// </summary>
public interface ICommandLogQueryService
{
    /// <summary>
    /// 按Id查询命令日志详情(含大字段原值)
    /// </summary>
    /// <param name="id">命令日志Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>命令日志, 不存在返回 null</returns>
    Task<CommandLogDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询命令日志(不含大字段内容, 只返回 Has* 标记)
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<CommandLogDto>> GetPageAsync(GetPageCommandLogsQuery query, CancellationToken cancellationToken = default);
}
