using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Commands;

/// <summary>
/// 修改销售产品命令
/// </summary>
public sealed class ModifySalesSpuCommand : AddSalesSpuCommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ModifySalesSpuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">销售产品Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="companyId">公司Id</param>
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
    public ModifySalesSpuCommand(
        long id,
        string productType,
        long companyId,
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
        : base(productType, companyId, code, name, description, bulkOrderPacketInfo, retailOrderPacketInfo, attributes, attachmentIds, markingAttachmentIds, workStepIds, salesSpuAssignItems, salesSpuRoutings)
    {
        Id = id;
    }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 修改销售产品命令处理器
/// </summary>
[TransientService]
public sealed class ModifySalesSpuCommandHandler : ICommandHandler<ModifySalesSpuCommand>
{
    private readonly ISalesSpuDomainService _domainService;
    private readonly ISalesSpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">销售产品领域服务</param>
    /// <param name="repository">销售产品仓储</param>
    public ModifySalesSpuCommandHandler(ISalesSpuDomainService domainService, ISalesSpuRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SalesSpu, "command.Id")]
    public async Task HandleAsync(ModifySalesSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSpu model = await _domainService.ModifyAsync(
            command.Id,
            command.Code,
            command.Name,
            command.Description,
            command.BulkOrderPacketInfo,
            command.RetailOrderPacketInfo,
            command.Attributes,
            command.AttachmentIds,
            command.MarkingAttachmentIds,
            cancellationToken);

        await AddSalesSpuCommandHandler.SyncChildrenAsync(_domainService, model, command.SalesSpuAssignItems, command.WorkStepIds, command.SalesSpuRoutings, cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
