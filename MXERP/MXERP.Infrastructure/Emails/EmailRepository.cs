using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Emails;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Emails;

/// <summary>
/// 邮件仓储实现
/// </summary>
[ScopedService]
public class EmailRepository : EfRepository<MXERPDbContext, Email>, IEmailRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public EmailRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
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
