using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Spus.Commands;
using MXERP.Application.Spus.Queries;
using MXERP.Application.Spus.Services;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 产品管理
/// </summary>
[Tags("产品管理")]
public sealed class SpuController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly SpuService _spuService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="spuService">产品服务</param>
    public SpuController(ICommandBus commandBus, IQueryBus queryBus, SpuService spuService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _spuService = spuService;
    }

    /// <summary>
    /// 获取产品列表基础数据
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>产品列表</returns>
    [EndpointSummary("获取产品列表基础数据")]
    [HttpGet]
    public Task<List<SpuDto>> GetBasicSpus([FromQuery] GetSpusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 分页获取产品列表
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("分页获取产品列表")]
    [Permission("System_Spu_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<SpuDto>> Query([FromQuery] GetPageSpusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取产品详情
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>产品详情</returns>
    [EndpointSummary("获取产品详情")]
    [Permission("System_Spu_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<SpuDto> Detail([FromQuery] GetSpuByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 新增产品
    /// </summary>
    /// <param name="command">新增命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("新增产品")]
    [Permission("System_Spu_Add")]
    [HttpPost]
    [OperationLog]
    public Task Add([FromBody] AddSpuCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改产品
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("修改产品")]
    [Permission("System_Spu_Modify")]
    [HttpPut]
    [OperationLog]
    public Task Modify([FromBody] ModifySpuCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 启用产品
    /// </summary>
    /// <param name="ids">产品Id集合</param>
    /// <returns>任务</returns>
    [EndpointSummary("启用产品")]
    [Permission("System_Spu_Modify")]
    [HttpPut]
    [OperationLog]
    public async Task Enable([FromQuery(Name = "ids")] long[]? ids)
    {
        if (ids is null || ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要启用的产品");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new EnableSpuCommand(id));
        }
    }

    /// <summary>
    /// 停用产品
    /// </summary>
    /// <param name="ids">产品Id集合</param>
    /// <returns>任务</returns>
    [EndpointSummary("停用产品")]
    [Permission("System_Spu_Modify")]
    [HttpPut]
    [OperationLog]
    public async Task Disable([FromQuery(Name = "ids")] long[]? ids)
    {
        if (ids is null || ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要停用的产品");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new DisableSpuCommand(id));
        }
    }

    /// <summary>
    /// 删除产品
    /// </summary>
    /// <param name="ids">产品Id集合</param>
    /// <returns>任务</returns>
    [EndpointSummary("删除产品")]
    [Permission("System_Spu_Remove")]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[]? ids)
    {
        if (ids is null || ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的产品");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSpuCommand(id));
        }
    }

    /// <summary>
    /// 导出产品导入模板
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("导出产品导入模板")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate([FromQuery] ExportSpuImportTemplateQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入产品
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="file">Excel 文件</param>
    /// <returns>任务</returns>
    [EndpointSummary("导入产品")]
    [Permission("System_Spu_Add", "System_Spu_Modify")]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] string? productType, [FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _spuService.ImportFileAsync(productType ?? string.Empty, stream);
    }
}
