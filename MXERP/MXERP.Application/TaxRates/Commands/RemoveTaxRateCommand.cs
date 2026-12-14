using MXERP.Domain.TaxRates;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.TaxRates.Commands;

/// <summary>
/// 删除税率命令(对应 Java 的 RemoveTaxRateCommand)
/// </summary>
public sealed class RemoveTaxRateCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">税率Id</param>
    public RemoveTaxRateCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 税率Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除税率处理器
/// </summary>
[TransientService]
public sealed class RemoveTaxRateCommandHandler : ICommandHandler<RemoveTaxRateCommand>
{
    private readonly ITaxRateRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">税率仓储</param>
    public RemoveTaxRateCommandHandler(ITaxRateRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.TaxRate, "command.Id")]
    public async Task HandleAsync(RemoveTaxRateCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"税率{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken: cancellationToken);
    }
}
