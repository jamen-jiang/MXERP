using MXERP.Domain.PackingSlips;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Commands;

/// <summary>
/// 新增装箱单命令(对应 Java AddPackingSlipCommand)
/// </summary>
public sealed class AddPackingSlipCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="payload">装箱单数据</param>
    public AddPackingSlipCommand(PackingSlipPayload payload)
    {
        Payload = payload;
    }

    /// <summary>
    /// 装箱单数据
    /// </summary>
    public PackingSlipPayload Payload { get; private set; }

    /// <summary>
    /// 客户单号(供分布式锁表达式使用)
    /// </summary>
    public string CustomerOrderNumber => Payload.CustomerOrderNumber;
}

/// <summary>
/// 新增装箱单命令处理器
/// </summary>
[TransientService]
public sealed class AddPackingSlipCommandHandler : ICommandHandler<AddPackingSlipCommand, long>
{
    private readonly IPackingSlipDomainService _packingSlipDomainService;
    private readonly IPackingSlipRepository _packingSlipRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipDomainService">装箱单领域服务</param>
    /// <param name="packingSlipRepository">装箱单仓储</param>
    public AddPackingSlipCommandHandler(
        IPackingSlipDomainService packingSlipDomainService,
        IPackingSlipRepository packingSlipRepository)
    {
        _packingSlipDomainService = packingSlipDomainService;
        _packingSlipRepository = packingSlipRepository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddPackingSlipCommand command, CancellationToken cancellationToken = default)
    {
        PackingSlip model = await _packingSlipDomainService.CreateAsync(command.Payload.ToData(), cancellationToken);
        await _packingSlipRepository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
