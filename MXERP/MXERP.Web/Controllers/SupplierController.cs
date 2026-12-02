using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Suppliers.Commands;
using MXERP.Application.Suppliers.Queries;
using MXERP.Application.Suppliers.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 供应商管理: 路由与参数形状对齐 Java 侧 SupplierController(@RequestMapping("/Supplier"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/Supplier/{动作名}。</para>
/// <para>注意 Java 侧 Add 用 POST、Modify 用 PUT, 这里保持一致。</para>
/// <para>Java 侧 GetBasicSuppliers 挂 @Cacheable(SUPPLIERS), 四个写动作挂 @CacheEvict(SUPPLIERS), 这里同样处理。</para>
/// </summary>
[Tags("供应商管理")]
public sealed class SupplierController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly SupplierService _supplierService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="supplierService">供应商导入服务</param>
    public SupplierController(ICommandBus commandBus, IQueryBus queryBus, SupplierService supplierService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _supplierService = supplierService;
    }

    /// <summary>
    /// 下拉用的全量供应商
    /// </summary>
    /// <returns>供应商列表</returns>
    [EndpointSummary("查询供应商基础资料列表")]
    [Cacheable(CacheConst.Suppliers)]
    [HttpGet]
    public Task<List<SupplierDto>> GetBasicSuppliers()
    {
        return _queryBus.QueryAsync(new GetSuppliersQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize/code/name)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询供应商分页列表")]
    [Permission("System_Supplier_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<SupplierDto>> Query([FromQuery] GetPageSuppliersQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">供应商Id</param>
    /// <returns>供应商</returns>
    [EndpointSummary("按Id查询供应商详情")]
    [Permission("System_Supplier_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<SupplierDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetSupplierByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加供应商命令</param>
    /// <returns>新供应商Id</returns>
    [EndpointSummary("供应商添加")]
    [Permission("System_Supplier_Add")]
    [CacheEvict(CacheConst.Suppliers)]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddSupplierCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改供应商命令</param>
    /// <returns>被修改的供应商Id</returns>
    [EndpointSummary("供应商修改")]
    [Permission("System_Supplier_Modify")]
    [CacheEvict(CacheConst.Suppliers)]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifySupplierCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">供应商Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("供应商删除")]
    [Permission("System_Supplier_Remove")]
    [CacheEvict(CacheConst.Suppliers)]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的供应商");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSupplierCommand(id));
        }
    }

    /// <summary>
    /// 导出导入模板
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("供应商导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportSupplierImportTemplateQuery());

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="file">上传的文件</param>
    /// <returns>表示导入过程的任务</returns>
    [EndpointSummary("供应商导入")]
    [Permission("System_Supplier_Add", "System_Supplier_Modify")]
    [CacheEvict(CacheConst.Suppliers)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _supplierService.ImportFileAsync(stream);
    }
}
