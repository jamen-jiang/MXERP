using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Attachments.Queries;
using MXERP.Domain.Attachments;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Attachments;

/// <summary>
/// 附件查询服务
/// </summary>
[ScopedService]
public sealed class AttachmentQueryService : IAttachmentQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public AttachmentQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AttachmentDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.Attachment.Where(x => x.Id == id).ProjectToType<AttachmentDto>().FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<AttachmentDto>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await _context.Attachment
            .Where(x => ids.Contains(x.Id))
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<AttachmentDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<AttachmentDto>> GetListByOwnerAsync(string ownerType, long ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Attachment
            .Where(x => x.OwnerType == ownerType && x.OwnerId == ownerId)
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<AttachmentDto>()
            .ToListAsync(cancellationToken);
    }
}