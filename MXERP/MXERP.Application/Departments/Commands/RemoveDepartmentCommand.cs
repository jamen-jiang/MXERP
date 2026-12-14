using MXERP.Domain.Departments;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Departments.Commands;

/// <summary>
/// 删除部门命令(对应 Java 的 RemoveDepartmentCommand): 连同所有子部门一起软删除
/// </summary>
public sealed class RemoveDepartmentCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">部门Id</param>
    public RemoveDepartmentCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除部门处理器
/// </summary>
/// <remarks>
/// 领域服务已经对每个部门调过 <c>Delete()</c>(软删除只置 IsDeleted), 所以这里必须走 Update。
/// 仓储的 DeleteAsync 只会把实体标记成 Deleted, 不会触发领域对象重写的 Delete()。
/// </remarks>
[TransientService]
public sealed class RemoveDepartmentCommandHandler : ICommandHandler<RemoveDepartmentCommand>
{
    private readonly IDepartmentDomainService _domainService;
    private readonly IDepartmentRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">部门领域服务</param>
    /// <param name="repository">部门仓储</param>
    public RemoveDepartmentCommandHandler(IDepartmentDomainService domainService, IDepartmentRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Department, "command.Id")]
    public async Task HandleAsync(RemoveDepartmentCommand command, CancellationToken cancellationToken)
    {
        List<Department> list = await _domainService.RemoveWithChildrenAsync(command.Id, cancellationToken);
        foreach (Department item in list)
        {
            await _repository.UpdateAsync(item, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
