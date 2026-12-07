using System.Globalization;
using Elsa.Common.Models;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using Elsa.Workflows.Runtime;
using Elsa.Workflows.Runtime.Filters;
using Elsa.Workflows.Runtime.Messages;
using Elsa.Workflows.Runtime.Options;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Application.Workflows;

/// <summary>
/// 审批工作流服务实现
/// </summary>
/// <remarks>
/// <para>流程定义标识与 Java 侧一致: 申购单 → PurchaseRequisitionApproval(代码方式定义, 见 <see cref="PurchaseRequisitionApproval"/>)。</para>
/// <para>引擎直接用 Elsa: 启动走 <see cref="IWorkflowRuntime"/> 的客户端, 审批走 <see cref="IWorkflowResumer"/> 按书签恢复。
/// Work 的建立、当前任务、候选人、日志和结束都由流程活动处理, 与 Java 的 TaskListener/JavaDelegate 对应。</para>
/// <para>与 Java 的差异: Flowable 允许预生成实例Id后回填, Elsa 不接受预置实例Id, 因此由流程的第一个活动
/// <see cref="FetchReviewersActivity"/> 用真实实例Id建立 Work。</para>
/// </remarks>
[ScopedService]
public sealed class ApprovalWorkflowService : IApprovalWorkflowService
{
    /// <summary>
    /// 恢复书签时传给流程的审批结果键
    /// </summary>
    private const string StatusInputKey = "status";

    /// <summary>
    /// 恢复书签时传给流程的审批意见键
    /// </summary>
    private const string RemarkInputKey = "remark";

    /// <summary>
    /// 恢复书签时传给流程的处理人Id键
    /// </summary>
    private const string UserIdInputKey = "userId";

    /// <summary>
    /// 恢复书签时传给流程的处理人名称键
    /// </summary>
    private const string UserNameInputKey = "userName";

    /// <summary>
    /// 业务类型到流程定义标识的映射(对应 Java 的 PROCESS_KEY_MAP)
    /// </summary>
    private static readonly Dictionary<WorkBusinessTypeEnum, string> ProcessKeyMap = new()
    {
        [WorkBusinessTypeEnum.PurchaseRequisitionOrder] = nameof(PurchaseRequisitionApproval),
    };

    private readonly IWorkflowRuntime _workflowRuntime;
    private readonly IWorkflowResumer _workflowResumer;
    private readonly IWorkRepository _workRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workflowRuntime">工作流运行时(创建实例)</param>
    /// <param name="workflowResumer">书签恢复器(推进审批节点)</param>
    /// <param name="workRepository">工作仓储</param>
    public ApprovalWorkflowService(
        IWorkflowRuntime workflowRuntime,
        IWorkflowResumer workflowResumer,
        IWorkRepository workRepository)
    {
        _workflowRuntime = workflowRuntime;
        _workflowResumer = workflowResumer;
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

        Dictionary<string, object> input = new()
        {
            ["businessType"] = businessType.ToString(),
            ["workName"] = businessType.GetEnumDescription() + "审批",
            ["businessId"] = businessId,
            ["businessNumber"] = businessNumber,
            ["applicantId"] = applicantId,
            ["departmentId"] = departmentId ?? 0L,
        };

        IWorkflowClient client = await _workflowRuntime.CreateClientAsync(cancellationToken);

        RunWorkflowInstanceResponse started = await client.CreateAndRunInstanceAsync(
            new CreateAndRunWorkflowInstanceRequest
            {
                WorkflowDefinitionHandle = WorkflowDefinitionHandle.ByDefinitionId(processKey, VersionOptions.Published),
                CorrelationId = businessType + ":" + businessId.ToString(CultureInfo.InvariantCulture),
                Input = input,
            },
            cancellationToken);

        // 对齐 Java: 流程启动后马上挂起在第一个审批节点; Work 的建立/当前任务由流程活动完成
        return started.WorkflowInstanceId;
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

        // 对齐 Java: 按当前任务名定位书签; 任务名为空说明当前没有待办
        if (string.IsNullOrWhiteSpace(work.CurrentTask))
        {
            throw new UserFriendlyException("未找到待办任务，workflowId=" + workflowId);
        }

        string taskName = work.CurrentTask;

        List<RunWorkflowInstanceResponse> responses = [.. await _workflowResumer.ResumeAsync(
            new BookmarkFilter
            {
                WorkflowInstanceId = workflowId,
                Name = taskName,
            },
            new ResumeBookmarkOptions
            {
                Input = new Dictionary<string, object>
                {
                    [StatusInputKey] = status.ToString(),
                    [RemarkInputKey] = remark ?? string.Empty,
                    [UserIdInputKey] = userId,
                    [UserNameInputKey] = userName,
                },
            },
            cancellationToken)];

        RunWorkflowInstanceResponse response = responses.FirstOrDefault()
            ?? throw new UserFriendlyException("工作流实例已结束或当前节点已被处理，workflowId=" + workflowId);

        // Elsa 会把书签回调中的异常记录为 incident, 而不是让 ResumeAsync 抛出; 这里转成业务异常, 避免静默失败
        if (response.Incidents.Count > 0)
        {
            string detail = string.Join("; ", response.Incidents.Select(x => x.Message));
            throw new UserFriendlyException("审批任务处理失败：" + detail);
        }

        // 完成日志、候选人校验、下一节点/结束 Work 都由 ApprovalTaskActivity / FetchApproversActivity / FinishWorkActivity 处理
    }
}
