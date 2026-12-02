using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Basics.Queries;
using MXERP.Application.Common.Contracts;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 基础接口
/// </summary>
/// <remarks>
/// 对应 Java 侧 BasicController: Excel 与镜种范围相关接口, Java 侧四个动作都没有权限注解。
/// </remarks>
[Tags("基础接口")]
public sealed class BasicController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public BasicController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 取 Sku 度数区间
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>Sku 区间列表</returns>
    [EndpointSummary("取Sku度数区间")]
    [HttpGet]
    public Task<List<SkuRangeDto>> GetSkus([FromQuery] GetSkusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// Excel 转 SKU 明细
    /// </summary>
    /// <param name="file">上传的 Excel</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU 明细列表</returns>
    /// <remarks>
    /// Java 侧是 multipart 表单字段, 这里同样从表单读取销售产品Id与产品Id。
    /// </remarks>
    [EndpointSummary("Excel转SKU明细")]
    [HttpPost]
    public async Task<List<SkuInfoDto>> GetSkuInfos(
        [FromForm] IFormFile? file,
        [FromForm] long? salesSpuId,
        [FromForm] long? spuId,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不允许为空!");
        }

        await using Stream stream = file.OpenReadStream();

        return await _queryBus.QueryAsync(
            new GetSkuInfosQuery { SalesSpuId = salesSpuId, SpuId = spuId, File = stream },
            cancellationToken);
    }

    /// <summary>
    /// 导出范围 Excel
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出范围Excel")]
    [HttpPost]
    public async Task<IActionResult> ExportRangeExcel([FromBody] ExportRangeExcelQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出范围模版
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>文件</returns>
    [EndpointSummary("导出范围模版")]
    [HttpPost]
    public async Task<IActionResult> ExportRangeTemplate([FromBody] ExportRangeTemplateQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }
}
