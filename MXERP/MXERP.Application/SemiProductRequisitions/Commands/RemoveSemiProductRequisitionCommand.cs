using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SemiProductRequisitions.Commands;

/// <summary>
/// 删除半成品备货申请
/// </summary>
public sealed class RemoveSemiProductRequisitionCommand : ICommand
{
    public RemoveSemiProductRequisitionCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 半成品备货申请Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class RemoveSemiProductRequisitionCommandHandler : ICommandHandler<RemoveSemiProductRequisitionCommand>
{
    private readonly ISemiProductRequisitionRepository _repository;

    public RemoveSemiProductRequisitionCommandHandler(ISemiProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SemiProductRequisition, "command.Id")]
    public async Task HandleAsync(RemoveSemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SemiProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"半成品备货申请:{command.Id}不存在!");
        if (model.Status != nameof(SemiProductRequisitionStatusEnum.Pending))
        {
            throw new UserFriendlyException("只有待提交的半成品备货申请才能删除!");
        }

        await _repository.DeleteAsync(model, autoSave: true, cancellationToken);
    }
}
