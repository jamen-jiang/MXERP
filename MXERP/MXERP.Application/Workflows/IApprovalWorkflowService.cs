using MXERP.Domain.Works;

namespace MXERP.Application.Workflows;

/// <summary>
/// 审批工作流服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 ApprovalWorkflowService。Java 侧由 Flowable 引擎驱动, .NET 侧直接用 Elsa:
/// 流程定义见 <see cref="PurchaseRequisitionApproval"/>, 启动/恢复走 Elsa 的 IWorkflowRuntime 与 IWorkflowResumer,
/// 本地用 Work 聚合承载待办与审批日志。
/// </remarks>
public interface IApprovalWorkflowService
{
    /// <summary>
    /// 发起审批工作流
    /// </summary>
    /// <param name="businessType">业务类型</param>
    /// <param name="businessId">业务Id</param>
    /// <param name="businessNumber">业务编号</param>
    /// <param name="applicantId">申请人Id</param>
    /// <param name="departmentId">申请人部门Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作流实例Id</returns>
    Task<string> StartApprovalWorkflowAsync(
        WorkBusinessTypeEnum businessType,
        long businessId,
        string businessNumber,
        long applicantId,
        long? departmentId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 完成当前审批任务
    /// </summary>
    /// <param name="workflowId">工作流实例Id</param>
    /// <param name="userId">处理人Id</param>
    /// <param name="userName">处理人名称</param>
    /// <param name="status">审批结果</param>
    /// <param name="remark">审批意见(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task CompleteTaskAsync(
        string workflowId,
        long userId,
        string userName,
        UserTaskStatusEnum status,
        string? remark = null,
        CancellationToken cancellationToken = default);
}
