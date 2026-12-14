using MXERP.Domain.Warehouses;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Warehouses.Commands;

/// <summary>
/// 添加仓库命令(对应 Java AddWarehouseCommand)
/// </summary>
public class AddWarehouseCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">仓库代码</param>
    /// <param name="name">仓库名称</param>
    /// <param name="address">仓库地址(可空)</param>
    /// <param name="manageManName">管理人(可空)</param>
    /// <param name="telephone">联系电话(可空)</param>
    /// <param name="remark">备注(可空)</param>
    public AddWarehouseCommand(string code, string name, string? address, string? manageManName, string? telephone, string? remark)
    {
        Code = code;
        Name = name;
        Address = address;
        ManageManName = manageManName;
        Telephone = telephone;
        Remark = remark;
    }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 仓库地址(可空)
    /// </summary>
    public string? Address { get; private set; }

    /// <summary>
    /// 管理人(可空)
    /// </summary>
    public string? ManageManName { get; private set; }

    /// <summary>
    /// 联系电话(可空)
    /// </summary>
    public string? Telephone { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加仓库命令处理器
/// </summary>
[TransientService]
public sealed class AddWarehouseCommandHandler : ICommandHandler<AddWarehouseCommand, long>
{
    private readonly IWarehouseFactory _factory;
    private readonly IWarehouseRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">仓库工厂</param>
    /// <param name="repository">仓库仓储</param>
    public AddWarehouseCommandHandler(IWarehouseFactory factory, IWarehouseRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddWarehouseCommand command, CancellationToken cancellationToken)
    {
        Warehouse warehouse = await _factory.CreateAsync(
            command.Code,
            command.Name,
            command.Address,
            command.ManageManName,
            command.Telephone,
            command.Remark,
            cancellationToken);

        await _repository.InsertAsync(warehouse, autoSave: true, cancellationToken);

        return warehouse.Id;
    }
}
