using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MXERP.Domain.Departments;
using MXERP.Domain.Posts;
using MXERP.Domain.Ranks;
using MXERP.Domain.Users;
using Snow.DependencyInjection;

namespace MXERP.Application.Workflows;

/// <summary>
/// 直接上级计算(对应 Java SupervisorFinder)
/// </summary>
/// <remarks>
/// 规则与 Java 保持一致:
/// <list type="number">
/// <item>取用户的岗位, 按部门过滤;</item>
/// <item>每个岗位按部门链 + 职级链找候选岗位;</item>
/// <item>从最高职级向下, 返回第一个有人的职级下所有用户;</item>
/// <item>多个岗位的结果合并去重。</item>
/// </list>
/// </remarks>
[ScopedService]
public sealed class SupervisorFinder : ISupervisorFinder
{
    private readonly IUserRepository _userRepository;
    private readonly IPostRepository _postRepository;
    private readonly IRankRepository _rankRepository;
    private readonly IDepartmentRepository _departmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="postRepository">岗位仓储</param>
    /// <param name="rankRepository">职级仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    public SupervisorFinder(
        IUserRepository userRepository,
        IPostRepository postRepository,
        IRankRepository rankRepository,
        IDepartmentRepository departmentRepository)
    {
        _userRepository = userRepository;
        _postRepository = postRepository;
        _rankRepository = rankRepository;
        _departmentRepository = departmentRepository;
    }

    /// <inheritdoc />
    public async Task<List<long>> FindSupervisorsAsync(long userId, long? departmentId, CancellationToken cancellationToken = default)
    {
        User? user = await _userRepository.GetWithDetailsAsync(userId, cancellationToken);
        if (user is null)
        {
            return [];
        }

        List<long> postIds = user.UserPosts
            .Where(x => !x.IsDeleted)
            .Select(x => x.PostId)
            .Distinct()
            .ToList();
        if (postIds.Count == 0)
        {
            return [];
        }

        List<Post> posts = await _postRepository.GetListByIdsAsync(postIds, cancellationToken);
        if (departmentId.HasValue)
        {
            posts = posts.Where(x => x.DepartmentId == departmentId.Value).ToList();
        }

        if (posts.Count == 0)
        {
            return [];
        }

        List<long> result = [];
        HashSet<long> seen = [];
        foreach (Post post in posts)
        {
            List<long> supervisors = await FindSupervisorsForPostAsync(post, cancellationToken);
            foreach (long supervisor in supervisors)
            {
                if (seen.Add(supervisor))
                {
                    result.Add(supervisor);
                }
            }
        }

        return result;
    }

    /// <summary>
    /// 针对单个岗位, 找它的直接上级
    /// </summary>
    /// <param name="post">岗位</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>上级用户Id列表</returns>
    private async Task<List<long>> FindSupervisorsForPostAsync(Post post, CancellationToken cancellationToken)
    {
        HashSet<long> departmentIds = await ResolveDepartmentChainAsync(post.DepartmentId, cancellationToken);
        List<long> rankIds = await ResolveRankChainAsync(post.RankId, cancellationToken);
        if (rankIds.Count == 0)
        {
            return [];
        }

        List<Post> parentPosts = await _postRepository.GetListByDepartmentIdsAndRankIdsAsync(
            departmentIds,
            rankIds,
            cancellationToken);
        if (parentPosts.Count == 0)
        {
            return [];
        }

        Dictionary<long, List<Post>> byRank = parentPosts
            .GroupBy(x => x.RankId)
            .ToDictionary(x => x.Key, x => x.ToList());

        for (int i = rankIds.Count - 1; i >= 0; i--)
        {
            if (!byRank.TryGetValue(rankIds[i], out List<Post>? candidates) || candidates.Count == 0)
            {
                continue;
            }

            List<long> candidatePostIds = candidates.Select(x => x.Id).Distinct().ToList();
            List<User> users = await _userRepository.GetListByPostIdsAsync(candidatePostIds, cancellationToken);
            if (users.Count > 0)
            {
                return users.Select(x => x.Id).Distinct().ToList();
            }
        }

        return [];
    }

    /// <summary>
    /// 部门链: 当前部门 + 所有祖先部门
    /// </summary>
    /// <param name="departmentId">部门Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>部门Id集合</returns>
    private async Task<HashSet<long>> ResolveDepartmentChainAsync(long departmentId, CancellationToken cancellationToken)
    {
        HashSet<long> departmentIds = [departmentId];
        Department? department = await _departmentRepository.FindAsync(departmentId, cancellationToken);
        if (department?.Level is not { Length: > 0 } level)
        {
            return departmentIds;
        }

        foreach (string part in level.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (long.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out long id))
            {
                departmentIds.Add(id);
            }
        }

        return departmentIds;
    }

    /// <summary>
    /// 职级链(从低到高, 末尾最高)
    /// </summary>
    /// <param name="rankId">职级Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>职级Id列表</returns>
    private async Task<List<long>> ResolveRankChainAsync(long rankId, CancellationToken cancellationToken)
    {
        Rank? rank = await _rankRepository.FindAsync(rankId, cancellationToken);
        if (rank?.Level is not { Length: > 0 } level)
        {
            return [];
        }

        return level
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(part => long.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out long id) ? id : 0L)
            .Where(id => id > 0)
            .ToList();
    }
}
