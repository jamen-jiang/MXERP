using MXERP.Domain.Units;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using UnitEntity = MXERP.Domain.Units.Unit;

namespace MXERP.Application.Units.Commands;

/// <summary>
/// 修改单位命令(对应 Java 的 ModifyUnitCommand)
/// </summary>
/// <remarks>继承 <see cref="AddUnitCommand"/>, 只多一个 Id, 与 Java 的 ModifyUnitCommand extends AddUnitCommand 一致。</remarks>
public sealed class ModifyUnitCommand : AddUnitCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">单位Id</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    public ModifyUnitCommand(long id, string code, string name, int? sort, string? remark)
        : base(code, name, sort, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 单位Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改单位处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddUnitCommand"/>, 因此也带返回值, 返回被修改的单位Id。</remarks>
[TransientService]
public sealed class ModifyUnitCommandHandler : ICommandHandler<ModifyUnitCommand, long>
{
    private readonly IUnitRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">单位仓储</param>
    public ModifyUnitCommandHandler(IUnitRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Unit, "command.Id")]
    public async Task<long> HandleAsync(ModifyUnitCommand command, CancellationToken cancellationToken)
    {
        UnitEntity unit = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException("单位不存在!");

        // 与 Java 一致: 修改不动 code, 只改其余字段
        unit.Modify(command.Name, command.Sort, command.Remark);

        await _repository.UpdateAsync(unit, autoSave: true, cancellationToken: cancellationToken);

        return unit.Id;
    }
}
