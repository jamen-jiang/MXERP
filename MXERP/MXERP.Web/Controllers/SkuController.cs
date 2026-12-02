using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Skus.Commands;
using MXERP.Application.Skus.Queries;
using MXERP.Application.Skus.Services;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// SKU管理
/// </summary>
[Tags("SKU管理")]
public sealed class SkuController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly SkuService _skuService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="skuService">SKU服务</param>
    public SkuController(ICommandBus commandBus, IQueryBus queryBus, SkuService skuService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _skuService = skuService;
    }

    /// <summary>
    /// 获取SKU列表基础数据
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("获取SKU列表基础数据")]
    [HttpGet]
    public Task<PagedResultDto<SkuDto>> GetBasicSkus([FromQuery] GetPageSkusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取SKU分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("获取SKU分页列表")]
    [Permission("System_Sku_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<SkuDto>> Query([FromQuery] GetPageSkusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询SKU详情
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>SKU</returns>
    [EndpointSummary("按Id查询SKU详情")]
    [Permission("System_Sku_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<SkuDto> Detail([FromQuery] GetSkuByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// SKU新增
    /// </summary>
    /// <param name="command">新增命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("SKU新增")]
    [Permission("System_Sku_Add")]
    [HttpPost]
    [OperationLog]
    public Task Add([FromBody] AddSkuCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// SKU修改
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("SKU修改")]
    [Permission("System_Sku_Modify")]
    [HttpPut]
    [OperationLog]
    public Task Modify([FromBody] ModifySkuCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// SKU启用
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("SKU启用")]
    [Permission("System_Sku_Modify")]
    [HttpPut]
    [OperationLog]
    public async Task Enable([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids is null || ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要启用的Sku");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new EnableSkuCommand(id));
        }
    }

    /// <summary>
    /// SKU禁用
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("SKU禁用")]
    [Permission("System_Sku_Modify")]
    [HttpPut]
    [OperationLog]
    public async Task Disable([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids is null || ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要禁用的Sku");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new DisableSkuCommand(id));
        }
    }

    /// <summary>
    /// SKU删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("SKU删除")]
    [Permission("System_Sku_Remove")]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids is null || ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的Sku");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSkuCommand(id));
        }
    }

    /// <summary>
    /// SKU导入模版导出
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("SKU导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate([FromQuery] ExportSkuImportTemplateQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// SKU导入
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="file">Excel 文件</param>
    /// <returns>任务</returns>
    [EndpointSummary("SKU导入")]
    [Permission("System_Sku_Add", "System_Sku_Modify")]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] string? productType, [FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _skuService.ImportFileAsync(productType, stream);
    }
}
