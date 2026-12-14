using MXERP.Domain.Positions;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Positions.Commands;

/// <summary>
/// 添加仓位命令: 返回新仓位Id(对应 Java 的 AddPositionCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyPositionCommand extends AddPositionCommand。
/// </remarks>
public class AddPositionCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="category">分类</param>
    /// <param name="code">仓位代码</param>
    /// <param name="name">仓位名称</param>
    /// <param name="shortName">仓位简称</param>
    /// <param name="endProductCode">成品代码</param>
    /// <param name="semiProductCode">半成品代码</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    public AddPositionCommand(string? category, string code, string name, string? shortName, string? endProductCode, string? semiProductCode, int? sort, string? remark)
    {
        Category = category;
        Code = code;
        Name = name;
        ShortName = shortName;
        EndProductCode = endProductCode;
        SemiProductCode = semiProductCode;
        Sort = sort;
        Remark = remark;
    }

    /// <summary>
    /// 分类
    /// </summary>
    public string? Category { get; private set; }

    /// <summary>
    /// 仓位代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 仓位名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 仓位简称
    /// </summary>
    public string? ShortName { get; private set; }

    /// <summary>
    /// 成品代码
    /// </summary>
    public string? EndProductCode { get; private set; }

    /// <summary>
    /// 半成品代码
    /// </summary>
    public string? SemiProductCode { get; private set; }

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
/// 添加仓位处理器
/// </summary>
[TransientService]
public sealed class AddPositionCommandHandler : ICommandHandler<AddPositionCommand, long>
{
    private readonly IPositionFactory _factory;
    private readonly IPositionRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">仓位工厂</param>
    /// <param name="repository">仓位仓储</param>
    public AddPositionCommandHandler(IPositionFactory factory, IPositionRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddPositionCommand command, CancellationToken cancellationToken)
    {
        Position position = await _factory.CreateAsync(command.Category, command.Code, command.Name, command.ShortName, command.EndProductCode, command.SemiProductCode, command.Sort, command.Remark, cancellationToken);

        await _repository.InsertAsync(position, autoSave: true, cancellationToken: cancellationToken);

        return position.Id;
    }
}
