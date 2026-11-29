using Snow.Application.Dtos;

namespace MXERP.Application.Emails.Queries;

/// <summary>
/// 邮件查询服务接口(对应 Java 的 EmailQueryService)
/// </summary>
public interface IEmailQueryService
{
    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">邮件Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>邮件(不存在返回 null)</returns>
    Task<EmailDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询邮件
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<EmailDto>> GetPageAsync(GetPageEmailsQuery query, CancellationToken cancellationToken = default);
}
