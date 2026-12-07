using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Attachments;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Attachments;

/// <summary>
/// 附件仓储实现(对应 Java 的 AttachmentRepository), 复用框架 EfRepository
/// </summary>
[ScopedService]
public class AttachmentRepository : EfRepository<MXERPDbContext, Attachment>, IAttachmentRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public AttachmentRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<List<Attachment>> GetByOwnerTypeAndOwnerIdAsync(string ownerType, long ownerId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(x => x.OwnerType == ownerType && x.OwnerId == ownerId)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Attachment>> GetByOwnerTypeAndOwnerIdExcludeIdsAsync(string ownerType, long ownerId, IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        IQueryable<Attachment> query = (await GetQueryableAsync())
            .Where(x => x.OwnerType == ownerType && x.OwnerId == ownerId);
        if (ids.Count > 0)
        {
            query = query.Where(x => !ids.Contains(x.Id));
        }

        return await query.ToListAsync(cancellationToken);
    }
}
