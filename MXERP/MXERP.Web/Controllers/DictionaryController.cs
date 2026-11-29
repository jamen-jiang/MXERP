using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Dictionaries.Commands;
using MXERP.Application.Dictionaries.Queries;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 字典管理
/// </summary>
/// <remarks>路由由 ApiControllerBase 提供, 与 Java 侧 DictionaryController 一一对应。
/// Java 侧 GetComboBoxs 上是 @PermitAll(匿名可访问), 这里对应 [AllowAnonymous]。</remarks>
[Tags("字典管理")]
public sealed class DictionaryController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public DictionaryController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询字典分页列表")]
    [Permission("System_Dictionary_View")]
    [HttpGet]
    public Task<PagedResultDto<DictionaryDto>> Query([FromQuery] GetPageDictionariesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">字典Id</param>
    /// <returns>字典</returns>
    [EndpointSummary("按Id查询字典详情")]
    [Permission("System_Dictionary_View")]
    [HttpGet]
    public Task<DictionaryDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetDictionaryByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加字典命令</param>
    /// <returns>表示添加过程的任务</returns>
    [EndpointSummary("字典添加")]
    [Permission("System_Dictionary_Add")]
    [HttpPost]
    public Task Add([FromBody] AddDictionaryCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改字典命令</param>
    /// <returns>表示修改过程的任务</returns>
    [EndpointSummary("字典修改")]
    [Permission("System_Dictionary_Modify")]
    [HttpPut]
    public Task Modify([FromBody] ModifyDictionaryCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">字典Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("字典删除")]
    [Permission("System_Dictionary_Remove")]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        ArgumentNullException.ThrowIfNull(ids);

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveDictionaryCommand(id));
        }
    }

    /// <summary>
    /// 获取所有字典下拉框列表(匿名可访问, 登录页/公共下拉会用)
    /// </summary>
    /// <returns>下拉框列表</returns>
    [EndpointSummary("获取字典下拉框列表")]
    [AllowAnonymous]
    [HttpGet]
    public Task<List<ComboBoxDto>> GetComboBoxs()
    {
        return _queryBus.QueryAsync(new GetDictionaryComboBoxsQuery());
    }
}
