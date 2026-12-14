using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.WorkSteps;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.WorkSteps.Commands;

/// <summary>
/// 删除工作步骤命令(对应 Java RemoveWorkStepCommand)
/// </summary>
public sealed class RemoveWorkStepCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">工作步骤Id</param>
    public RemoveWorkStepCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 工作步骤Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除工作步骤处理器(对应 Java RemoveWorkStepCommandHandler)
/// </summary>
/// <remarks>
/// 领域服务已经对每个步骤调过 <c>Delete()</c>(软删除只置 IsDeleted), 所以这里必须走 Update。
/// </remarks>
[TransientService]
public sealed class RemoveWorkStepCommandHandler : ICommandHandler<RemoveWorkStepCommand>
{
    private readonly IWorkStepDomainService _domainService;
    private readonly IWorkStepRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">工作步骤领域服务</param>
    /// <param name="repository">工作步骤仓储</param>
    public RemoveWorkStepCommandHandler(IWorkStepDomainService domainService, IWorkStepRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.WorkStep, "command.Id")]
    public async Task HandleAsync(RemoveWorkStepCommand command, CancellationToken cancellationToken)
    {
        List<WorkStep> list = await _domainService.RemoveAndResequenceAsync(command.Id, cancellationToken);
        foreach (WorkStep item in list)
        {
            await _repository.UpdateAsync(item, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
