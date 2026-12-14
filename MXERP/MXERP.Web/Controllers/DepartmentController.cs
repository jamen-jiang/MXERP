using MXERP.Application.Departments.Commands;
using MXERP.Application.Departments.Queries;
using MXERP.Common.Consts;
using Snow.AspNetCore.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 部门管理: 路由与参数形状对齐 Java 侧 DepartmentController(@RequestMapping("/Department"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/Department/{动作名}。</para>
/// </summary>
[Tags("部门管理")]
public sealed class DepartmentController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public DepartmentController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 下拉用的全量部门
    /// </summary>
    /// <returns>部门列表</returns>
    [EndpointSummary("查询部门基础资料列表")]
    [Cacheable(CacheConst.Departments)]
    [HttpGet]
    public Task<List<DepartmentDto>> GetBasicDepartments()
    {
        return _queryBus.QueryAsync(new GetDepartmentsQuery());
    }

    /// <summary>
    /// 部门列表: 公司Id / 父Id 可选, 为空表示不参与过滤
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 companyId / parentId)</param>
    /// <returns>部门列表</returns>
    [EndpointSummary("查询部门列表")]
    [Permission("System_Department_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<List<DepartmentDto>> Query([FromQuery] GetDepartmentsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">部门Id</param>
    /// <returns>部门</returns>
    [EndpointSummary("按Id查询部门详情")]
    [Permission("System_Department_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<DepartmentDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetDepartmentByIdQuery(id));
    }

    /// <summary>
    /// 新增: 领域服务会按父级算层级, 子部门的层级一并刷新
    /// </summary>
    /// <param name="command">添加部门命令</param>
    /// <returns>新部门Id</returns>
    [EndpointSummary("部门添加")]
    [Permission("System_Department_Add")]
    [CacheEvict(CacheConst.Departments)]
    [OperationLog]
    [HttpPost]
    public Task<long> Add([FromBody] AddDepartmentCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改部门命令</param>
    /// <returns>被修改的部门Id</returns>
    [EndpointSummary("部门修改")]
    [Permission("System_Department_Modify")]
    [CacheEvict(CacheConst.Departments)]
    [OperationLog]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyDepartmentCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 连同所有子部门一起软删除
    /// </summary>
    /// <param name="ids">部门Id集合(前端以 ids 查询串传, 支持一次多个)</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("部门删除")]
    [Permission("System_Department_Remove")]
    [CacheEvict(CacheConst.Departments)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的部门");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveDepartmentCommand(id));
        }
    }
}
