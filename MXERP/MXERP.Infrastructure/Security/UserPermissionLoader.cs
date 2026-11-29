using Microsoft.EntityFrameworkCore;
using MXERP.Application.Security;
using MXERP.Domain.Apps;
using MXERP.Domain.Departments;
using MXERP.Domain.Posts;
using MXERP.Domain.Privileges;
using MXERP.Domain.Ranks;
using MXERP.Domain.Users;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.Security;

/// <summary>
/// 用户权限加载器(对应 Java 的 UserPermissionLoader)
/// <para>展开顺序: 用户 -> 岗位 -> 部门/职级(含子孙) -> 岗位角色 + 用户角色 -> 权限(Privilege) -> 应用(App.License)。</para>
/// <para>角色Id含 1(ADMIN_ROLE_ID) 视为超级管理员, 直接拿全部非资源应用的 License。</para>
/// </summary>
[ScopedService]
public class UserPermissionLoader : IUserPermissionLoader
{
    /// <summary>
    /// 超级管理员角色Id(与 Java 一致)
    /// </summary>
    public const long AdminRoleId = 1L;

    private readonly IPostRepository _postRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IRankRepository _rankRepository;
    private readonly IPrivilegeRepository _privilegeRepository;
    private readonly IAppRepository _appRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="postRepository">岗位仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="rankRepository">职级仓储</param>
    /// <param name="privilegeRepository">权限仓储</param>
    /// <param name="appRepository">应用仓储</param>
    public UserPermissionLoader(
        IPostRepository postRepository,
        IDepartmentRepository departmentRepository,
        IRankRepository rankRepository,
        IPrivilegeRepository privilegeRepository,
        IAppRepository appRepository)
    {
        _postRepository = postRepository;
        _departmentRepository = departmentRepository;
        _rankRepository = rankRepository;
        _privilegeRepository = privilegeRepository;
        _appRepository = appRepository;
    }

    /// <inheritdoc />
    public async Task<UserPermissionData> LoadAsync(User user, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        long[] userRoleIds = user.UserRoles.Select(x => x.RoleId).Distinct().ToArray();
        long[] userPostIds = user.UserPosts.Select(x => x.PostId).Distinct().ToArray();

        List<Post> userPosts = userPostIds.Length == 0
            ? []
            : await _postRepository.GetListByIdsAsync(userPostIds, cancellationToken);

        long[] userDepartmentIds = userPosts.Select(x => x.DepartmentId).Distinct().ToArray();
        long[] userRankIds = userPosts.Select(x => x.RankId).Distinct().ToArray();

        List<Department> userDepartments = userDepartmentIds.Length == 0
            ? []
            : await _departmentRepository.GetListByIdsAsync(userDepartmentIds, cancellationToken);

        long[] userCompanyIds = userDepartments.Select(x => x.CompanyId).Distinct().ToArray();

        List<Department> allDepartments = userDepartmentIds.Length == 0
            ? []
            : await _departmentRepository.GetListByIdsOrDescendantsAsync(userDepartmentIds, cancellationToken);

        List<Rank> allRanks = userRankIds.Length == 0
            ? []
            : await _rankRepository.GetListByIdsOrDescendantsAsync(userRankIds, cancellationToken);

        long[] allDepartmentIds = allDepartments.Select(x => x.Id).Distinct().ToArray();
        long[] allRankIds = allRanks.Select(x => x.Id).Distinct().ToArray();

        List<Post> allPosts = allDepartmentIds.Length == 0 || allRankIds.Length == 0
            ? []
            : await _postRepository.GetListByDepartmentIdsAndRankIdsAsync(allDepartmentIds, allRankIds, cancellationToken);

        long[] allPostIds = allPosts.Select(x => x.Id).Distinct().ToArray();

        if (userRoleIds.Contains(AdminRoleId))
        {
            List<App> allApps = await _appRepository.GetListAsync(includeDetails: false, cancellationToken);
            List<App> accessibleApps = allApps.Where(x => x.Type != nameof(AppTypeEnum.Resource)).ToList();

            return new UserPermissionData(
                SuperAdmin: true,
                CompanyIds: userCompanyIds,
                DepartmentIds: allDepartmentIds,
                PostIds: allPostIds,
                RankIds: allRankIds,
                AppIds: accessibleApps.Select(x => x.Id).ToArray(),
                Licenses: accessibleApps.Where(x => !string.IsNullOrWhiteSpace(x.License)).Select(x => x.License!).Distinct().ToArray());
        }

        long[] allPostRoleIds = allPosts.SelectMany(x => x.PostRoles).Select(x => x.RoleId).Distinct().ToArray();

        List<long> appIds = [];
        appIds.AddRange(await GetAccessValuesAsync(MasterEnum.User, [user.Id], cancellationToken));
        appIds.AddRange(await GetAccessValuesAsync(MasterEnum.Role, userRoleIds, cancellationToken));
        appIds.AddRange(await GetAccessValuesAsync(MasterEnum.Role, allPostRoleIds, cancellationToken));

        long[] distinctAppIds = appIds.Distinct().ToArray();
        List<App> apps = distinctAppIds.Length == 0 ? [] : await GetAppsAsync(distinctAppIds, cancellationToken);
        List<App> permittedApps = apps.Where(x => x.Type != nameof(AppTypeEnum.Resource)).ToList();

        return new UserPermissionData(
            SuperAdmin: false,
            CompanyIds: userCompanyIds,
            DepartmentIds: allDepartmentIds,
            PostIds: allPostIds,
            RankIds: allRankIds,
            AppIds: permittedApps.Select(x => x.Id).ToArray(),
            Licenses: permittedApps.Where(x => !string.IsNullOrWhiteSpace(x.License)).Select(x => x.License!).Distinct().ToArray());
    }

    /// <summary>
    /// 取指定权限对象上配置的应用Id
    /// </summary>
    /// <param name="master">权限对象类型</param>
    /// <param name="masterValues">权限对象Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>应用Id列表</returns>
    private async Task<List<long>> GetAccessValuesAsync(MasterEnum master, IReadOnlyCollection<long> masterValues, CancellationToken cancellationToken)
    {
        if (masterValues.Count == 0)
        {
            return [];
        }

        string masterName = master.ToString();
        long[] values = masterValues.Distinct().ToArray();
        return await (await _privilegeRepository.GetQueryableAsync())
            .Where(x => x.Master == masterName && values.Contains(x.MasterValue))
            .Select(x => x.AccessValue)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 按Id批量取应用
    /// </summary>
    /// <param name="appIds">应用Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>应用列表</returns>
    private async Task<List<App>> GetAppsAsync(IReadOnlyCollection<long> appIds, CancellationToken cancellationToken)
    {
        long[] values = appIds.Distinct().ToArray();
        return await (await _appRepository.GetQueryableAsync()).Where(x => values.Contains(x.Id)).ToListAsync(cancellationToken);
    }
}
