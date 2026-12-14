using MXERP.Domain.ExpressOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExpressOrders.Commands;

/// <summary>
/// 导入快递单项命令
/// </summary>
public sealed class ImportExpressOrderItemCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="expressOrderItems">快递单项载荷</param>
    public ImportExpressOrderItemCommand(IReadOnlyCollection<ExpressOrderItemPayload>? expressOrderItems)
    {
        ExpressOrderItems = expressOrderItems ?? [];
    }

    /// <summary>
    /// 快递单项载荷
    /// </summary>
    public IReadOnlyCollection<ExpressOrderItemPayload> ExpressOrderItems { get; }
}

/// <summary>
/// 导入快递单项命令处理器
/// </summary>
/// <remarks>
/// Java 侧按快递单号逐项 getByNumber → addOrModifyItem → save;
/// C# 的 ExpressOrder 聚合带 ExpressOrderItems 集合, 这里必须走带 Include 的查询,
/// 否则集合为空会让 addOrModifyItem 每次都新增而无法累加。
/// </remarks>
[TransientService]
public sealed class ImportExpressOrderItemCommandHandler : ICommandHandler<ImportExpressOrderItemCommand>
{
    private readonly IExpressOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">快递单仓储</param>
    public ImportExpressOrderItemCommandHandler(IExpressOrderRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportExpressOrderItemCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        foreach (ExpressOrderItemPayload item in command.ExpressOrderItems)
        {
            ExpressOrder? model = await _repository.GetWithItemsByNumberAsync(item.ExpressOrderNumber, cancellationToken);
            if (model is null)
            {
                throw new UserFriendlyException($"快递单{item.ExpressOrderNumber}不存在!");
            }

            model.AddOrModifyItem(item.Grid, item.OrderNumber, item.CustomerPONumber, item.LensName, item.Qty);
            await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }
}
