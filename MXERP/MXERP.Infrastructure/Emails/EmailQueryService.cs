using Microsoft.EntityFrameworkCore;
using MXERP.Application.Emails.Queries;
using MXERP.Domain.Emails;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Emails;

/// <summary>
/// 邮件查询服务(对应 Java 的 EmailQueryServiceImpl)
/// </summary>
[ScopedService]
public class EmailQueryService : IEmailQueryService
{
    private readonly IReadOnlyRepository<Email> _emailRepository;
    private readonly IReadOnlyRepository<EmailAttachment> _emailAttachmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="emailRepository">邮件只读仓储</param>
    /// <param name="emailAttachmentRepository">邮件附件只读仓储</param>
    public EmailQueryService(
        IReadOnlyRepository<Email> emailRepository,
        IReadOnlyRepository<EmailAttachment> emailAttachmentRepository)
    {
        _emailRepository = emailRepository;
        _emailAttachmentRepository = emailAttachmentRepository;
    }

    /// <inheritdoc />
    public async Task<EmailDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Email> queryable = await _emailRepository.GetQueryableAsync();

        Email? model = await queryable
            .Include(x => x.EmailAttachments)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return model is null ? null : ToDto(model);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EmailDto>> GetPageAsync(GetPageEmailsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<Email> queryable = await _emailRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.To.IsNullOrWhiteSpace(), x => x.To.Contains(query.To!))
            .WhereIf(!query.Cc.IsNullOrWhiteSpace(), x => x.Cc != null && x.Cc.Contains(query.Cc!))
            .WhereIf(!query.Subject.IsNullOrWhiteSpace(), x => x.Subject.Contains(query.Subject!))
            .WhereIf(!query.From.IsNullOrWhiteSpace(), x => x.From.Contains(query.From!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!))
            .WhereIf(query.SendedOnStart is not null, x => x.SendedOn != null && x.SendedOn >= query.SendedOnStart)
            .WhereIf(query.SendedOnEnd is not null, x => x.SendedOn != null && x.SendedOn <= query.SendedOnEnd)
            .WhereIf(query.IsSuccess is not null, x => x.IsSuccess == query.IsSuccess);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 附件挂在聚合内的集合上: 先分页拿邮件, 再按邮件Id批量取附件, 避免 Join 把行数放大影响分页
        List<Email> models = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        if (models.Count == 0)
        {
            return new PagedResultDto<EmailDto>(totalCount, []);
        }

        long[] ids = models.Select(x => x.Id).ToArray();
        IQueryable<EmailAttachment> attachmentQueryable = await _emailAttachmentRepository.GetQueryableAsync();
        List<EmailAttachmentDto> attachments = await attachmentQueryable
            .Where(x => x.EmailId != null && ids.Contains(x.EmailId.Value))
            .OrderBy(x => x.Id)
            .Select(x => new EmailAttachmentDto { EmailId = x.EmailId, FileName = x.FileName })
            .ToListAsync(cancellationToken);

        ILookup<long?, EmailAttachmentDto> attachmentLookup = attachments.ToLookup(x => x.EmailId);
        List<EmailDto> list = models.Select(model => ToDto(model, attachmentLookup)).ToList();

        return new PagedResultDto<EmailDto>(totalCount, list);
    }

    private static EmailDto ToDto(Email model, ILookup<long?, EmailAttachmentDto>? attachmentLookup = null)
    {
        IEnumerable<EmailAttachmentDto> attachments = attachmentLookup is null
            ? model.GetEmailAttachments()
                .OrderBy(x => x.Id)
                .Select(x => new EmailAttachmentDto { EmailId = x.EmailId, FileName = x.FileName })
            : attachmentLookup[model.Id];

        return new EmailDto
        {
            Id = model.Id,
            To = model.To,
            Cc = model.Cc,
            Subject = model.Subject,
            Content = model.Content,
            From = model.From,
            Name = model.Name,
            IsSuccess = model.IsSuccess,
            ErrorMessage = model.ErrorMessage,
            Exception = model.ExceptionText,
            SendedOn = model.SendedOn,
            CreatorId = model.CreatorId,
            Creator = model.Creator,
            CreationTime = model.CreationTime,
            LastModifierId = model.LastModifierId,
            LastModifier = model.LastModifier,
            LastModificationTime = model.LastModificationTime,
            EmailAttachments = attachments.ToList(),
        };
    }
}
