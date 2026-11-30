using Snow.Application.Dtos;

namespace MXERP.Application.OperationLogs.Queries;

/// <summary>
/// 操作日志查询服务(对应 Java 的 OperationLogQueryService)
/// </summary>
public interface IOperationLogQueryService
{
    /// <summary>
    /// 按Id查询操作日志详情(含完整 Request / Response / ErrorMessage / Exception)
    /// </summary>
    /// <param name="id">操作日志Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作日志, 不存在返回 null</returns>
    Task<OperationLogDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询操作日志(不含大字段内容, 只返回 Has* 标记)
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<OperationLogDto>> GetPageAsync(GetPageOperationLogsQuery query, CancellationToken cancellationToken = default);
}

