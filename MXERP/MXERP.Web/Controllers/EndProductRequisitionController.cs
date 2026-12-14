using MXERP.Application.EndProductRequisitions.Queries;
using MXERP.Application.EndProductRequisitions.Commands;
using MXERP.Common.Responses;
using Snow.AspNetCore.Security;
using MXERP.Web.Loggings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Snow.Application.Dtos;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 成品备货申请
/// </summary>
[Tags("成品备货申请")]
public sealed class EndProductRequisitionController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    public EndProductRequisitionController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询成品备货申请
    /// </summary>
    [EndpointSummary("分页查询成品备货申请")]
    [Permission("System_EndProductRequisition_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<EndProductRequisitionDto>> Query([FromQuery] GetPageEndProductRequisitionsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询成品备货申请详情
    /// </summary>
    [EndpointSummary("查询成品备货申请详情")]
    [Permission("System_EndProductRequisition_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<EndProductRequisitionDto?> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetEndProductRequisitionByIdQuery(id));
    }

    /// <summary>
    /// 添加成品备货申请
    /// </summary>
    [EndpointSummary("添加成品备货申请")]
    [Permission("System_EndProductRequisition_Add")]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddEndProductRequisitionCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改成品备货申请
    /// </summary>
    [EndpointSummary("修改成品备货申请")]
    [Permission("System_EndProductRequisition_Modify")]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyEndProductRequisitionCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 提交成品备货申请
    /// </summary>
    [EndpointSummary("提交成品备货申请")]
    [Permission("System_EndProductRequisition_Submit")]
    [OperationLog]
    [HttpPut]
    public async Task Submit([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要提交的成品备货申请");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CommitEndProductRequisitionCommand(id));
        }
    }

    /// <summary>
    /// 取消成品备货申请
    /// </summary>
    [EndpointSummary("取消成品备货申请")]
    [Permission("System_EndProductRequisition_Cancel")]
    [OperationLog]
    [HttpPut]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的成品备货申请");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelEndProductRequisitionCommand(id));
        }
    }

    /// <summary>
    /// 删除成品备货申请
    /// </summary>
    [EndpointSummary("删除成品备货申请")]
    [Permission("System_EndProductRequisition_Remove")]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的成品备货申请");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveEndProductRequisitionCommand(id));
        }
    }
}