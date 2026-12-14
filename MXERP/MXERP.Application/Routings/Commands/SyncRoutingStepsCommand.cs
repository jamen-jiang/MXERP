using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Routings;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Routings.Commands;

/// <summary>
/// 同步工艺路线工序行命令(整表同步, 用于拖拽排序后一次提交)
/// </summary>
public sealed class SyncRoutingStepsCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public SyncRoutingStepsCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">路线Id</param>
    /// <param name="steps">工序行列表(可空, 空表示清空)</param>
    public SyncRoutingStepsCommand(long id, List<RoutingStepPayload>? steps)
    {
        Id = id;
        Steps = steps;
    }

    /// <summary>
    /// 路线Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工序行列表(可空, 空表示清空)
    /// </summary>
    public List<RoutingStepPayload>? Steps { get; set; }
}

/// <summary>
/// 同步工艺路线工序行命令处理器
/// </summary>
[TransientService]
public sealed class SyncRoutingStepsCommandHandler : ICommandHandler<SyncRoutingStepsCommand>
{
    private readonly IRoutingDomainService _domainService;
    private readonly IRoutingRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">路线领域服务</param>
    /// <param name="repository">路线仓储</param>
    public SyncRoutingStepsCommandHandler(IRoutingDomainService domainService, IRoutingRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Routing, "command.Id")]
    public async Task HandleAsync(SyncRoutingStepsCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Routing? model = await _repository.GetWithStepsAsync(command.Id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"路线{command.Id}不存在!");
        }

        await _domainService.SyncRoutingStepsAsync(model, AddRoutingCommandHandler.ToStepData(command.Steps), cancellationToken);

        model.Resequence();

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
