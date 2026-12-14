using MXERP.Domain.Emails;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Emails.Commands;

/// <summary>
/// 删除邮件命令(对应 Java 的 RemoveEmailCommand)
/// </summary>
public sealed class RemoveEmailCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">邮件Id</param>
    public RemoveEmailCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 邮件Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 删除邮件处理器
/// </summary>
[TransientService]
public sealed class RemoveEmailCommandHandler : ICommandHandler<RemoveEmailCommand>
{
    private readonly IEmailRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">邮件仓储</param>
    public RemoveEmailCommandHandler(IEmailRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Email, "command.Id")]
    public async Task HandleAsync(RemoveEmailCommand command, CancellationToken cancellationToken)
    {
        Email model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"邮件{command.Id}不存在!");

        // 软删必须走领域方法: EfCoreRepository.DeleteAsync 只做 Remove, 不会把 IsDeleted 置位
        model.Delete();

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
