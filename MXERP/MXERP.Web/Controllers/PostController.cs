using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Posts.Commands;
using MXERP.Application.Posts.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 岗位管理
/// </summary>
/// <remarks>
/// 路由由 ApiControllerBase 提供, 与 Java 侧 PostController 一一对应。
/// </remarks>
[Tags("岗位管理")]
public sealed class PostController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public PostController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 下拉用的全量岗位
    /// </summary>
    /// <returns>岗位列表</returns>
    [EndpointSummary("查询岗位基础资料列表")]
    [Cacheable(CacheConst.Posts)]
    [HttpGet]
    public Task<List<PostDto>> GetBasicPosts()
    {
        return _queryBus.QueryAsync(new GetPostsQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询岗位分页列表")]
    [Permission("System_Post_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<PostDto>> Query([FromQuery] GetPagePostsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">岗位Id</param>
    /// <returns>岗位</returns>
    [EndpointSummary("按Id查询岗位详情")]
    [Permission("System_Post_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PostDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetPostByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加岗位命令</param>
    /// <returns>新岗位Id</returns>
    [EndpointSummary("岗位添加")]
    [Permission("System_Post_Add")]
    [CacheEvict(CacheConst.Posts)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddPostCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改岗位命令</param>
    /// <returns>被修改的岗位Id</returns>
    [EndpointSummary("岗位修改")]
    [Permission("System_Post_Modify")]
    [CacheEvict(CacheConst.Posts)]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyPostCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">岗位Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("岗位删除")]
    [Permission("System_Post_Remove")]
    [CacheEvict(CacheConst.Posts)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的岗位");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemovePostCommand(id));
        }
    }
}
