using MXERP.Domain.Currencies;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Currencies.Commands;

/// <summary>
/// 删除币种命令(对应 Java 的 RemoveCurrencyCommand)
/// </summary>
public sealed class RemoveCurrencyCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">币种Id</param>
    public RemoveCurrencyCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 币种Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除币种处理器
/// </summary>
[TransientService]
public sealed class RemoveCurrencyCommandHandler : ICommandHandler<RemoveCurrencyCommand>
{
    private readonly ICurrencyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">币种仓储</param>
    public RemoveCurrencyCommandHandler(ICurrencyRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Currency, "command.Id")]
    public async Task HandleAsync(RemoveCurrencyCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"币种{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken: cancellationToken);
    }
}
