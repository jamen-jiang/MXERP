using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Users;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Users.Commands;

/// <summary>
/// 删除用户命令(对应 Java 的 RemoveUserCommand)
/// </summary>
public sealed class RemoveUserCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">用户Id</param>
    public RemoveUserCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 用户Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除用户处理器
/// </summary>
[TransientService]
public sealed class RemoveUserCommandHandler : ICommandHandler<RemoveUserCommand>
{
    private readonly IUserRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">用户仓储</param>
    public RemoveUserCommandHandler(IUserRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.User, "command.Id")]
    public async Task HandleAsync(RemoveUserCommand command, CancellationToken cancellationToken)
    {
        User user = await _repository.FindAsync(command.Id, cancellationToken) ?? throw new UserFriendlyException($"用户{command.Id}不存在!");

        user.Delete();

        // 聚合已标删除, 走 UpdateAsync 让软删字段落库
        await _repository.UpdateAsync(user, autoSave: true, cancellationToken: cancellationToken);
    }
}
