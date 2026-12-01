using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Works.Commands;
using MXERP.Application.Works.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Works;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using Snow.Security.Users;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 工作管理
/// </summary>
/// <remarks>
/// 对应 Java 侧 WorkController: 查询分页、处理(审批)、终止。
/// </remarks>
[Tags("工作管理")]
public sealed class WorkController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly Application.Workflows.IApprovalWorkflowService _approvalWorkflowService;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="approvalWorkflowService">审批工作流服务</param>
    /// <param name="currentUser">当前用户</param>
    public WorkController(
        ICommandBus commandBus,
        IQueryBus queryBus,
        Application.Workflows.IApprovalWorkflowService approvalWorkflowService,
        ICurrentUser currentUser)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _approvalWorkflowService = approvalWorkflowService;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 查询工作分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询工作分页列表")]
    [Permission("System_Work_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<WorkDto>> Query([FromQuery] GetPageWorksQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 工作处理(审批/批准)
    /// </summary>
    /// <param name="workflowId">工作流Id</param>
    /// <param name="status">操作结果(Approve / Refuse)</param>
    /// <param name="remark">备注(可空)</param>
    [EndpointSummary("工作处理")]
    [Permission("System_Work_Handle")]
    [HttpPut]
    [OperationLog]
    public Task Handle([FromQuery] string workflowId, [FromQuery] string status, [FromQuery] string? remark)
    {
        UserTaskStatusEnum userTaskStatus = Enum.Parse<UserTaskStatusEnum>(status.ToEnumName<UserTaskStatusEnum>("操作结果"));
        string userName = _currentUser.UserName ?? string.Empty;
        return _approvalWorkflowService.CompleteTaskAsync(workflowId, _currentUser.Id ?? 0L, userName, userTaskStatus, remark);
    }

    /// <summary>
    /// 工作终止
    /// </summary>
    /// <param name="command">终止工作命令</param>
    [EndpointSummary("工作终止")]
    [Permission("System_Work_Terminate")]
    [HttpPut]
    [OperationLog]
    public Task Terminate([FromQuery] TerminateWorkCommand command)
    {
        return _commandBus.SendAsync(command);
    }
}
