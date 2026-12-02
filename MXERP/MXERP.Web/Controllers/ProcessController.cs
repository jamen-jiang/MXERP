using MXERP.Application.Processes.Commands;
using MXERP.Application.Processes.Queries;
using MXERP.Application.Processes.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 工序接口(对应 Java ProcessController)
/// </summary>
[Tags("工序管理")]
public sealed class ProcessController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly ProcessService _processService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="processService">工序服务</param>
    public ProcessController(ICommandBus commandBus, IQueryBus queryBus, ProcessService processService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _processService = processService;
    }

    /// <summary>
    /// 查询工序基础资料列表(下拉框用, 带缓存)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>工序列表</returns>
    [EndpointSummary("查询工序基础资料列表")]
    [Cacheable(CacheConst.Processes)]
    [HttpGet]
    public Task<List<ProcessDto>> GetBasicProcesses([FromQuery] GetProcessesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询工序分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询工序分页列表")]
    [Permission("System_Process_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<ProcessDto>> Query([FromQuery] GetPageProcessesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询工序详情
    /// </summary>
    /// <param name="id">工序Id</param>
    /// <returns>工序</returns>
    [EndpointSummary("按Id查询工序详情")]
    [Permission("System_Process_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<ProcessDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetProcessByIdQuery(id));
    }

    /// <summary>
    /// 工序添加
    /// </summary>
    /// <param name="command">添加工序命令</param>
    /// <returns>新工序Id</returns>
    [EndpointSummary("工序添加")]
    [Permission("System_Process_Add")]
    [CacheEvict(CacheConst.Processes)]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddProcessCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 工序修改
    /// </summary>
    /// <param name="command">修改工序命令</param>
    [EndpointSummary("工序修改")]
    [Permission("System_Process_Modify")]
    [CacheEvict(CacheConst.Processes)]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifyProcessCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 工序删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("工序删除")]
    [Permission("System_Process_Remove")]
    [CacheEvict(CacheConst.Processes)]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的工序");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveProcessCommand(id));
        }
    }

    /// <summary>
    /// 工序导入模版导出
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("工序导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportProcessImportTemplateQuery());
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 工序导入
    /// </summary>
    /// <param name="file">Excel 文件</param>
    [EndpointSummary("工序导入")]
    [Permission("System_Process_Add", "System_Process_Modify")]
    [CacheEvict(CacheConst.Processes)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _processService.ImportFileAsync(stream);
    }
}
