using MXERP.Application.Warehouses.Commands;
using MXERP.Application.Warehouses.Queries;
using MXERP.Application.Warehouses.Services;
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
/// 仓库接口(对应 Java WarehouseController)
/// </summary>
[Tags("仓库管理")]
public sealed class WarehouseController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly WarehouseService _warehouseService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="warehouseService">仓库服务</param>
    public WarehouseController(ICommandBus commandBus, IQueryBus queryBus, WarehouseService warehouseService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _warehouseService = warehouseService;
    }

    /// <summary>
    /// 查询仓库基础资料列表(下拉框用, 带缓存)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>仓库列表</returns>
    [EndpointSummary("查询仓库基础资料列表")]
    [Cacheable(CacheConst.Warehouses)]
    [HttpGet]
    public Task<List<WarehouseDto>> GetBasicWarehouses([FromQuery] GetWarehousesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询仓库分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询仓库分页列表")]
    [Permission("System_Warehouse_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<WarehouseDto>> Query([FromQuery] GetPageWarehousesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询仓库详情
    /// </summary>
    /// <param name="id">仓库Id</param>
    /// <returns>仓库</returns>
    [EndpointSummary("按Id查询仓库详情")]
    [Permission("System_Warehouse_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<WarehouseDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetWarehouseByIdQuery(id));
    }

    /// <summary>
    /// 仓库添加
    /// </summary>
    /// <param name="command">添加仓库命令</param>
    /// <returns>新仓库Id</returns>
    [EndpointSummary("仓库添加")]
    [Permission("System_Warehouse_Add")]
    [CacheEvict(CacheConst.Warehouses)]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddWarehouseCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 仓库修改
    /// </summary>
    /// <param name="command">修改仓库命令</param>
    [EndpointSummary("仓库修改")]
    [Permission("System_Warehouse_Modify")]
    [CacheEvict(CacheConst.Warehouses)]
    [HttpPut]
    [OperationLog]
    public Task Modify([FromBody] ModifyWarehouseCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 标记默认仓库
    /// </summary>
    /// <param name="command">标记默认仓库命令(Java 侧是 @ParameterObject, 即查询串)</param>
    [EndpointSummary("标记默认仓库")]
    [Permission("System_Warehouse_SetDefault")]
    [CacheEvict(CacheConst.Warehouses)]
    [HttpPut]
    [OperationLog]
    public Task MarkDefault([FromQuery] MarkDefaultWarehouseCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 仓库删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("仓库删除")]
    [Permission("System_Warehouse_Remove")]
    [CacheEvict(CacheConst.Warehouses)]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的仓库");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveWarehouseCommand(id));
        }
    }

    /// <summary>
    /// 仓库导入模版导出
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("仓库导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportWarehouseImportTemplateQuery());
        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 仓库导入
    /// </summary>
    /// <param name="file">Excel 文件</param>
    [EndpointSummary("仓库导入")]
    [Permission("System_Warehouse_Add", "System_Warehouse_Modify")]
    [CacheEvict(CacheConst.Warehouses)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _warehouseService.ImportFileAsync(stream);
    }
}
