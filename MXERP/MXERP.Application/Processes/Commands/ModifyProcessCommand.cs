using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Processes;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Processes.Commands;

/// <summary>
/// 修改工序命令(对应 Java ModifyProcessCommand extends AddProcessCommand)
/// </summary>
public sealed class ModifyProcessCommand : AddProcessCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">工序Id</param>
    /// <param name="type">工序类型</param>
    /// <param name="code">工序代码</param>
    /// <param name="name">工序名称</param>
    /// <param name="price">价格</param>
    /// <param name="cost">成本</param>
    /// <param name="isCFUsable">车房可用</param>
    /// <param name="isKCUsable">库存可用</param>
    /// <param name="remark">备注(可空)</param>
    public ModifyProcessCommand(long id, string type, string code, string name, decimal price, decimal cost, bool? isCFUsable, bool? isKCUsable, string? remark)
        : base(type, code, name, price, cost, isCFUsable, isKCUsable, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 工序Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改工序命令处理器
/// </summary>
[TransientService]
public sealed class ModifyProcessCommandHandler : ICommandHandler<ModifyProcessCommand, long>
{
    private readonly IProcessDomainService _domainService;
    private readonly IProcessRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">工序领域服务</param>
    /// <param name="repository">工序仓储</param>
    public ModifyProcessCommandHandler(IProcessDomainService domainService, IProcessRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Process, "command.Id")]
    public async Task<long> HandleAsync(ModifyProcessCommand command, CancellationToken cancellationToken)
    {
        Process process = await _domainService.ModifyAsync(
            command.Id,
            command.Type,
            command.Code,
            command.Name,
            command.Price,
            command.Cost,
            command.IsCFUsable,
            command.IsKCUsable,
            command.Remark,
            cancellationToken);

        await _repository.UpdateAsync(process, autoSave: true, cancellationToken);

        return process.Id;
    }
}
