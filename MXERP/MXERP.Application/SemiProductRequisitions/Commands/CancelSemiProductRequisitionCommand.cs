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
/// 取消半成品备货申请
/// </summary>
public sealed class CancelSemiProductRequisitionCommand : ICommand
{
    public CancelSemiProductRequisitionCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 半成品备货申请Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 取消半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class CancelSemiProductRequisitionCommandHandler : ICommandHandler<CancelSemiProductRequisitionCommand>
{
    private readonly ISemiProductRequisitionRepository _repository;

    public CancelSemiProductRequisitionCommandHandler(ISemiProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SemiProductRequisition, "command.Id")]
    public async Task HandleAsync(CancelSemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SemiProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"半成品备货申请:{command.Id}不存在!");
        model.Cancel();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
