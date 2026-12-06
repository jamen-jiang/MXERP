using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Attachments.Queries;
using MXERP.Domain.Attachments;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Attachments;

/// <summary>
/// 附件查询服务
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class AttachmentQueryService : IAttachmentQueryService
{
    private readonly IReadOnlyRepository<Attachment> _attachmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attachmentRepository">附件只读仓储</param>
    public AttachmentQueryService(IReadOnlyRepository<Attachment> attachmentRepository)
    {
        _attachmentRepository = attachmentRepository;
    }

    /// <inheritdoc />
    public async Task<AttachmentDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Attachment> queryable = await _attachmentRepository.GetQueryableAsync();
        return await queryable.Where(x => x.Id == id).ProjectToType<AttachmentDto>().FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<AttachmentDto>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        IQueryable<Attachment> queryable = await _attachmentRepository.GetQueryableAsync();
        return await queryable
            .Where(x => ids.Contains(x.Id))
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<AttachmentDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<AttachmentDto>> GetListByOwnerAsync(string ownerType, long ownerId, CancellationToken cancellationToken = default)
    {
        IQueryable<Attachment> queryable = await _attachmentRepository.GetQueryableAsync();
        return await queryable
            .Where(x => x.OwnerType == ownerType && x.OwnerId == ownerId)
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<AttachmentDto>()
            .ToListAsync(cancellationToken);
    }
}
