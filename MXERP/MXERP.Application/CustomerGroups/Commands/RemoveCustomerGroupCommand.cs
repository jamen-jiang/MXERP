using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.CustomerGroups;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.CustomerGroups.Commands;

/// <summary>
/// 删除客户分组命令
/// </summary>
public sealed class RemoveCustomerGroupCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">客户分组Id</param>
    public RemoveCustomerGroupCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除客户分组处理器
/// </summary>
[TransientService]
public sealed class RemoveCustomerGroupCommandHandler : ICommandHandler<RemoveCustomerGroupCommand>
{
    private readonly ICustomerGroupRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">客户分组仓储</param>
    public RemoveCustomerGroupCommandHandler(ICustomerGroupRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.CustomerGroup, "command.Id")]
    public async Task HandleAsync(RemoveCustomerGroupCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"客户分组{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken: cancellationToken);
    }
}
