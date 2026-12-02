using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Stores.Commands;
using MXERP.Application.Stores.Queries;
using MXERP.Application.Stores.Services;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 门店管理: 路由与参数形状对齐 Java 侧 StoreController(@RequestMapping("/Store"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/Store/{动作名}。</para>
/// <para>注意 Java 侧 Add/Modify 用的是 PUT(不是 POST), 这里保持一致。</para>
/// <para>Java 的 StoreController 上没有缓存注解, 所以这里也不挂 Cacheable/CacheEvict。</para>
/// </summary>
[Tags("门店管理")]
public sealed class StoreController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly StoreService _storeService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="storeService">门店导入服务</param>
    public StoreController(ICommandBus commandBus, IQueryBus queryBus, StoreService storeService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _storeService = storeService;
    }

    /// <summary>
    /// 下拉用的门店列表
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 code/uniqueValues)</param>
    /// <returns>门店列表</returns>
    [EndpointSummary("查询门店基础资料列表")]
    [HttpGet]
    public Task<List<StoreDto>> GetBasicStores([FromQuery] GetStoresQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize/companyId/code/name)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询门店分页列表")]
    [Permission("System_Store_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<StoreDto>> Query([FromQuery] GetPageStoresQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">门店Id</param>
    /// <returns>门店</returns>
    [EndpointSummary("按Id查询门店详情")]
    [Permission("System_Store_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<StoreDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetStoreByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加门店命令</param>
    /// <returns>新门店Id</returns>
    [EndpointSummary("门店添加")]
    [Permission("System_Store_Add")]
    [HttpPut]
    [OperationLog]
    public Task<long> Add([FromBody] AddStoreCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改门店命令</param>
    /// <returns>被修改的门店Id</returns>
    [EndpointSummary("门店修改")]
    [Permission("System_Store_Modify")]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifyStoreCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">门店Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("门店删除")]
    [Permission("System_Store_Remove")]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的门店");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveStoreCommand(id));
        }
    }

    /// <summary>
    /// 导出导入模板
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("门店导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportStoreImportTemplateQuery());

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="file">上传的文件</param>
    /// <returns>表示导入过程的任务</returns>
    [EndpointSummary("门店导入")]
    [Permission("System_Store_Add", "System_Store_Modify")]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _storeService.ImportFileAsync(stream);
    }
}
