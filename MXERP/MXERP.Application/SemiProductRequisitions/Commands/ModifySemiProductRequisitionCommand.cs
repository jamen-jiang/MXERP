using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SemiProductRequisitions;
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
    private readonly SemiProductRequisitionDomainService _semiProductRequisitionDomainService;

    public ModifySemiProductRequisitionCommandHandler(
        ISemiProductRequisitionRepository repository,
        SemiProductRequisitionDomainService semiProductRequisitionDomainService)
    {
        _repository = repository;
        _semiProductRequisitionDomainService = semiProductRequisitionDomainService;
    }

    [DistributedLock(EntityConst.SemiProductRequisition, "command.Id")]
    public async Task<long> HandleAsync(ModifySemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SemiProductRequisition model = await _semiProductRequisitionDomainService.UpdateAsync(
            command.Id,
            command.SalesForecastId,
            command.StorageRegion,
            command.DeliveryTime,
            command.ApplicationReason,
            command.Remark,
            cancellationToken);
        _semiProductRequisitionDomainService.SyncSemiProductRequisitionItems(model, command.Items.Select(x => x.ToData()).ToList());

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
