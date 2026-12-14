using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Privileges.Queries;

/// <summary>
/// 按主账号查询权限(对应 Java 的 GetPrivilegesByMasterQuery)
/// </summary>
public sealed class GetPrivilegesByMasterQuery : IQuery<List<PrivilegeDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetPrivilegesByMasterQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="master">主账号类型</param>
    /// <param name="masterValue">主账号值</param>
    public GetPrivilegesByMasterQuery(string master, long masterValue)
    {
        Master = master;
        MasterValue = masterValue;
    }

    /// <summary>
    /// 主账号类型
    /// </summary>
    public string Master { get; set; } = string.Empty;

    /// <summary>
    /// 主账号值
    /// </summary>
    public long MasterValue { get; set; }
}

/// <summary>
/// 按主账号查询权限处理器
/// </summary>
[TransientService]
public sealed class GetPrivilegesByMasterQueryHandler : IQueryHandler<GetPrivilegesByMasterQuery, List<PrivilegeDto>>
{
    private readonly IPrivilegeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">权限查询服务</param>
    public GetPrivilegesByMasterQueryHandler(IPrivilegeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<PrivilegeDto>> HandleAsync(GetPrivilegesByMasterQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListByMasterAsync(query.Master, query.MasterValue, cancellationToken);
    }
}
