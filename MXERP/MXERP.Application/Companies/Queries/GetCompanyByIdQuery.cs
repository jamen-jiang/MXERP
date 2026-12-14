using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Companies.Queries;

/// <summary>
/// 按Id取公司
/// </summary>
public sealed class GetCompanyByIdQuery : IQuery<CompanyDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">公司Id</param>
    public GetCompanyByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取公司查询处理器
/// </summary>
[TransientService]
public sealed class GetCompanyByIdQueryHandler : IQueryHandler<GetCompanyByIdQuery, CompanyDto>
{
    private readonly ICompanyQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">公司查询服务</param>
    public GetCompanyByIdQueryHandler(ICompanyQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<CompanyDto> HandleAsync(GetCompanyByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("公司不存在!");
    }
}
