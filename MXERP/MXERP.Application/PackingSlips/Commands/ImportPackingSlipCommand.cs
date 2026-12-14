using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.PackingSlips;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.PackingSlips.Commands;

/// <summary>
/// 导入装箱单命令(对应 Java ImportPackingSlipCommand)
/// </summary>
public sealed class ImportPackingSlipCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="payload">装箱单数据</param>
    public ImportPackingSlipCommand(PackingSlipPayload payload)
    {
        Payload = payload;
    }

    /// <summary>
    /// 装箱单数据
    /// </summary>
    public PackingSlipPayload Payload { get; private set; }

    /// <summary>
    /// 客户单号(分布式锁键)
    /// </summary>
    public string CustomerOrderNumber => Payload.CustomerOrderNumber;
}

/// <summary>
/// 导入装箱单命令处理器
/// </summary>
/// <remarks>
/// Java 侧先用已存在的装箱单 Id 拼锁键, 不存在则用客户单号; .NET 侧统一按客户单号加锁,
/// 因为客户单号是装箱单的业务唯一键(IsExistCustomerOrderNumberAsync 校验的就是它)。
/// </remarks>
[TransientService]
public sealed class ImportPackingSlipCommandHandler : ICommandHandler<ImportPackingSlipCommand, long>
{
    private readonly IPackingSlipDomainService _packingSlipDomainService;
    private readonly IPackingSlipRepository _packingSlipRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipDomainService">装箱单领域服务</param>
    /// <param name="packingSlipRepository">装箱单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public ImportPackingSlipCommandHandler(
        IPackingSlipDomainService packingSlipDomainService,
        IPackingSlipRepository packingSlipRepository,
        ICurrentUser currentUser)
    {
        _packingSlipDomainService = packingSlipDomainService;
        _packingSlipRepository = packingSlipRepository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.PackingSlip, "command.CustomerOrderNumber")]
    public async Task<long> HandleAsync(ImportPackingSlipCommand command, CancellationToken cancellationToken = default)
    {
        PackingSlip model = await _packingSlipDomainService.ImportGenerateAsync(
            command.Payload.ToData(),
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        if (model.Id == 0)
        {
            await _packingSlipRepository.InsertAsync(model, autoSave: true, cancellationToken);
        }
        else
        {
            await _packingSlipRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }

        return model.Id;
    }
}
