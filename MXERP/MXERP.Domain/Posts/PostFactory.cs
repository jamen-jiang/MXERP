using Snow.DependencyInjection;

namespace MXERP.Domain.Posts;

[ScopedService]
public class PostFactory
{
    private readonly IPostRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓储</param>
    public PostFactory(IPostRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建岗位
    /// </summary>
    /// <param name="name">岗位名称</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="rankId">职级Id</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="roleIds">角色Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回岗位</returns>
    public Task<Post> CreateAsync(string name, long departmentId, long rankId, string? remark, List<long> roleIds, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new Post(name, departmentId, rankId, remark, roleIds));
    }
}
