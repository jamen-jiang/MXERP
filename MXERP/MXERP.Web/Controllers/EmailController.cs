using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Emails.Commands;
using MXERP.Application.Emails.Queries;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;

namespace MXERP.Web.Controllers;

/// <summary>
/// 邮件管理
/// </summary>
/// <remarks>
/// 路由由 ApiControllerBase 提供, 与 Java 侧 EmailController 一一对应。
/// </remarks>
[Tags("邮件管理")]
public sealed class EmailController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public EmailController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询邮件分页列表")]
    [Permission("System_Email_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<EmailDto>> Query([FromQuery] GetPageEmailsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">邮件Id</param>
    /// <returns>邮件</returns>
    [EndpointSummary("按Id查询邮件详情")]
    [Permission("System_Email_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<EmailDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetEmailByIdQuery(id));
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改邮件命令</param>
    /// <returns>表示修改过程的任务</returns>
    [EndpointSummary("邮件修改")]
    [Permission("System_Email_Modify")]
    [OperationLog]
    [HttpPut]
    public Task Modify([FromBody] ModifyEmailCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 重发: 前端以 ids 查询串传, 支持一次多封
    /// </summary>
    /// <param name="ids">邮件Id集合</param>
    /// <returns>表示重发过程的任务</returns>
    [EndpointSummary("邮件重发")]
    [Permission("System_Email_Resend")]
    [OperationLog]
    [HttpPut]
    public Task Resend([FromQuery(Name = "ids")] long[] ids)
    {
        return _commandBus.SendAsync(new ResendEmailCommand(ids));
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">邮件Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("邮件删除")]
    [Permission("System_Email_Remove")]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveEmailCommand(id));
        }
    }
}
