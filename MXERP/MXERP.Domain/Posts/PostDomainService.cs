using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Posts;

[ScopedService]
public class PostDomainService
{
    private readonly PostFactory _factory;
    private readonly IPostRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">岗位工厂</param>
    /// <param name="repository">仓储</param>
    public PostDomainService(PostFactory factory, IPostRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 修改岗位(按Id查询后修改)
    /// </summary>
    /// <param name="id">岗位Id</param>
    /// <param name="name">岗位名称</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="rankId">职级Id</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="roleIds">角色Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回岗位</returns>
    public async Task<Post> ModifyAsync(long id, string name, long departmentId, long rankId, string? remark, List<long> roleIds, CancellationToken cancellationToken = default)
    {
        Post? post = await _repository.FindAsync(id, cancellationToken);
        if (post is null)
        {
            throw new UserFriendlyException("岗位不存在!");
        }

        await ModifyAsync(post, name, departmentId, rankId, remark, roleIds, cancellationToken);
        return post;
    }

    /// <summary>
    /// 修改岗位(使用已有聚合)
    /// </summary>
    /// <param name="post">岗位聚合</param>
    /// <param name="name">岗位名称</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="rankId">职级Id</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="roleIds">角色Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task ModifyAsync(Post post, string name, long departmentId, long rankId, string? remark, List<long> roleIds, CancellationToken cancellationToken = default)
    {
        post.Modify(name, departmentId, rankId, remark, roleIds);
        return Task.CompletedTask;
    }
}
