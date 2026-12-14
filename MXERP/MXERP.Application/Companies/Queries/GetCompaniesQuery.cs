using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Companies.Queries;

/// <summary>
/// 全部公司查询(下拉框用)
/// </summary>
public sealed class GetCompaniesQuery : IQuery<List<CompanyDto>>
{
}

/// <summary>
/// 全部公司查询处理器
/// <para>缓存注解挂在控制器动作上, 不挂在这里: 处理器由 Messaging 的登记器按接口裸登记, 拿不到 Castle 拦截器。</para>
/// </summary>
[TransientService]
public sealed class GetCompaniesQueryHandler : IQueryHandler<GetCompaniesQuery, List<CompanyDto>>
{
    private readonly ICompanyQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">公司查询服务</param>
    public GetCompaniesQueryHandler(ICompanyQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<CompanyDto>> HandleAsync(GetCompaniesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
