using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SalesSkus.Commands;
using MXERP.Application.SalesSkus.Queries;
using MXERP.Application.SalesSkus.Services;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 销售SKU管理
/// </summary>
[Tags("销售SKU管理")]
public sealed class SalesSkuController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly SalesSkuService _salesSkuService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="salesSkuService">销售SKU服务</param>
    public SalesSkuController(ICommandBus commandBus, IQueryBus queryBus, SalesSkuService salesSkuService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _salesSkuService = salesSkuService;
    }

    /// <summary>
    /// 获取销售SKU列表基础数据
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("获取销售SKU列表基础数据")]
    [HttpGet]
    public Task<PagedResultDto<SalesSkuDto>> GetBasicSalesSkus([FromQuery] GetPageSalesSkusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取销售SKU分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("获取销售SKU分页列表")]
    [Permission("System_SalesSku_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<SalesSkuDto>> Query([FromQuery] GetPageSalesSkusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询销售SKU详情
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>销售SKU</returns>
    [EndpointSummary("按Id查询销售SKU详情")]
    [Permission("System_SalesSku_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<SalesSkuDto> Detail([FromQuery] GetSalesSkuByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 销售SKU新增
    /// </summary>
    /// <param name="command">新增命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("销售SKU新增")]
    [Permission("System_SalesSku_Add")]
    [HttpPost]
    [OperationLog]
    public Task Add([FromBody] AddSalesSkuCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 销售SKU修改
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <returns>任务</returns>
    [EndpointSummary("销售SKU修改")]
    [Permission("System_SalesSku_Modify")]
    [HttpPut]
    [OperationLog]
    public Task Modify([FromBody] ModifySalesSkuCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 销售SKU删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <returns>任务</returns>
    [EndpointSummary("销售SKU删除")]
    [Permission("System_SalesSku_Remove")]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids is null || ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的销售SKU");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSalesSkuCommand(id));
        }
    }

    /// <summary>
    /// 销售SKU导入模版导出
    /// </summary>
    /// <param name="query">导出条件</param>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("销售SKU导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate([FromQuery] ExportSalesSkuImportTemplateQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 销售SKU导入
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="file">Excel 文件</param>
    /// <returns>任务</returns>
    [EndpointSummary("销售SKU导入")]
    [Permission("System_SalesSku_Add", "System_SalesSku_Modify")]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] string? productType, [FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _salesSkuService.ImportFileAsync(productType ?? string.Empty, stream);
    }
}
