using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Common.Excel;
using MXERP.Application.PackingSlips.Queries;
using MXERP.Application.PackingSlips.Services;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 装箱单控制器: 对应 Java PackingSlipController
/// </summary>
[Tags("装箱单管理")]
public sealed class PackingSlipController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly PackingSlipService _packingSlipService;

    /// <summary>
    /// 构造器
    /// </summary>
    public PackingSlipController(
        ICommandBus commandBus,
        IQueryBus queryBus,
        PackingSlipService packingSlipService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _packingSlipService = packingSlipService;
    }

    /// <summary>
    /// 分页查询装箱单
    /// </summary>
    [HttpGet]
    [Permission("System_PackingSlip_View")]
    [OperationLog(false)]
    public Task<PagedResultDto<PackingSlipDto>> Query([FromQuery] GetPagePackingSlipsQuery query, CancellationToken cancellationToken)
    {
        return _queryBus.QueryAsync(query, cancellationToken);
    }

    /// <summary>
    /// 按Id取装箱单
    /// </summary>
    [HttpGet]
    [Permission("System_PackingSlip_View")]
    [OperationLog(false)]
    public Task<PackingSlipDto> Detail([FromQuery] GetPackingSlipByIdQuery query, CancellationToken cancellationToken)
    {
        return _queryBus.QueryAsync(query, cancellationToken);
    }

    /// <summary>
    /// 按散镜订单号新增装箱单并返回镜袋贴纸
    /// </summary>
    [HttpPost]
    [Permission("System_PackingSlip_Add")]
    [OperationLog]
    public async Task<IActionResult> Add([FromQuery] string number, CancellationToken cancellationToken)
    {
        FileDto file = await _packingSlipService.AddAsync(number, cancellationToken);
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 按采集单号新增装箱单
    /// </summary>
    [HttpGet]
    [Permission("System_PackingSlip_Add")]
    [OperationLog]
    public async Task AddFromColNumber([FromQuery] string number, CancellationToken cancellationToken)
    {
        await _packingSlipService.AddFromColNumberAsync(number, cancellationToken);
    }

    /// <summary>
    /// 删除装箱单
    /// </summary>
    [HttpDelete]
    [Permission("System_PackingSlip_Remove")]
    [OperationLog]
    public async Task Remove([FromQuery] string number, CancellationToken cancellationToken)
    {
        await _commandBus.SendAsync(new Application.PackingSlips.Commands.RemovePackingSlipCommand(number), cancellationToken);
    }

    /// <summary>
    /// 导出装箱单导入模版
    /// </summary>
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate(CancellationToken cancellationToken)
    {
        FileDto file = await _queryBus.QueryAsync(new ExportPackingSlipImportTemplateQuery(), cancellationToken);
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入装箱单
    /// </summary>
    [HttpPost]
    [Permission("System_PackingSlip_Add")]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _packingSlipService.ImportFileAsync(stream, cancellationToken);
    }

    /// <summary>
    /// 导出镜袋贴纸
    /// </summary>
    [HttpPost]
    [OperationLog]
    public async Task<IActionResult> ExportBill([FromBody] ExportPackingSlipBillQuery query, CancellationToken cancellationToken)
    {
        FileDto file = await _queryBus.QueryAsync(query, cancellationToken);
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出盒子贴纸
    /// </summary>
    [HttpPost]
    [OperationLog]
    public async Task<IActionResult> ExportBoxBill([FromBody] ExportPackingSlipBoxBillQuery query, CancellationToken cancellationToken)
    {
        FileDto file = await _queryBus.QueryAsync(query, cancellationToken);
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导出包裹内容
    /// </summary>
    [HttpPost]
    [OperationLog]
    public async Task<IActionResult> ExportParcelContent([FromBody] ExportPackingSlipParcelContentQuery query, CancellationToken cancellationToken)
    {
        FileDto file = await _queryBus.QueryAsync(query, cancellationToken);
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 批量修改出货时间
    /// </summary>
    [HttpPut]
    [Permission("System_PackingSlip_Modify")]
    [OperationLog(false)]
    public async Task BatchModifyDeliveredOn([FromQuery] long[] ids, [FromQuery] DateTime deliveredOn, CancellationToken cancellationToken)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要修改的装箱单");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new Application.PackingSlips.Commands.ModifyPackingSlipDeliveredOnCommand(id, deliveredOn), cancellationToken);
        }
    }
}
