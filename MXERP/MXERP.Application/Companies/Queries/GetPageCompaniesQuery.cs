using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Companies.Queries;

/// <summary>
/// 分页查询公司: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageCompaniesQuery : PagedResultRequestDto, IQuery<PagedResultDto<CompanyDto>>
{
    /// <summary>
    /// 公司代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 公司名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询公司处理器
/// </summary>
[TransientService]
public sealed class GetPageCompaniesQueryHandler : IQueryHandler<GetPageCompaniesQuery, PagedResultDto<CompanyDto>>
{
    private readonly ICompanyQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">公司查询服务</param>
    public GetPageCompaniesQueryHandler(ICompanyQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<CompanyDto>> HandleAsync(GetPageCompaniesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
