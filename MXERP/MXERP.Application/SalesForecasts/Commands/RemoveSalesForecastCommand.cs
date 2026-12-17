using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Commands;

/// <summary>
/// 删除销售预测
/// </summary>
public sealed class RemoveSalesForecastCommand : ICommand
{
    public RemoveSalesForecastCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 销售预测Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除销售预测处理器
/// </summary>
[TransientService]
public sealed class RemoveSalesForecastCommandHandler : ICommandHandler<RemoveSalesForecastCommand>
{
    private readonly ISalesForecastRepository _repository;

    public RemoveSalesForecastCommandHandler(ISalesForecastRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.Id")]
    public async Task HandleAsync(RemoveSalesForecastCommand command, CancellationToken cancellationToken)
    {
        SalesForecast model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.Id}不存在!");
        if (model.Status != nameof(SalesForecastStatusEnum.Pending))
        {
            throw new UserFriendlyException("只有待提交的销售预测才能删除!");
        }

        await _repository.DeleteAsync(model, autoSave: true, cancellationToken);
    }
}