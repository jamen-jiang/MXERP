using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Employees;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Employees.Commands;

/// <summary>
/// 删除员工命令(对应 Java RemoveEmployeeCommand)
/// </summary>
public sealed class RemoveEmployeeCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">员工Id</param>
    public RemoveEmployeeCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 员工Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除员工命令处理器
/// </summary>
[TransientService]
public sealed class RemoveEmployeeCommandHandler : ICommandHandler<RemoveEmployeeCommand>
{
    private readonly IEmployeeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">员工仓储</param>
    public RemoveEmployeeCommandHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Employee, "command.Id")]
    public async Task HandleAsync(RemoveEmployeeCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"员工{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken);
    }
}
