using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Emails;
using Snow.DependencyInjection;
using Snow.Domain.Repositories.EntityFrameworkCore;
using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Emails;

/// <summary>
/// 邮件仓储实现
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class EmailRepository : EfCoreRepository<MXERPDbContext, Email>, IEmailRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dbContextProvider">上下文提供器</param>
    public EmailRepository(IDbContextProvider<MXERPDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    /// <inheritdoc />
    public async Task<Email?> GetWithAttachmentsAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Email> queryable = await GetQueryableAsync();

        return await queryable
            .Include(x => x.EmailAttachments)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
