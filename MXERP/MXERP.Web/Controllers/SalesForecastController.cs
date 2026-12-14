using MXERP.Application.SalesForecasts.Queries;
using MXERP.Application.SalesForecasts.Commands;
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
/// 销售预测
/// </summary>
[Tags("销售预测")]
public sealed class SalesForecastController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    public SalesForecastController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询销售预测
    /// </summary>
    [EndpointSummary("分页查询销售预测")]
    [Permission("System_SalesForecast_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<SalesForecastDto>> Query([FromQuery] GetPageSalesForecastsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询销售预测详情
    /// </summary>
    [EndpointSummary("查询销售预测详情")]
    [Permission("System_SalesForecast_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<SalesForecastDto?> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetSalesForecastByIdQuery(id));
    }

    /// <summary>
    /// 添加销售预测
    /// </summary>
    [EndpointSummary("添加销售预测")]
    [Permission("System_SalesForecast_Add")]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddSalesForecastCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改销售预测
    /// </summary>
    [EndpointSummary("修改销售预测")]
    [Permission("System_SalesForecast_Modify")]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifySalesForecastCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 提交销售预测
    /// </summary>
    [EndpointSummary("提交销售预测")]
    [Permission("System_SalesForecast_Submit")]
    [OperationLog]
    [HttpPut]
    public async Task Submit([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要提交的销售预测");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CommitSalesForecastCommand(id));
        }
    }

    /// <summary>
    /// 取消销售预测
    /// </summary>
    [EndpointSummary("取消销售预测")]
    [Permission("System_SalesForecast_Cancel")]
    [OperationLog]
    [HttpPut]
    public async Task Cancel([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要取消的销售预测");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new CancelSalesForecastCommand(id));
        }
    }

    /// <summary>
    /// 删除销售预测
    /// </summary>
    [EndpointSummary("删除销售预测")]
    [Permission("System_SalesForecast_Remove")]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的销售预测");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSalesForecastCommand(id));
        }
    }
}