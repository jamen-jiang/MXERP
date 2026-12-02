using System.Globalization;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Workflows;

namespace MXERP.Application.Workflows;

/// <summary>
/// 审批工作流服务实现
/// </summary>
/// <remarks>
/// <para>流程定义标识与 Java 侧一致: 申购单 → PurchaseRequisitionApproval。</para>
/// <para>与 Java 的差异: Flowable 允许预生成实例Id后回填, Elsa 的 runner 不接受预置实例Id,
/// 因此这里先启动流程拿到真实实例Id, 再用它创建 Work 待办; 审批结果直接写 Work 与 WorkLog。</para>
/// </remarks>
[ScopedService]
public sealed class ApprovalWorkflowService : IApprovalWorkflowService
{
    /// <summary>
    /// 业务类型到流程定义标识的映射(对应 Java 的 PROCESS_KEY_MAP)
    /// </summary>
    private static readonly Dictionary<WorkBusinessTypeEnum, string> ProcessKeyMap = new()
    {
        [WorkBusinessTypeEnum.PurchaseRequisitionOrder] = "PurchaseRequisitionApproval",
    };

    private readonly ISnowWorkflowRunner _workflowRunner;
    private readonly IWorkRepository _workRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workflowRunner">工作流运行器</param>
    /// <param name="workRepository">工作仓储</param>
    public ApprovalWorkflowService(ISnowWorkflowRunner workflowRunner, IWorkRepository workRepository)
    {
        _workflowRunner = workflowRunner;
        _workRepository = workRepository;
    }

    /// <inheritdoc />
    public async Task<string> StartApprovalWorkflowAsync(
        WorkBusinessTypeEnum businessType,
        long businessId,
        string businessNumber,
        long applicantId,
        long? departmentId = null,
        CancellationToken cancellationToken = default)
    {
        if (!ProcessKeyMap.TryGetValue(businessType, out string? processKey))
        {
            throw new UserFriendlyException("未配置业务类型对应的流程：" + businessType);
        }

        Dictionary<string, object?> input = new()
        {
            ["businessId"] = businessId,
            ["businessNumber"] = businessNumber,
            ["applicantId"] = applicantId,
            ["departmentId"] = departmentId,
        };

        SnowWorkflowResult result = await _workflowRunner.StartAsync(processKey, input, cancellationToken);

        Work work = new(
            result.WorkflowInstanceId,
            businessType.GetDescription() + "审批",
            businessType.ToString(),
            businessId,
            businessNumber);

        await _workRepository.InsertAsync(work, autoSave: true, cancellationToken);

        return result.WorkflowInstanceId;
    }

    /// <inheritdoc />
    public async Task CompleteTaskAsync(
        string workflowId,
        long userId,
        string userName,
        UserTaskStatusEnum status,
        string? remark = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workflowId))
        {
            throw new UserFriendlyException("工作流Id不能为空!");
        }

        Work work = await _workRepository.GetByWorkflowIdAsync(workflowId, cancellationToken)
            ?? throw new UserFriendlyException("未找到待办任务，workflowId=" + workflowId);

        // 对齐 Java: 待办任务名取自流程节点标识(Check / Approve), 为空说明当前没有待办
        if (string.IsNullOrWhiteSpace(work.CurrentTask))
        {
            throw new UserFriendlyException("未找到待办任务，workflowId=" + workflowId);
        }

        // 对齐 Java: 认领人记录的是操作人 Id 字符串, 不是姓名
        if (!string.IsNullOrWhiteSpace(work.CurrentTaskAssigner)
            && !string.Equals(work.CurrentTaskAssigner, userId.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal))
        {
            throw new UserFriendlyException("任务已被 " + work.CurrentTaskAssigner + " 认领，无法操作");
        }

        work.AddLog(work.CurrentTask, userId, userName, status.ToString(), remark);

        if (status == UserTaskStatusEnum.Approve)
        {
            work.Finish();
        }

        await _workRepository.UpdateAsync(work, autoSave: true, cancellationToken);
    }
}
