using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Common.Contracts;
using MXERP.Application.SalesSpus.Commands;
using MXERP.Application.SalesSpus.Queries;
using MXERP.Application.SalesSpus.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 销售产品管理: 对应 Java SalesSpuController
/// <para>导入销售产品按 (客户代码, 销售产品代码) 分组, 组内多行作为分配项; 价格导入逐行修改。</para>
/// </summary>
[Tags("销售产品管理")]
public sealed class SalesSpuController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly SalesSpuService _salesSpuService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="salesSpuService">销售产品导入服务</param>
    public SalesSpuController(ICommandBus commandBus, IQueryBus queryBus, SalesSpuService salesSpuService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _salesSpuService = salesSpuService;
    }

    /// <summary>
    /// 获取销售产品下拉框项(code 去重)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>下拉框项列表</returns>
    [HttpGet]
    [Cacheable(CacheConst.SalesSpus)]
    public Task<List<ComboBoxItemDto>> GetBasicSalesSpuComboBoxItems(CancellationToken cancellationToken = default)
    {
        return _queryBus.QueryAsync(new GetSalesSpuComboBoxItemsQuery(), cancellationToken);
    }

    /// <summary>
    /// 获取销售产品列表(下拉框用)
    /// </summary>
    /// <param name="query">列表查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品列表</returns>
    [HttpGet]
    public Task<List<SalesSpuDto>> GetBasicSalesSpus([FromQuery] GetSalesSpusQuery query, CancellationToken cancellationToken = default)
    {
        return _queryBus.QueryAsync(query, cancellationToken);
    }

    /// <summary>
    /// 分页获取销售产品
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    [HttpGet]
    [Permission("System_SalesSpu_View")]
    [OperationLog(false)]
    public Task<PagedResultDto<SalesSpuDto>> Query([FromQuery] GetPageSalesSpusQuery query, CancellationToken cancellationToken = default)
    {
        return _queryBus.QueryAsync(query, cancellationToken);
    }

    /// <summary>
    /// 按Id获取销售产品
    /// </summary>
    /// <param name="query">按Id查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品详情</returns>
    [HttpGet]
    [OperationLog(false)]
    public Task<SalesSpuDto> Detail([FromQuery] GetSalesSpuByIdQuery query, CancellationToken cancellationToken = default)
    {
        return _queryBus.QueryAsync(query, cancellationToken);
    }

    /// <summary>
    /// 新增销售产品
    /// </summary>
    /// <param name="command">新增命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpPost]
    [Permission("System_SalesSpu_Add")]
    [CacheEvict(CacheConst.SalesSpus)]
    [OperationLog]
    public async Task Add([FromBody] AddSalesSpuCommand command, CancellationToken cancellationToken = default)
    {
        await _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// 修改销售产品
    /// </summary>
    /// <param name="command">修改命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpPut]
    [Permission("System_SalesSpu_Modify")]
    [CacheEvict(CacheConst.SalesSpus)]
    [OperationLog]
    public async Task Modify([FromBody] ModifySalesSpuCommand command, CancellationToken cancellationToken = default)
    {
        await _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// 删除销售产品
    /// </summary>
    /// <param name="ids">销售产品Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpDelete]
    [Permission("System_SalesSpu_Remove")]
    [CacheEvict(CacheConst.SalesSpus)]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids, CancellationToken cancellationToken = default)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的销售产品");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSalesSpuCommand(id), cancellationToken);
        }
    }

    /// <summary>
    /// 导出销售产品具体信息(按分配项展开)
    /// </summary>
    /// <param name="query">导出查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Excel 文件</returns>
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportSalesSpuSpecificInfos([FromBody] ExportSalesSpuSpecificInfosQuery query, CancellationToken cancellationToken = default)
    {
        FileDto file = await _queryBus.QueryAsync(query, cancellationToken);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出销售产品导入模板
    /// </summary>
    /// <param name="query">模板查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Excel 文件</returns>
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate([FromQuery] ExportSalesSpuImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        FileDto file = await _queryBus.QueryAsync(query, cancellationToken);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出销售产品价格导入模板
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Excel 文件</returns>
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportSalesSpuPriceTemplate(CancellationToken cancellationToken = default)
    {
        FileDto file = await _queryBus.QueryAsync(new ExportSalesSpuPriceImportTemplateQuery(), cancellationToken);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入销售产品
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="file">Excel 文件</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpPost]
    [Permission("System_SalesSpu_Add", "System_SalesSpu_Modify")]
    [CacheEvict(CacheConst.SalesSpus)]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] string? productType, [FromForm] IFormFile? file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _salesSpuService.ImportFileAsync(productType ?? string.Empty, stream, cancellationToken);
    }

    /// <summary>
    /// 导入销售产品价格
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="file">Excel 文件</param>
    /// <param name="cancellationToken">取消令牌</param>
    [HttpPost]
    [Permission("System_SalesSpu_SalesSpuPriceImport")]
    [CacheEvict(CacheConst.SalesSpus)]
    [OperationLog]
    public async Task<List<OperationResultDto>> ImportSalesSpuPrice([FromForm] string? productType, [FromForm] IFormFile? file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _salesSpuService.ImportSalesSpuPriceAsync(productType ?? string.Empty, stream, cancellationToken);
    }
}
