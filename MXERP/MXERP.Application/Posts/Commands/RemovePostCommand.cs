using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Posts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Posts.Commands;

/// <summary>
/// 删除岗位命令(对应 Java 的 RemovePostCommand)
/// </summary>
public sealed class RemovePostCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">岗位Id</param>
    public RemovePostCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 岗位Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除岗位处理器
/// </summary>
[TransientService]
public sealed class RemovePostCommandHandler : ICommandHandler<RemovePostCommand>
{
    private readonly IPostRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">岗位仓储</param>
    public RemovePostCommandHandler(IPostRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Post, "command.Id")]
    public async Task HandleAsync(RemovePostCommand command, CancellationToken cancellationToken)
    {
        Post post = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"岗位{command.Id}不存在!");

        // 先走领域对象的 Delete(): 仓储的 DeleteAsync 只是把实体标记为 Deleted, 不会触发聚合自身的校验
        post.Delete();

        await _repository.UpdateAsync(post, autoSave: true, cancellationToken: cancellationToken);
    }
}
