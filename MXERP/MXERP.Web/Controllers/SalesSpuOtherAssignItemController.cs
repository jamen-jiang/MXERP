using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SalesSpuOtherAssignItems.Commands;
using MXERP.Application.SalesSpuOtherAssignItems.Queries;
using MXERP.Application.SalesSpuOtherAssignItems.Services;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 销售产品其他分配项管理
/// </summary>
[Tags("销售产品其他分配项管理")]
public sealed class SalesSpuOtherAssignItemController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly SalesSpuOtherAssignItemService _salesSpuOtherAssignItemService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="salesSpuOtherAssignItemService">销售产品其他分配项服务</param>
    public SalesSpuOtherAssignItemController(ICommandBus commandBus, IQueryBus queryBus, SalesSpuOtherAssignItemService salesSpuOtherAssignItemService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _salesSpuOtherAssignItemService = salesSpuOtherAssignItemService;
    }

    /// <summary>
    /// 获取销售产品其他分配项分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页响应</returns>
    [EndpointSummary("销售产品其他分配项分页列表")]
    [Permission("System_SalesSpuOtherAssignItem_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<SalesSpuOtherAssignItemDto>> Query([FromQuery] GetPageSalesSpuOtherAssignItemsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 获取id的销售产品其他分配项详情
    /// </summary>
    /// <param name="query">按Id查询</param>
    /// <returns>销售产品其他分配项响应</returns>
    [EndpointSummary("获取销售产品其他分配项详情")]
    [Permission("System_SalesSpuOtherAssignItem_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<SalesSpuOtherAssignItemDto> Detail([FromQuery] GetSalesSpuOtherAssignItemByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 销售产品其他分配项添加
    /// </summary>
    /// <param name="command">添加销售产品其他分配项命令</param>
    /// <returns>新分配项Id</returns>
    [EndpointSummary("销售产品其他分配项添加")]
    [Permission("System_SalesSpuOtherAssignItem_Add")]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddSalesSpuOtherAssignItemCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 销售产品其他分配项修改
    /// </summary>
    /// <param name="command">修改销售产品其他分配项命令</param>
    /// <returns>分配项Id</returns>
    [EndpointSummary("销售产品其他分配项修改")]
    [Permission("System_SalesSpuOtherAssignItem_Modify")]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifySalesSpuOtherAssignItemCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 销售产品其他分配项删除
    /// </summary>
    /// <param name="ids">销售产品其他分配项Id列表</param>
    [EndpointSummary("销售产品其他分配项删除")]
    [Permission("System_SalesSpuOtherAssignItem_Remove")]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的销售产品其他分配项");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSalesSpuOtherAssignItemCommand(id));
        }
    }

    /// <summary>
    /// 销售产品其他分配项导入模版导出
    /// </summary>
    /// <returns>模板文件响应</returns>
    [EndpointSummary("销售产品其他分配项导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportSalesSpuOtherAssignItemImportTemplateQuery());
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 销售产品其他分配项导入
    /// </summary>
    /// <param name="file">Excel 文件</param>
    [EndpointSummary("销售产品其他分配项导入")]
    [Permission("System_SalesSpuOtherAssignItem_Add", "System_SalesSpuOtherAssignItem_Modify")]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _salesSpuOtherAssignItemService.ImportFileAsync(stream);
    }
}
