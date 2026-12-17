using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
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
    /// <summary>
    /// 销售预测Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改销售预测处理器
/// </summary>
[TransientService]
public sealed class ModifySalesForecastCommandHandler : ICommandHandler<ModifySalesForecastCommand, long>
{
    private readonly ISalesForecastRepository _repository;
    private readonly SalesForecastDomainService _salesForecastDomainService;

    public ModifySalesForecastCommandHandler(ISalesForecastRepository repository, SalesForecastDomainService salesForecastDomainService)
    {
        _repository = repository;
        _salesForecastDomainService = salesForecastDomainService;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.Id")]
    public async Task<long> HandleAsync(ModifySalesForecastCommand command, CancellationToken cancellationToken)
    {
        SalesForecast model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.Id}不存在!");

        model.Update(command.DepartmentId, command.CustomerId, command.ProjectName, command.SalesRegion, command.LaunchTime);
        List<SalesForecastItemData> salesForecastItems = command.Items
            .Select(x => new SalesForecastItemData(
                x.SalesCode,
                x.SalesName,
                x.BrandCode,
                x.Type,
                x.Month1Qty,
                x.Month2Qty,
                x.Month3Qty,
                x.Month4Qty,
                x.Month5Qty,
                x.Month6Qty))
            .ToList();

        _salesForecastDomainService.SyncSalesForecastItems(model, salesForecastItems);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
