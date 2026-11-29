using Snow.Domain.Repositories;

namespace MXERP.Domain.Emails;

/// <summary>
/// 邮件仓储接口
/// </summary>
public interface IEmailRepository : IRepository<Email>
{
    /// <summary>
    /// 按Id取邮件并带附件集合
    /// </summary>
    /// <remarks>Snow 的 <c>FindAsync</c> 不 Include 导航属性, 重发邮件要拿到附件, 所以单独开一个方法。</remarks>
    /// <param name="id">邮件Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>邮件(不存在返回 null)</returns>
    Task<Email?> GetWithAttachmentsAsync(long id, CancellationToken cancellationToken = default);
}
