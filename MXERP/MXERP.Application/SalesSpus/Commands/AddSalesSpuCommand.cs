using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Commands;

/// <summary>
/// 新增销售产品命令
/// </summary>
public class AddSalesSpuCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="customerGroupId">客户分组Id</param>
    /// <param name="code">销售产品代码</param>
    /// <param name="name">销售产品名称</param>
    /// <param name="description">销售产品描述</param>
    /// <param name="bulkOrderPacketInfo">批量订单包装信息</param>
    /// <param name="retailOrderPacketInfo">散镜订单包装信息</param>
    /// <param name="attributes">属性值</param>
    /// <param name="attachmentIds">附件Id集合</param>
    /// <param name="markingAttachmentIds">打标附件Id集合</param>
    /// <param name="workStepIds">工序Id集合</param>
    /// <param name="salesSpuAssignItems">分配项列表</param>
    /// <param name="salesSpuRoutings">路线列表</param>
    public AddSalesSpuCommand(
        string productType,
        long customerGroupId,
        string code,
        string name,
        string? description,
        string? bulkOrderPacketInfo,
        string? retailOrderPacketInfo,
        SortedDictionary<string, object?>? attributes,
        List<long>? attachmentIds,
        List<long>? markingAttachmentIds,
        List<long>? workStepIds,
        List<SalesSpuAssignItemPayload>? salesSpuAssignItems,
        List<SalesSpuRoutingPayload>? salesSpuRoutings)
    {
        ProductType = productType;
        CustomerGroupId = customerGroupId;
        Code = code;
        Name = name;
        Description = description;
        BulkOrderPacketInfo = bulkOrderPacketInfo;
        RetailOrderPacketInfo = retailOrderPacketInfo;
        Attributes = attributes;
        AttachmentIds = attachmentIds;
        MarkingAttachmentIds = markingAttachmentIds;
        WorkStepIds = workStepIds;
        SalesSpuAssignItems = salesSpuAssignItems;
        SalesSpuRoutings = salesSpuRoutings;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; } = string.Empty;

    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long CustomerGroupId { get; private set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string Code { get; private set; } = string.Empty;

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// 销售产品描述
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// 批量订单包装信息
    /// </summary>
    public string? BulkOrderPacketInfo { get; private set; }

    /// <summary>
    /// 散镜订单包装信息
    /// </summary>
    public string? RetailOrderPacketInfo { get; private set; }

    /// <summary>
    /// 属性值
    /// </summary>
    public SortedDictionary<string, object?>? Attributes { get; private set; }

    /// <summary>
    /// 附件Id集合
    /// </summary>
    public List<long>? AttachmentIds { get; private set; }

    /// <summary>
    /// 打标附件Id集合
    /// </summary>
    public List<long>? MarkingAttachmentIds { get; private set; }

    /// <summary>
    /// 工序Id集合
    /// </summary>
    public List<long>? WorkStepIds { get; private set; }

    /// <summary>
    /// 分配项列表
    /// </summary>
    public List<SalesSpuAssignItemPayload>? SalesSpuAssignItems { get; private set; }

    /// <summary>
    /// 路线列表
    /// </summary>
    public List<SalesSpuRoutingPayload>? SalesSpuRoutings { get; private set; }
}

/// <summary>
/// 新增销售产品命令处理器
/// </summary>
[TransientService]
public sealed class AddSalesSpuCommandHandler : ICommandHandler<AddSalesSpuCommand>
{
    private readonly SalesSpuDomainService _domainService;
    private readonly ISalesSpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">销售产品领域服务</param>
    /// <param name="repository">销售产品仓储</param>
    public AddSalesSpuCommandHandler(SalesSpuDomainService domainService, ISalesSpuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddSalesSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSpu model = await _domainService.CreateAsync(
            command.ProductType,
            command.CustomerGroupId,
            command.Code,
            command.Name,
            command.Description,
            command.BulkOrderPacketInfo,
            command.RetailOrderPacketInfo,
            command.Attributes,
            command.AttachmentIds,
            command.MarkingAttachmentIds,
            cancellationToken);

        await SyncChildrenAsync(_domainService, model, command.SalesSpuAssignItems, command.WorkStepIds, command.SalesSpuRoutings, cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 同步分配项/工序/路线子集合(新增与修改共用)
    /// </summary>
    /// <param name="domainService">销售产品领域服务</param>
    /// <param name="model">销售产品聚合</param>
    /// <param name="assignItems">分配项载荷</param>
    /// <param name="workStepIds">工序Id集合</param>
    /// <param name="routings">路线载荷</param>
    /// <param name="cancellationToken">取消令牌</param>
    internal static async Task SyncChildrenAsync(
        SalesSpuDomainService domainService,
        SalesSpu model,
        IReadOnlyCollection<SalesSpuAssignItemPayload>? assignItems,
        IReadOnlyCollection<long>? workStepIds,
        IReadOnlyCollection<SalesSpuRoutingPayload>? routings,
        CancellationToken cancellationToken)
    {
        List<SalesSpuAssignItemData> items = (assignItems ?? [])
            .Select(x => new SalesSpuAssignItemData(x.Sequence, x.SpuId, x.WarehouseId, x.IsPriorityCustomized))
            .ToList();
        await domainService.SyncAssignItemsAsync(model, items, cancellationToken);

        await domainService.SyncWorkStepsAsync(model, workStepIds, cancellationToken);

        List<SalesSpuRoutingData> routingData = (routings ?? [])
            .Select(x => new SalesSpuRoutingData(x.SpuId, x.RoutingId))
            .ToList();
        await domainService.SyncRoutingsAsync(model, routingData, cancellationToken);
    }
}
