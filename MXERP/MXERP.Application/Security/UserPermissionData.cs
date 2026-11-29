namespace MXERP.Application.Security;

/// <summary>
/// 用户权限数据(对应 Java 的 UserPermissionLoader.UserPermissionData)
/// </summary>
/// <param name="SuperAdmin">是否超级管理员(角色Id含 1)</param>
/// <param name="CompanyIds">可见公司Id集合</param>
/// <param name="DepartmentIds">可见部门Id集合(含子级)</param>
/// <param name="PostIds">可见岗位Id集合</param>
/// <param name="RankIds">可见职级Id集合(含子级)</param>
/// <param name="AppIds">可见应用Id集合(已排除资源类型)</param>
/// <param name="Licenses">权限标识集合(写入令牌的 permission 声明)</param>
public sealed record UserPermissionData(
    bool SuperAdmin,
    IReadOnlyCollection<long> CompanyIds,
    IReadOnlyCollection<long> DepartmentIds,
    IReadOnlyCollection<long> PostIds,
    IReadOnlyCollection<long> RankIds,
    IReadOnlyCollection<long> AppIds,
    IReadOnlyCollection<string> Licenses);
