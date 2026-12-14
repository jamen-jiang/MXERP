using MXERP.Domain.Diameters;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Commands;

/// <summary>
/// 添加直径命令: 返回新直径Id(对应 Java 的 AddDiameterCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyDiameterCommand extends AddDiameterCommand。
/// </remarks>
public class AddDiameterCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="size">直径大小</param>
    /// <param name="color">颜色</param>
    /// <param name="remark">备注</param>
    public AddDiameterCommand(int size, string color, string? remark)
    {
        Size = size;
        Color = color;
        Remark = remark;
    }

    /// <summary>
    /// 直径大小
    /// </summary>
    public int Size { get; private set; }

    /// <summary>
    /// 颜色
    /// </summary>
    public string Color { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加直径处理器
/// </summary>
[TransientService]
public sealed class AddDiameterCommandHandler : ICommandHandler<AddDiameterCommand, long>
{
    private readonly IDiameterFactory _factory;
    private readonly IDiameterRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">直径工厂</param>
    /// <param name="repository">直径仓储</param>
    public AddDiameterCommandHandler(IDiameterFactory factory, IDiameterRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddDiameterCommand command, CancellationToken cancellationToken)
    {
        Diameter diameter = await _factory.CreateAsync(command.Size, command.Color, command.Remark, cancellationToken);

        await _repository.InsertAsync(diameter, autoSave: true, cancellationToken: cancellationToken);

        return diameter.Id;
    }
}
