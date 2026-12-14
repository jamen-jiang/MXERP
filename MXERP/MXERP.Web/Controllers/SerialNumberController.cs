using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SerialNumbers.Commands;
using MXERP.Application.SerialNumbers.Queries;
using Snow.Application.Dtos;
using Snow.AspNetCore.Security;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 流水号管理
/// </summary>
/// <remarks>
/// 路由由 ApiControllerBase 提供, 与 Java 侧 SerialNumberController 一一对应; 该模块在 Java 侧没有缓存。
/// </remarks>
[Tags("流水号管理")]
public sealed class SerialNumberController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public SerialNumberController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 查询流水号分页列表
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询流水号分页列表")]
    [Permission("System_SerialNumber_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<SerialNumberDto>> Query([FromQuery] GetPageSerialNumbersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询流水号详情
    /// </summary>
    /// <param name="id">流水号Id</param>
    /// <returns>流水号</returns>
    [EndpointSummary("按Id查询流水号详情")]
    [Permission("System_SerialNumber_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<SerialNumberDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetSerialNumberByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加流水号命令</param>
    /// <returns>新流水号Id</returns>
    [EndpointSummary("流水号添加")]
    [Permission("System_SerialNumber_Add")]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddSerialNumberCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改流水号命令</param>
    /// <returns>被修改的流水号Id</returns>
    [EndpointSummary("流水号修改")]
    [Permission("System_SerialNumber_Modify")]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifySerialNumberCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">流水号Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("流水号删除")]
    [Permission("System_SerialNumber_Remove")]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的流水号");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSerialNumberCommand(id));
        }
    }
}

