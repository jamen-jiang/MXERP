using MXERP.Domain.ExpressOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExpressOrders.Commands;

/// <summary>
/// 添加快递单命令
/// </summary>
public class AddExpressOrderCommand : ICommand<long>
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public AddExpressOrderCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">快递单号</param>
    /// <param name="customerCode">客户代码</param>
    public AddExpressOrderCommand(string number, string customerCode)
    {
        Number = number;
        CustomerCode = customerCode;
    }

    /// <summary>
    /// 快递单号
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// 客户代码
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;
}

/// <summary>
/// 添加快递单命令处理器
/// </summary>
[TransientService]
public sealed class AddExpressOrderCommandHandler : ICommandHandler<AddExpressOrderCommand, long>
{
    private readonly IExpressOrderFactory _factory;
    private readonly IExpressOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">快递单工厂</param>
    /// <param name="repository">快递单仓储</param>
    public AddExpressOrderCommandHandler(IExpressOrderFactory factory, IExpressOrderRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddExpressOrderCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        ExpressOrder model = await _factory.CreateAsync(command.Number, command.CustomerCode, cancellationToken);
        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
