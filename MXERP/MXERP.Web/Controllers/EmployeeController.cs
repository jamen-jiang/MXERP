using MXERP.Application.Employees.Commands;
using MXERP.Application.Employees.Queries;
using MXERP.Application.Employees.Services;
using MXERP.Common.Consts;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 员工接口(对应 Java EmployeeController)
/// </summary>
[Tags("员工管理", "员工增删改查")]
public sealed class EmployeeController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly EmployeeService _employeeService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="employeeService">员工服务</param>
    public EmployeeController(ICommandBus commandBus, IQueryBus queryBus, EmployeeService employeeService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _employeeService = employeeService;
    }

    /// <summary>
    /// 查询员工基础资料列表(下拉框用, 带缓存)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>员工列表</returns>
    [EndpointSummary("查询员工基础资料列表")]
    [Cacheable(CacheConst.Employees)]
    [HttpGet]
    public Task<List<EmployeeDto>> GetBasicEmployees([FromQuery] GetEmployeesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询员工分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询员工分页列表")]
    [Permission("System_Employee_View")]
    [HttpGet]
    public Task<PagedResultDto<EmployeeDto>> Query([FromQuery] GetPageEmployeesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询员工详情
    /// </summary>
    /// <param name="id">员工Id</param>
    /// <returns>员工</returns>
    [EndpointSummary("按Id查询员工详情")]
    [Permission("System_Employee_View")]
    [HttpGet]
    public Task<EmployeeDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetEmployeeByIdQuery(id));
    }

    /// <summary>
    /// 员工添加
    /// </summary>
    /// <param name="command">添加员工命令</param>
    /// <returns>新员工Id</returns>
    [EndpointSummary("员工添加")]
    [Permission("System_Employee_Add")]
    [CacheEvict(CacheConst.Employees)]
    [HttpPost]
    public Task<long> Add([FromBody] AddEmployeeCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 员工修改
    /// </summary>
    /// <param name="command">修改员工命令</param>
    /// <returns>员工Id</returns>
    [EndpointSummary("员工修改")]
    [Permission("System_Employee_Modify")]
    [CacheEvict(CacheConst.Employees)]
    [HttpPut]
    public Task<long> Modify([FromBody] ModifyEmployeeCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 员工删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("员工删除")]
    [Permission("System_Employee_Remove")]
    [CacheEvict(CacheConst.Employees)]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new ApiException("请选择要删除的员工");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveEmployeeCommand(id));
        }
    }

    /// <summary>
    /// 员工导入模版导出
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("员工导入模版导出")]
    [HttpPost]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportEmployeeImportTemplateQuery());
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 员工导入
    /// </summary>
    /// <param name="file">Excel 文件</param>
    [EndpointSummary("员工导入")]
    [Permission("System_Employee_Add", "System_Employee_Modify")]
    [CacheEvict(CacheConst.Employees)]
    [HttpPost]
    public async Task Import([FromForm] IFormFile? file)
    {
        if (file is null)
        {
            throw new ApiException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        await _employeeService.ImportFileAsync(stream);
    }
}
