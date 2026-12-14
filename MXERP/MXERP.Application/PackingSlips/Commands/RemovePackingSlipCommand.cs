using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PackingSlips;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Commands;

/// <summary>
/// 删除装箱单命令(对应 Java RemovePackingSlipCommand)
/// </summary>
/// <remarks>
/// Java 侧按订单号删除, 且查不到时直接返回、不抛异常(与其它模块的 "xx不存在!" 不同, 保持原语义)。
/// </remarks>
public sealed class RemovePackingSlipCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">订单号</param>
    public RemovePackingSlipCommand(string number)
    {
        Number = number ?? string.Empty;
    }

    /// <summary>
    /// 订单号
    /// </summary>
    public string Number { get; private set; }
}

/// <summary>
/// 删除装箱单命令处理器
/// </summary>
[TransientService]
public sealed class RemovePackingSlipCommandHandler : ICommandHandler<RemovePackingSlipCommand>
{
    private readonly IPackingSlipRepository _packingSlipRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipRepository">装箱单仓储</param>
    public RemovePackingSlipCommandHandler(IPackingSlipRepository packingSlipRepository)
    {
        _packingSlipRepository = packingSlipRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PackingSlip, "command.Number")]
    public async Task HandleAsync(RemovePackingSlipCommand command, CancellationToken cancellationToken = default)
    {
        PackingSlip? model = await _packingSlipRepository.GetByOrderNumberAsync(command.Number, cancellationToken);

        if (model is null)
        {
            return;
        }

        model.Delete();
        await _packingSlipRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
