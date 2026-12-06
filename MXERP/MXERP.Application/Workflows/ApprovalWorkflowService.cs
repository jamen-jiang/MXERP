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
/// 流程此刻挂起在哪个节点由书签名给出(Check / Approve), 这里把书签名同步到 Work 的当前任务。</para>
/// <para>与 Java 的差异: Flowable 允许预生成实例Id后回填, Elsa 不接受预置实例Id, 因此先启动流程拿到真实实例Id再建 Work。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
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

        Work work = new(
            started.WorkflowInstanceId,
            businessType.GetDescription() + "审批",
            businessType.ToString(),
            businessId,
            businessNumber);

        // 启动后流程立刻挂起在第一个审批节点, 书签名即当前任务; 认领人暂无分配规则, 留空表示谁都能处理
        work.Modify(CurrentTaskOf(started), string.Empty);

        await _workRepository.InsertAsync(work, autoSave: true, cancellationToken);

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

        // 对齐 Java: 待办任务名取自流程节点标识(Check / Approve), 为空说明当前没有待办
        if (string.IsNullOrWhiteSpace(work.CurrentTask))
        {
            throw new UserFriendlyException("未找到待办任务，workflowId=" + workflowId);
        }

        // 对齐 Java: 认领人记录的是操作人 Id 字符串, 不是姓名; 未分配时不做限制
        if (!string.IsNullOrWhiteSpace(work.CurrentTaskAssigner)
            && !string.Equals(work.CurrentTaskAssigner, userId.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal))
        {
            throw new UserFriendlyException("任务已被 " + work.CurrentTaskAssigner + " 认领，无法操作");
        }

        string taskName = work.CurrentTask;

        if (status == UserTaskStatusEnum.Refuse)
        {
            // 驳回即终止: 引擎侧取消实例(取消后不能再恢复), 业务侧落日志并结束 Work, 单据状态由 WorkLogAddedEvent 改
            IWorkflowClient client = await _workflowRuntime.CreateClientAsync(workflowId, cancellationToken);
            await client.CancelAsync(cancellationToken);

            work.AddLog(taskName, userId, userName, status.ToString(), remark);
            work.Finish();

            await _workRepository.UpdateAsync(work, autoSave: true, cancellationToken);
            return;
        }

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
                },
            },
            cancellationToken)];

        RunWorkflowInstanceResponse response = responses.FirstOrDefault()
            ?? throw new UserFriendlyException("工作流实例已结束或当前节点已被处理，workflowId=" + workflowId);

        work.AddLog(taskName, userId, userName, status.ToString(), remark);

        if (response.Status == WorkflowStatus.Finished)
        {
            work.Finish();
        }
        else
        {
            // 流程停到下一个审批节点: 当前任务换成新的书签名
            work.Modify(CurrentTaskOf(response), string.Empty);
        }

        await _workRepository.UpdateAsync(work, autoSave: true, cancellationToken);
    }

    /// <summary>
    /// 取流程实例当前挂起的审批节点名(即书签名)
    /// </summary>
    /// <param name="response">流程实例运行结果</param>
    /// <returns>当前任务名</returns>
    private static string CurrentTaskOf(RunWorkflowInstanceResponse response)
    {
        string? taskName = response.Bookmarks
            .Select(x => x.Name)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));

        return taskName
            ?? throw new UserFriendlyException("流程没有停在任何审批节点，请检查流程定义。");
    }
}
