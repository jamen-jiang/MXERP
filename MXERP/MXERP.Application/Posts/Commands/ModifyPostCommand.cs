using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Posts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Posts.Commands;

/// <summary>
/// 修改岗位命令(对应 Java 的 ModifyPostCommand)
/// </summary>
/// <remarks>继承 <see cref="AddPostCommand"/>, 只多一个 Id, 与 Java 的 ModifyPostCommand extends AddPostCommand 一致。</remarks>
public sealed class ModifyPostCommand : AddPostCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">岗位Id</param>
    /// <param name="name">岗位名称</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="rankId">职级Id</param>
    /// <param name="remark">备注</param>
    /// <param name="roleIds">角色Id列表</param>
    public ModifyPostCommand(long id, string name, long departmentId, long rankId, string? remark, List<long>? roleIds)
        : base(name, departmentId, rankId, remark, roleIds)
    {
        Id = id;
    }

    /// <summary>
    /// 岗位Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改岗位处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddPostCommand"/>, 因此也带返回值, 返回被修改的岗位Id。</remarks>
[TransientService]
public sealed class ModifyPostCommandHandler : ICommandHandler<ModifyPostCommand, long>
{
    private readonly IPostDomainService _domainService;
    private readonly IPostRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">岗位领域服务</param>
    /// <param name="repository">岗位仓储</param>
    public ModifyPostCommandHandler(IPostDomainService domainService, IPostRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Post, "command.Id")]
    public async Task<long> HandleAsync(ModifyPostCommand command, CancellationToken cancellationToken)
    {
        Post post = await _domainService.ModifyAsync(command.Id, command.Name, command.DepartmentId, command.RankId, command.Remark, command.RoleIds, cancellationToken);

        await _repository.UpdateAsync(post, autoSave: true, cancellationToken: cancellationToken);

        return post.Id;
    }
}
