using MXERP.Domain.Warehouses;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Warehouses.Commands;

/// <summary>
/// 导入仓库命令(对应 Java ImportWarehouseCommand)
/// <para>按代码判定新增或更新: 与 Java 一致, 不走工厂的唯一性校验(更新分支直接改聚合)。</para>
/// </summary>
public sealed class ImportWarehouseCommand : ICommand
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
    public ImportWarehouseCommand(string code, string name, string? address, string? manageManName, string? telephone, string? remark)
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
/// 导入仓库命令处理器
/// </summary>
[TransientService]
public sealed class ImportWarehouseCommandHandler : ICommandHandler<ImportWarehouseCommand>
{
    private readonly IWarehouseFactory _factory;
    private readonly IWarehouseRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">仓库工厂</param>
    /// <param name="repository">仓库仓储</param>
    public ImportWarehouseCommandHandler(IWarehouseFactory factory, IWarehouseRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportWarehouseCommand command, CancellationToken cancellationToken)
    {
        Warehouse? warehouse = await _repository.GetByCodeAsync(command.Code, cancellationToken);

        if (warehouse is null)
        {
            warehouse = await _factory.CreateAsync(
                command.Code,
                command.Name,
                command.Address,
                command.ManageManName,
                command.Telephone,
                command.Remark,
                cancellationToken);

            await _repository.InsertAsync(warehouse, autoSave: true, cancellationToken);
        }
        else
        {
            warehouse.Modify(command.Name, command.Address, command.ManageManName, command.Telephone, command.Remark);

            await _repository.UpdateAsync(warehouse, autoSave: true, cancellationToken);
        }
    }
}
