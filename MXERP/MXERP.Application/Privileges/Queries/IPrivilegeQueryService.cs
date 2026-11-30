namespace MXERP.Application.Privileges.Queries;

/// <summary>
/// 权限查询服务(对应 Java 的 PrivilegeQueryService)
/// </summary>
public interface IPrivilegeQueryService
{
    /// <summary>
    /// 按主账号查询权限列表
    /// </summary>
    /// <param name="master">主账号类型</param>
    /// <param name="masterValue">主账号值</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>权限列表</returns>
    Task<List<PrivilegeDto>> GetListByMasterAsync(string master, long masterValue, CancellationToken cancellationToken = default);
}
