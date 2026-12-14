using MXERP.Domain.Units;
using Snow.DependencyInjection;
using Snow.Messaging;
using UnitEntity = MXERP.Domain.Units.Unit;

namespace MXERP.Application.Units.Commands;

/// <summary>
/// 添加单位命令: 返回新单位Id(对应 Java 的 AddUnitCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyUnitCommand extends AddUnitCommand。
/// </remarks>
public class AddUnitCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    public AddUnitCommand(string code, string name, int? sort, string? remark)
    {
        Code = code;
        Name = name;
        Sort = sort;
        Remark = remark;
    }

    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加单位处理器
/// </summary>
[TransientService]
public sealed class AddUnitCommandHandler : ICommandHandler<AddUnitCommand, long>
{
    private readonly IUnitFactory _factory;
    private readonly IUnitRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">单位工厂</param>
    /// <param name="repository">单位仓储</param>
    public AddUnitCommandHandler(IUnitFactory factory, IUnitRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddUnitCommand command, CancellationToken cancellationToken)
    {
        UnitEntity unit = await _factory.CreateAsync(command.Code, command.Name, command.Sort, command.Remark, cancellationToken);

        await _repository.InsertAsync(unit, autoSave: true, cancellationToken: cancellationToken);

        return unit.Id;
    }
}
