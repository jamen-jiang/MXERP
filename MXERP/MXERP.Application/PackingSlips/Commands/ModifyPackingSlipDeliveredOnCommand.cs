using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PackingSlips;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Commands;

/// <summary>
/// 修改装箱单出货时间命令(对应 Java ModifyPackingSlipDeliveredOnCommand)
/// </summary>
public sealed class ModifyPackingSlipDeliveredOnCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">装箱单Id</param>
    /// <param name="deliveredOn">出货时间</param>
    public ModifyPackingSlipDeliveredOnCommand(long id, DateTime deliveredOn)
    {
        Id = id;
        DeliveredOn = deliveredOn;
    }

    /// <summary>
    /// 装箱单Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 出货时间
    /// </summary>
    public DateTime DeliveredOn { get; private set; }
}

/// <summary>
/// 修改装箱单出货时间命令处理器
/// </summary>
[TransientService]
public sealed class ModifyPackingSlipDeliveredOnCommandHandler : ICommandHandler<ModifyPackingSlipDeliveredOnCommand>
{
    private readonly IPackingSlipRepository _packingSlipRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipRepository">装箱单仓储</param>
    public ModifyPackingSlipDeliveredOnCommandHandler(IPackingSlipRepository packingSlipRepository)
    {
        _packingSlipRepository = packingSlipRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PackingSlip, "command.Id")]
    public async Task HandleAsync(ModifyPackingSlipDeliveredOnCommand command, CancellationToken cancellationToken = default)
    {
        PackingSlip? model = await _packingSlipRepository.FindAsync(command.Id, cancellationToken: cancellationToken);

        if (model is null)
        {
            throw new UserFriendlyException($"装箱单{command.Id}不存在!");
        }

        model.Modify(command.DeliveredOn);
        await _packingSlipRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
