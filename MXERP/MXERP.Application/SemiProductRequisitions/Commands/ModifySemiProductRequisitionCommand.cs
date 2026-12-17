using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SemiProductRequisitions.Commands;

/// <summary>
/// 修改半成品备货申请
/// </summary>
public sealed class ModifySemiProductRequisitionCommand : AddSemiProductRequisitionCommand
{
    public ModifySemiProductRequisitionCommand(
        long id,
        long salesForecastId,
        string storageRegion,
        DateTime deliveryTime,
        string? applicationReason,
        string? remark,
        List<SemiProductRequisitionItemPayload> items)
        : base(salesForecastId, storageRegion, deliveryTime, applicationReason, remark, items)
    {
        Id = id;
    }

    /// <summary>
    /// 半成品备货申请Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class ModifySemiProductRequisitionCommandHandler : ICommandHandler<ModifySemiProductRequisitionCommand, long>
{
    private readonly ISemiProductRequisitionRepository _repository;
    private readonly ISalesForecastRepository _salesForecastRepository;
    private readonly SemiProductRequisitionItemDomainService _semiProductRequisitionItemDomainService;

    public ModifySemiProductRequisitionCommandHandler(
        ISemiProductRequisitionRepository repository,
        ISalesForecastRepository salesForecastRepository,
        SemiProductRequisitionItemDomainService semiProductRequisitionItemDomainService)
    {
        _repository = repository;
        _salesForecastRepository = salesForecastRepository;
        _semiProductRequisitionItemDomainService = semiProductRequisitionItemDomainService;
    }

    [DistributedLock(EntityConst.SemiProductRequisition, "command.Id")]
    public async Task<long> HandleAsync(ModifySemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SemiProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"半成品备货申请:{command.Id}不存在!");

        SalesForecast forecast = await _salesForecastRepository.FindAsync(command.SalesForecastId, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"销售预估:{command.SalesForecastId}不存在!");
        if (forecast.Status != nameof(SalesForecastStatusEnum.Submitted))
        {
            throw new UserFriendlyException("只有已提交的销售预估才能生成半成品铺货!");
        }

        if (await _repository.ExistsBySalesForecastIdAsync(forecast.Id, excludeId: command.Id, cancellationToken: cancellationToken))
        {
            throw new UserFriendlyException($"销售预估:{command.SalesForecastId}已生成半成品备货申请, 不允许再次生成!");
        }

        model.Update(
            forecast.Id,
            forecast.Number,
            forecast.CustomerId,
            command.StorageRegion,
            command.DeliveryTime,
            command.ApplicationReason,
            command.Remark,
            forecast.Creator,
            forecast.DepartmentId,
            forecast.CreationTime);
        model.RemoveAllItems();

        foreach (SemiProductRequisitionItemPayload itemPayload in command.Items)
        {
            SemiProductRequisitionItem item = model.AddItem(itemPayload.SalesCode, itemPayload.ForecastQty);
            _semiProductRequisitionItemDomainService.SyncSkus(item, itemPayload.ToSkuData());
        }

        model.UpdateQty();

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
