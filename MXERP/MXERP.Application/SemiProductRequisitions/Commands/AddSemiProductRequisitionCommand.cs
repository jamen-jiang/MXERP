using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SemiProductRequisitions;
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
        List<SemiProductRequisitionItemPayload> items
    )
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
public sealed class AddSemiProductRequisitionCommandHandler
    : ICommandHandler<AddSemiProductRequisitionCommand, long>
{
    private readonly ISemiProductRequisitionRepository _repository;
    private readonly SemiProductRequisitionDomainService _semiProductRequisitionDomainService;

    public AddSemiProductRequisitionCommandHandler(
        ISemiProductRequisitionRepository repository,
        SemiProductRequisitionDomainService semiProductRequisitionDomainService
    )
    {
        _repository = repository;
        _semiProductRequisitionDomainService = semiProductRequisitionDomainService;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.SalesForecastId")]
    public async Task<long> HandleAsync(
        AddSemiProductRequisitionCommand command,
        CancellationToken cancellationToken
    )
    {
        SemiProductRequisition model = await _semiProductRequisitionDomainService.CreateAsync(
            command.SalesForecastId,
            command.StorageRegion,
            command.DeliveryTime,
            command.ApplicationReason,
            command.Remark,
            cancellationToken
        );
        _semiProductRequisitionDomainService.SyncSemiProductRequisitionItems(
            model,
            command.Items.Select(x => x.ToData()).ToList()
        );

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
