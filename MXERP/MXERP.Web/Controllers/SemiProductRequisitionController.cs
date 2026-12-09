using MXERP.Application.SemiProductRequisitions.Queries;
using MXERP.Application.SemiProductRequisitions.Commands;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using MXERP.Web.Loggings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Snow.Application.Dtos;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 半成品备货申请
/// </summary>
[Tags("半成品备货申请")]
public sealed class SemiProductRequisitionController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    public SemiProductRequisitionController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询半成品备货申请
    /// </summary>
    [EndpointSummary("分页查询半成品备货申请")]
    [Permission("System_SemiProductRequisition_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<SemiProductRequisitionDto>> Query([FromQuery] GetPageSemiProductRequisitionsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询半成品备货申请详情
    /// </summary>
    [EndpointSummary("查询半成品备货申请详情")]
    [Permission("System_SemiProductRequisition_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<SemiProductRequisitionDto?> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetSemiProductRequisitionByIdQuery(id));
    }

    /// <summary>
    /// 添加半成品备货申请
    /// </summary>
    [EndpointSummary("添加半成品备货申请")]
    [Permission("System_SemiProductRequisition_Add")]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddSemiProductRequisitionCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改半成品备货申请
    /// </summary>
    [EndpointSummary("修改半成品备货申请")]
    [Permission("System_SemiProductRequisition_Modify")]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifySemiProductRequisitionCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 提交半成品备货申请
    /// </summary>
    [EndpointSummary("提交半成品备货申请")]
    [Permission("System_SemiProductRequisition_Submit")]
    [HttpPut]
    [OperationLog]
    public async Task Submit([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要提交的半成品备货申请");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CommitSemiProductRequisitionCommand(id));
        }
    }

    /// <summary>
    /// 取消半成品备货申请
    /// </summary>
    [EndpointSummary("取消半成品备货申请")]
    [Permission("System_SemiProductRequisition_Cancel")]
    [HttpPut]
    [OperationLog]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的半成品备货申请");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelSemiProductRequisitionCommand(id));
        }
    }

    /// <summary>
    /// 删除半成品备货申请
    /// </summary>
    [EndpointSummary("删除半成品备货申请")]
    [Permission("System_SemiProductRequisition_Remove")]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的半成品备货申请");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSemiProductRequisitionCommand(id));
        }
    }
}