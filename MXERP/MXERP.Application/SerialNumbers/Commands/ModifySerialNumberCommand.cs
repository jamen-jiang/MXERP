using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SerialNumbers.Commands;

/// <summary>
/// 修改流水号命令(对应 Java 的 ModifySerialNumberCommand)
/// </summary>
/// <remarks>继承 <see cref="AddSerialNumberCommand"/>, 只多一个 Id, 与 Java 的 ModifySerialNumberCommand extends AddSerialNumberCommand 一致。</remarks>
public sealed class ModifySerialNumberCommand : AddSerialNumberCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">流水号Id</param>
    /// <param name="type">类型</param>
    /// <param name="prefix">前缀</param>
    /// <param name="dateFormat">时间格式(可空)</param>
    /// <param name="pad">补充数量</param>
    /// <param name="padSymbol">补充符号</param>
    /// <param name="isSplit">是否分割(可空, 默认 false)</param>
    /// <param name="splitSymbol">分割符号</param>
    /// <param name="rule">规则(可空)</param>
    public ModifySerialNumberCommand(
        long id,
        string type,
        string prefix,
        string? dateFormat,
        int pad,
        string padSymbol,
        bool? isSplit,
        string splitSymbol,
        string? rule)
        : base(type, prefix, dateFormat, pad, padSymbol, isSplit, splitSymbol, rule)
    {
        Id = id;
    }

    /// <summary>
    /// 流水号Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改流水号处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddSerialNumberCommand"/>, 因此也带返回值, 返回被修改的流水号Id。</remarks>
[TransientService]
public sealed class ModifySerialNumberCommandHandler : ICommandHandler<ModifySerialNumberCommand, long>
{
    private readonly ISerialNumberDomainService _domainService;
    private readonly ISerialNumberRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">流水号领域服务: 负责存在性与类型/前缀唯一性校验</param>
    /// <param name="repository">流水号仓储</param>
    public ModifySerialNumberCommandHandler(ISerialNumberDomainService domainService, ISerialNumberRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SerialNumber, "command.Id")]
    public async Task<long> HandleAsync(ModifySerialNumberCommand command, CancellationToken cancellationToken)
    {
        SerialNumber model = await _domainService.ModifyAsync(
            command.Id,
            command.Type,
            command.Prefix,
            command.DateFormat,
            command.Pad,
            command.PadSymbol,
            command.IsSplit,
            command.SplitSymbol,
            command.Rule,
            cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);

        return model.Id;
    }
}

