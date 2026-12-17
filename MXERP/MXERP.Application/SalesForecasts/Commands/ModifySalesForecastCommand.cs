using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Commands;

/// <summary>
/// 修改销售预测
/// </summary>
public sealed class ModifySalesForecastCommand : AddSalesForecastCommand
{

    public ModifySalesForecastCommand(
        long id,
        DateTime launchTime,
        long departmentId,
        long customerId,
        string? projectName,
        string salesRegion,
        List<SalesForecastItemPayload> items
    )
        : base(launchTime, departmentId, customerId, projectName, salesRegion, items)
    {
        Id = id;
    }
    public long Id { get; private set; }
}

/// <summary>
/// 修改销售预测处理器
/// </summary>
[TransientService]
public sealed class ModifySalesForecastCommandHandler : ICommandHandler<ModifySalesForecastCommand, long>
{
    private readonly ISalesForecastRepository _repository;

    public ModifySalesForecastCommandHandler(ISalesForecastRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.Id")]
    public async Task<long> HandleAsync(ModifySalesForecastCommand command, CancellationToken cancellationToken)
    {
        SalesForecast model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.Id}不存在!");

        model.Update(command.DepartmentId, command.CustomerId, command.ProjectName, command.SalesRegion, command.LaunchTime);
        model.RemoveAllItems();
        AddSalesForecastCommandHandler.AddItems(model, command.Items);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
