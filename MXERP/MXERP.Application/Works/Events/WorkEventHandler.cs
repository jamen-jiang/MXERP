using MXERP.Application.Workflows;
using MXERP.Domain.PurchaseRequisitionOrders;
using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.EventBus;

namespace MXERP.Application.Works.Events;

/// <summary>
/// 工作事件处理器: 对齐 Java 侧 WorkEventHandler
/// </summary>
/// <remarks>
/// 申购单提交后启动审批流程, Work 记录由 AddWorkCommand 统一创建。
/// </remarks>
[TransientService]
public sealed class WorkEventHandler : IEventHandler<PurchaseRequisitionOrderCommittedEvent>
{
    private readonly IApprovalWorkflowService _approvalWorkflowService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="approvalWorkflowService">审批工作流服务</param>
    public WorkEventHandler(IApprovalWorkflowService approvalWorkflowService)
    {
        _approvalWorkflowService = approvalWorkflowService;
    }

    /// <summary>
    /// 申购单提交后: 发起审批工作流
    /// </summary>
    /// <param name="event">申购单提交事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task HandleAsync(PurchaseRequisitionOrderCommittedEvent @event, CancellationToken cancellationToken = default)
    {
        return _approvalWorkflowService.StartApprovalWorkflowAsync(
            WorkBusinessTypeEnum.PurchaseRequisitionOrder,
            @event.AggregateRoot.Id,
            @event.Number,
            @event.CreatorId ?? 0L,
            @event.DepartmentId,
            cancellationToken);
    }
}
