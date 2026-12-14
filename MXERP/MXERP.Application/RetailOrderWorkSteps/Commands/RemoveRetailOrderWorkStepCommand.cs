using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrderWorkSteps;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrderWorkSteps.Commands;

/// <summary>
/// 删除散镜订单工作步骤命令(对应 Java RemoveRetailOrderWorkStepCommand)
/// </summary>
public sealed class RemoveRetailOrderWorkStepCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单工作步骤Id</param>
    public RemoveRetailOrderWorkStepCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 散镜订单工作步骤Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除散镜订单工作步骤处理器(对应 Java RemoveRetailOrderWorkStepCommandHandler)
/// </summary>
/// <remarks>
/// 领域服务已经对每个步骤调过 <c>Delete()</c>(软删除只置 IsDeleted), 所以这里必须走 Update。
/// </remarks>
[TransientService]
public sealed class RemoveRetailOrderWorkStepCommandHandler : ICommandHandler<RemoveRetailOrderWorkStepCommand>
{
    private readonly IRetailOrderWorkStepDomainService _domainService;
    private readonly IRetailOrderWorkStepRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">散镜订单工作步骤领域服务</param>
    /// <param name="repository">散镜订单工作步骤仓储</param>
    public RemoveRetailOrderWorkStepCommandHandler(IRetailOrderWorkStepDomainService domainService, IRetailOrderWorkStepRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.RetailOrderWorkStep, "command.Id")]
    public async Task HandleAsync(RemoveRetailOrderWorkStepCommand command, CancellationToken cancellationToken)
    {
        List<RetailOrderWorkStep> list = await _domainService.RemoveAndResequenceAsync(command.Id, cancellationToken);
        foreach (RetailOrderWorkStep item in list)
        {
            await _repository.UpdateAsync(item, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
