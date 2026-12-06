using Microsoft.EntityFrameworkCore;
using Mapster;
using MXERP.Application.Emails.Queries;
using MXERP.Domain.Emails;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Emails;

/// <summary>
/// 邮件查询服务(对应 Java 的 EmailQueryServiceImpl)
/// <para>投影统一走 <c>ProjectToType</c>: 附件的排序与 Exception 列名对齐在
/// <c>EmailMappingProfile</c> 里声明, 由 Mapster 翻译成 SQL。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class EmailQueryService : IEmailQueryService
{
    private readonly IReadOnlyRepository<Email> _emailRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="emailRepository">邮件只读仓储</param>
    public EmailQueryService(
        IReadOnlyRepository<Email> emailRepository)
    {
        _emailRepository = emailRepository;
    }

    /// <inheritdoc />
    public async Task<EmailDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Email> queryable = await _emailRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == id)
            .ProjectToType<EmailDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EmailDto>> GetPageAsync(GetPageEmailsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Email> queryable = await _emailRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.To.IsNullOrWhiteSpace(), x => x.To.Contains(query.To!))
            .WhereIf(!query.Cc.IsNullOrWhiteSpace(), x => x.Cc != null && x.Cc.Contains(query.Cc!))
            .WhereIf(!query.Subject.IsNullOrWhiteSpace(), x => x.Subject.Contains(query.Subject!))
            .WhereIf(!query.From.IsNullOrWhiteSpace(), x => x.From.Contains(query.From!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!))
            .WhereIf(query.SendedTimeStart is not null, x => x.SendedTime != null && x.SendedTime >= query.SendedTimeStart)
            .WhereIf(query.SendedTimeEnd is not null, x => x.SendedTime != null && x.SendedTime <= query.SendedTimeEnd)
            .WhereIf(query.IsSuccess is not null, x => x.IsSuccess == query.IsSuccess);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<EmailDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<EmailDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<EmailDto>(totalCount, list);
    }
}
