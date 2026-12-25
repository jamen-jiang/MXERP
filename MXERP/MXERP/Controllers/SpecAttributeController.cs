using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SpecAttributes.Commands;
using MXERP.Application.SpecAttributes.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Loggings;
using Snow.AspNetCore.Caching;

namespace MXERP.Controllers;

/// <summary>
/// 属性管理: 路由与参数形状对齐 Java 侧 SpecAttributeController(@RequestMapping("/SpecAttribute"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/SpecAttribute/{动作名}。</para>
/// <para>缓存挂在动作上, 与 Java 侧 @Cacheable/@CacheEvict(CacheConst.ATTRIBUTES) 的位置一一对应。</para>
/// </summary>
[Tags("属性管理")]
public sealed class SpecAttributeController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public SpecAttributeController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 下拉用的全量属性(含属性项与校验规则)
    /// </summary>
    /// <returns>属性列表</returns>
    [EndpointSummary("获取属性基础数据")]
    [Cacheable(CacheConst.SpecAttributes)]
    [HttpGet]
    public Task<List<SpecAttributeDto>> GetBasicSpecAttributes()
    {
        return _queryBus.QueryAsync(new GetSpecAttributesQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询属性分页列表")]
    [Permission("System_SpecAttribute_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<SpecAttributeDto>> Query([FromQuery] GetPageSpecAttributesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">属性Id</param>
    /// <returns>属性</returns>
    [EndpointSummary("按Id查询属性详情")]
    [Permission("System_SpecAttribute_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<SpecAttributeDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetSpecAttributeByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加属性命令</param>
    /// <returns>新属性Id</returns>
    [EndpointSummary("属性添加")]
    [Permission("System_SpecAttribute_Add")]
    [CacheEvict(CacheConst.SpecAttributes)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddSpecAttributeCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改属性命令</param>
    /// <returns>被修改的属性Id</returns>
    [EndpointSummary("属性修改")]
    [Permission("System_SpecAttribute_Modify")]
    [CacheEvict(CacheConst.SpecAttributes)]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifySpecAttributeCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">属性Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("属性删除")]
    [Permission("System_SpecAttribute_Remove")]
    [CacheEvict(CacheConst.SpecAttributes)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSpecAttributeCommand(id));
        }
    }
}
