using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Commands;

/// <summary>
/// 提交销售预测
/// </summary>
public sealed class CommitSalesForecastCommand : ICommand
{
    public CommitSalesForecastCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 销售预测Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 提交销售预测处理器
/// </summary>
[TransientService]
public sealed class CommitSalesForecastCommandHandler : ICommandHandler<CommitSalesForecastCommand>
{
    private readonly ISalesForecastRepository _repository;

    public CommitSalesForecastCommandHandler(ISalesForecastRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.Id")]
    public async Task HandleAsync(CommitSalesForecastCommand command, CancellationToken cancellationToken)
    {
        SalesForecast model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.Id}不存在!");
        model.Commit();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
