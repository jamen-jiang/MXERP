using MXERP.Application.CustomerGroups.Commands;
using MXERP.Application.CustomerGroups.Queries;
using MXERP.Common.Consts;
using MXERP.Loggings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Snow.AspNetCore.Caching;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Controllers;

/// <summary>
/// 客户分组管理
/// </summary>
[Tags("客户分组管理")]
public sealed class CustomerGroupController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public CustomerGroupController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 下拉用的全量客户分组
    /// </summary>
    /// <returns>客户分组列表</returns>
    [EndpointSummary("查询客户分组基础资料列表")]
    [Cacheable(CacheConst.CustomerGroups)]
    [HttpGet]
    public Task<List<CustomerGroupDto>> GetBasicCustomerGroups()
    {
        return _queryBus.QueryAsync(new GetCustomerGroupsQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize/code/name)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询客户分组分页列表")]
    [Permission("System_CustomerGroup_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<CustomerGroupDto>> Query([FromQuery] GetPageCustomerGroupsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">客户分组Id</param>
    /// <returns>客户分组</returns>
    [EndpointSummary("按Id查询客户分组详情")]
    [Permission("System_CustomerGroup_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<CustomerGroupDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetCustomerGroupByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加客户分组命令</param>
    /// <returns>新客户分组Id</returns>
    [EndpointSummary("客户分组添加")]
    [Permission("System_CustomerGroup_Add")]
    [CacheEvict(CacheConst.CustomerGroups)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddCustomerGroupCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改客户分组命令</param>
    /// <returns>被修改的客户分组Id</returns>
    [EndpointSummary("客户分组修改")]
    [Permission("System_CustomerGroup_Modify")]
    [CacheEvict(CacheConst.CustomerGroups)]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyCustomerGroupCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">客户分组Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("客户分组删除")]
    [Permission("System_CustomerGroup_Remove")]
    [CacheEvict(CacheConst.CustomerGroups)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的客户分组");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveCustomerGroupCommand(id));
        }
    }
}
