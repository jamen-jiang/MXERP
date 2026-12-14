using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Warehouses;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Warehouses.Commands;

/// <summary>
/// 修改仓库命令(对应 Java ModifyWarehouseCommand)
/// <para>Java 侧 code 不可改, 也不做唯一性校验。</para>
/// </summary>
public sealed class ModifyWarehouseCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">仓库Id</param>
    /// <param name="code">仓库代码(不参与修改, 保留以便与 Java 命令字段一致)</param>
    /// <param name="name">仓库名称</param>
    /// <param name="address">仓库地址(可空)</param>
    /// <param name="manageManName">管理人(可空)</param>
    /// <param name="telephone">联系电话(可空)</param>
    /// <param name="remark">备注(可空)</param>
    public ModifyWarehouseCommand(long id, string code, string name, string? address, string? manageManName, string? telephone, string? remark)
    {
        Id = id;
        Code = code;
        Name = name;
        Address = address;
        ManageManName = manageManName;
        Telephone = telephone;
        Remark = remark;
    }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long Id { get; private set; }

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
/// 修改仓库命令处理器
/// </summary>
[TransientService]
public sealed class ModifyWarehouseCommandHandler : ICommandHandler<ModifyWarehouseCommand>
{
    private readonly IWarehouseRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓库仓储</param>
    public ModifyWarehouseCommandHandler(IWarehouseRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Warehouse, "command.Id")]
    public async Task HandleAsync(ModifyWarehouseCommand command, CancellationToken cancellationToken)
    {
        Warehouse warehouse = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException("仓库不存在!");

        warehouse.Modify(command.Name, command.Address, command.ManageManName, command.Telephone, command.Remark);

        await _repository.UpdateAsync(warehouse, autoSave: true, cancellationToken);
    }
}
