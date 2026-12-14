using MXERP.Domain.Diameters;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Commands;

/// <summary>
/// 修改直径命令(对应 Java 的 ModifyDiameterCommand)
/// </summary>
/// <remarks>继承 <see cref="AddDiameterCommand"/>, 只多一个 Id, 与 Java 的 ModifyDiameterCommand extends AddDiameterCommand 一致。</remarks>
public sealed class ModifyDiameterCommand : AddDiameterCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">直径Id</param>
    /// <param name="size">直径大小</param>
    /// <param name="color">颜色</param>
    /// <param name="remark">备注</param>
    public ModifyDiameterCommand(long id, int size, string color, string? remark)
        : base(size, color, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 直径Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改直径处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddDiameterCommand"/>, 因此也带返回值, 返回被修改的直径Id。</remarks>
[TransientService]
public sealed class ModifyDiameterCommandHandler : ICommandHandler<ModifyDiameterCommand, long>
{
    private readonly IDiameterDomainService _domainService;
    private readonly IDiameterRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">直径领域服务</param>
    /// <param name="repository">直径仓储</param>
    public ModifyDiameterCommandHandler(IDiameterDomainService domainService, IDiameterRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Diameter, "command.Id")]
    public async Task<long> HandleAsync(ModifyDiameterCommand command, CancellationToken cancellationToken)
    {
        // 与 Java 一致: 直径只能改颜色与备注, size 不动(领域服务内部校验颜色唯一)
        Diameter diameter = await _domainService.ModifyAsync(command.Id, command.Color, command.Remark, cancellationToken);

        await _repository.UpdateAsync(diameter, autoSave: true, cancellationToken: cancellationToken);

        return diameter.Id;
    }
}
