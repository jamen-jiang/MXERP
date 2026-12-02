using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Diameters.Commands;
using MXERP.Application.Diameters.Queries;
using MXERP.Application.Diameters.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 直径管理
/// </summary>
/// <remarks>
/// 路由由 ApiControllerBase 提供, 与 Java 侧 DiameterController 一一对应。
/// </remarks>
[Tags("直径管理")]
public sealed class DiameterController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly DiameterService _diameterService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="diameterService">直径应用服务</param>
    public DiameterController(ICommandBus commandBus, IQueryBus queryBus, DiameterService diameterService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _diameterService = diameterService;
    }

    /// <summary>
    /// 下拉用的全量直径
    /// </summary>
    /// <returns>直径列表</returns>
    [EndpointSummary("查询直径基础资料列表")]
    [Cacheable(CacheConst.Diameters)]
    [HttpGet]
    public Task<List<DiameterDto>> GetBasicDiameters()
    {
        return _queryBus.QueryAsync(new GetDiametersQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询直径分页列表")]
    [Permission("System_Diameter_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<DiameterDto>> Query([FromQuery] GetPageDiametersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">直径Id</param>
    /// <returns>直径</returns>
    [EndpointSummary("按Id查询直径详情")]
    [Permission("System_Diameter_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<DiameterDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetDiameterByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加直径命令</param>
    /// <returns>新直径Id</returns>
    [EndpointSummary("直径添加")]
    [Permission("System_Diameter_Add")]
    [CacheEvict(CacheConst.Diameters)]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddDiameterCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改直径命令</param>
    /// <returns>被修改的直径Id</returns>
    [EndpointSummary("直径修改")]
    [Permission("System_Diameter_Modify")]
    [CacheEvict(CacheConst.Diameters)]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifyDiameterCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 设置默认直径
    /// </summary>
    /// <param name="id">直径Id</param>
    /// <returns>表示设置过程的任务</returns>
    [EndpointSummary("设置默认直径")]
    [Permission("System_Diameter_SetDefault")]
    [CacheEvict(CacheConst.Diameters)]
    [HttpPut]
    [OperationLog]
    public Task MarkDefault([FromQuery] long id)
    {
        return _commandBus.SendAsync(new MarkDefaultDiameterCommand(id));
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">直径Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("直径删除")]
    [Permission("System_Diameter_Remove")]
    [CacheEvict(CacheConst.Diameters)]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveDiameterCommand(id));
        }
    }

    /// <summary>
    /// 直径导入模版导出
    /// </summary>
    /// <returns>模版文件</returns>
    [EndpointSummary("直径导入模版导出")]
    [Permission("System_Diameter_View")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportDiameterImportTemplateQuery());

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 直径导入
    /// </summary>
    /// <param name="file">Excel 文件</param>
    /// <returns>表示导入过程的任务</returns>
    [EndpointSummary("直径导入")]
    [Permission("System_Diameter_Add", "System_Diameter_Modify")]
    [CacheEvict(CacheConst.Diameters)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();

        return await _diameterService.ImportFileAsync(stream);
    }
}
