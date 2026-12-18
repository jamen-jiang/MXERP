using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Commands;

/// <summary>
/// 修改成品备货申请
/// </summary>
public sealed class ModifyEndProductRequisitionCommand : AddEndProductRequisitionCommand
{

    public ModifyEndProductRequisitionCommand(
        long id,
        long departmentId,
        long customerId,
        string storageRegion,
        string applicationReason,
        string package,
        string engraving,
        DateTime deliveryTime,
        DateTime launchTime,
        string? remark,
        List<EndProductRequisitionItemPayload> items
    )
        : base(departmentId, customerId, storageRegion, applicationReason, package, engraving, deliveryTime, launchTime, remark, items)
    {
        Id = id;
    }
    /// <summary>
    /// 成品备货申请Id
    /// </summary>
    public long Id { get; private set; }
}
/// <summary>
/// 修改成品备货申请处理器
/// </summary>
[TransientService]
public sealed class ModifyEndProductRequisitionCommandHandler : ICommandHandler<ModifyEndProductRequisitionCommand, long>
{
    private readonly IEndProductRequisitionRepository _repository;
    private readonly EndProductRequisitionDomainService _endProductRequisitionDomainService;

    public ModifyEndProductRequisitionCommandHandler(
        IEndProductRequisitionRepository repository,
        EndProductRequisitionDomainService endProductRequisitionDomainService)
    {
        _repository = repository;
        _endProductRequisitionDomainService = endProductRequisitionDomainService;
    }

    [DistributedLock(EntityConst.EndProductRequisition, "command.Id")]
    public async Task<long> HandleAsync(ModifyEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        EndProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"成品备货申请:{command.Id}不存在!");

        model.Update(
            command.DepartmentId,
            command.CustomerId,
            command.StorageRegion,
            command.ApplicationReason,
            command.Package,
            command.Engraving,
            command.DeliveryTime,
            command.LaunchTime,
            command.Remark);

        List<EndProductRequisitionItemData> endProductRequisitionItems = command.Items
            .Select(x => new EndProductRequisitionItemData(
                x.SpuCode,
                x.SpuDescription,
                x.MinSph,
                x.MaxSph,
                x.MinCyl,
                x.MaxCyl,
                x.Month1Qty,
                x.Month2Qty,
                x.Month3Qty,
                x.Month4Qty,
                x.Month5Qty,
                x.Month6Qty,
                x.Price))
            .ToList();

        _endProductRequisitionDomainService.SyncEndProductRequisitionItems(model, endProductRequisitionItems);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
