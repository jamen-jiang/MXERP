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
/// 添加半成品备货申请
/// </summary>
public class AddSemiProductRequisitionCommand : ICommand<long>
{
    public AddSemiProductRequisitionCommand(
        long salesForecastId,
        string storageRegion,
        DateTime deliveryTime,
        string? applicationReason,
        string? remark,
        List<SemiProductRequisitionItemPayload> items)
    {
        SalesForecastId = salesForecastId;
        StorageRegion = storageRegion;
        DeliveryTime = deliveryTime;
        ApplicationReason = applicationReason;
        Remark = remark;
        Items = items;
    }

    /// <summary>
    /// 销售预估Id
    /// </summary>
    public long SalesForecastId { get; private set; }
    /// <summary>
    /// 存货地区: POI/COL/TOL/ALM/BOL/VOL
    /// </summary>
    public string StorageRegion { get; private set; } = string.Empty;
    /// <summary>
    /// 交货时间
    /// </summary>
    public DateTime DeliveryTime { get; private set; }
    /// <summary>
    /// 申请原因(可空)
    /// </summary>
    public string? ApplicationReason { get; private set; }
    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
    /// <summary>
    /// 明细行列表(按销售代码聚合, 每行含规格行)
    /// </summary>
    public List<SemiProductRequisitionItemPayload> Items { get; private set; } = [];
}

/// <summary>
/// 添加半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class AddSemiProductRequisitionCommandHandler : ICommandHandler<AddSemiProductRequisitionCommand, long>
{
    private readonly ISemiProductRequisitionRepository _repository;
    private readonly ISalesForecastRepository _salesForecastRepository;
    private readonly ISerialNumberGenerator _serialNumberGenerator;
    private readonly SemiProductRequisitionItemDomainService _semiProductRequisitionItemDomainService;

    public AddSemiProductRequisitionCommandHandler(
        ISemiProductRequisitionRepository repository,
        ISalesForecastRepository salesForecastRepository,
        ISerialNumberGenerator serialNumberGenerator,
        SemiProductRequisitionItemDomainService semiProductRequisitionItemDomainService)
    {
        _repository = repository;
        _salesForecastRepository = salesForecastRepository;
        _serialNumberGenerator = serialNumberGenerator;
        _semiProductRequisitionItemDomainService = semiProductRequisitionItemDomainService;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.SalesForecastId")]
    public async Task<long> HandleAsync(AddSemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SalesForecast forecast = await _salesForecastRepository.FindAsync(command.SalesForecastId, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"销售预估:{command.SalesForecastId}不存在!");
        if (forecast.Status != nameof(SalesForecastStatusEnum.Submitted))
        {
            throw new UserFriendlyException("只有已提交的销售预估才能生成半成品铺货!");
        }

        if (await _repository.ExistsBySalesForecastIdAsync(forecast.Id, cancellationToken: cancellationToken))
        {
            throw new UserFriendlyException($"销售预估:{command.SalesForecastId}已生成半成品备货申请, 不允许再次生成!");
        }

        var model = new SemiProductRequisition(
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

        model.AssignNumber(await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken));
        foreach (SemiProductRequisitionItemPayload itemPayload in command.Items)
        {
            SemiProductRequisitionItem item = model.AddItem(itemPayload.SalesCode, itemPayload.ForecastQty);
            _semiProductRequisitionItemDomainService.SyncSkus(item, itemPayload.ToSkuData());
        }

        model.UpdateQty();

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }


}
