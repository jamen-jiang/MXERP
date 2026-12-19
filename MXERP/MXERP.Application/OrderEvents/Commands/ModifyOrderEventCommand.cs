using MXERP.Domain.OrderEvents;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.OrderEvents.Commands;

/// <summary>
/// 修改订单事件命令: 对应 Java 侧 ModifyOrderEventCommand(在新增命令基础上多一个 Id)
/// </summary>
public sealed class ModifyOrderEventCommand : ICommand
{

    public ModifyOrderEventCommand(
        long id,
        string orderType,
        string orderStatus,
        string? to,
        string? cc,
        string subject,
        string template,
        string? remark,
        List<long>? departmentIds,
        List<OrderEventItemPayload>? orderEventItems
    )
    {
        Id = id;
        OrderType = orderType;
        OrderStatus = orderStatus;
        To = to;
        Cc = cc;
        Subject = subject;
        Template = template;
        Remark = remark;
        DepartmentIds = departmentIds;
        OrderEventItems = orderEventItems;
    }
    /// <summary>
    /// 订单事件Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 订单类型
    /// </summary>
    public string OrderType { get; private set; } = string.Empty;

    /// <summary>
    /// 订单状态
    /// </summary>
    public string OrderStatus { get; private set; } = string.Empty;

    /// <summary>
    /// 指定收件人
    /// </summary>
    public string? To { get; private set; }

    /// <summary>
    /// 指定抄送人
    /// </summary>
    public string? Cc { get; private set; }

    /// <summary>
    /// 邮件主题
    /// </summary>
    public string Subject { get; private set; } = string.Empty;

    /// <summary>
    /// 邮件模板
    /// </summary>
    public string Template { get; private set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 部门Id列表
    /// </summary>
    public List<long>? DepartmentIds { get; private set; }

    /// <summary>
    /// 订单事件项列表
    /// </summary>
    public List<OrderEventItemPayload>? OrderEventItems { get; private set; }
}

/// <summary>
/// 修改订单事件处理器: 对应 Java 侧 ModifyOrderEventCommandHandler
/// </summary>
[TransientService]
public sealed class ModifyOrderEventCommandHandler : ICommandHandler<ModifyOrderEventCommand>
{
    private readonly OrderEventDomainService _orderEventDomainService;
    private readonly IOrderEventRepository _orderEventRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="orderEventDomainService">订单事件领域服务</param>
    /// <param name="orderEventRepository">订单事件仓储</param>
    public ModifyOrderEventCommandHandler(
        OrderEventDomainService orderEventDomainService,
        IOrderEventRepository orderEventRepository)
    {
        _orderEventDomainService = orderEventDomainService;
        _orderEventRepository = orderEventRepository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ModifyOrderEventCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        IReadOnlyCollection<OrderEventItemData> items = (command.OrderEventItems ?? [])
            .Select(x => new OrderEventItemData(x.Id, x.To, x.Cc, x.Remark, x.CustomerGroupIds ?? []))
            .ToList();

        OrderEvent model = await _orderEventDomainService.ModifyAsync(
            command.Id,
            command.OrderType,
            command.OrderStatus,
            command.To,
            command.Cc,
            command.Subject,
            command.Template,
            command.Remark,
            command.DepartmentIds,
            items,
            cancellationToken);

        await _orderEventRepository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
