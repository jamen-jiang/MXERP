using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.EndProductCodeConfigs.Commands;
using MXERP.Application.EndProductCodeConfigs.Queries;
using MXERP.Application.EndProductCodeConfigs.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 成品代码配置管理: 路由与参数形状对齐 Java 侧 EndProductCodeConfigController(@RequestMapping("/EndProductCodeConfig"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/EndProductCodeConfig/{动作名}。</para>
/// <para>注意 Java 侧 Remove 用 @ParameterObject 从查询串绑定命令对象, 这里同样用 [FromQuery] 绑定 <see cref="RemoveEndProductCodeConfigCommand"/>。</para>
/// </summary>
[Tags("成品代码配置管理")]
public sealed class EndProductCodeConfigController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly EndProductCodeConfigService _endProductCodeConfigService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="endProductCodeConfigService">成品代码配置导入服务</param>
    public EndProductCodeConfigController(ICommandBus commandBus, IQueryBus queryBus, EndProductCodeConfigService endProductCodeConfigService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _endProductCodeConfigService = endProductCodeConfigService;
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize/category/spuId/degreesType)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询成品代码配置分页列表")]
    [Permission("System_EndProductCodeConfig_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<EndProductCodeConfigDto>> Query([FromQuery] GetPageEndProductCodeConfigsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">配置Id</param>
    /// <returns>配置</returns>
    [EndpointSummary("按Id查询成品代码配置详情")]
    [Permission("System_EndProductCodeConfig_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<EndProductCodeConfigDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetEndProductCodeConfigByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加成品代码配置命令</param>
    /// <returns>新配置Id</returns>
    [EndpointSummary("成品代码配置添加")]
    [Permission("System_EndProductCodeConfig_Add")]
    [CacheEvict(CacheConst.EndProductCodeConfigs)]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddEndProductCodeConfigCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改成品代码配置命令</param>
    /// <returns>被修改的配置Id</returns>
    [EndpointSummary("成品代码配置修改")]
    [Permission("System_EndProductCodeConfig_Modify")]
    [CacheEvict(CacheConst.EndProductCodeConfigs)]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifyEndProductCodeConfigCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: Java 侧是 @ParameterObject 从查询串绑定单个命令对象
    /// </summary>
    /// <param name="command">删除命令(查询串 id)</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("成品代码配置删除")]
    [Permission("System_EndProductCodeConfig_Remove")]
    [CacheEvict(CacheConst.EndProductCodeConfigs)]
    [HttpDelete]
    [OperationLog]
    public Task Remove([FromQuery] RemoveEndProductCodeConfigCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 导出导入模板
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("成品代码配置导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportEndProductCodeConfigImportTemplateQuery());

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="file">上传的文件</param>
    /// <returns>表示导入过程的任务</returns>
    [EndpointSummary("成品代码配置导入")]
    [Permission("System_EndProductCodeConfig_Add", "System_EndProductCodeConfig_Modify")]
    [CacheEvict(CacheConst.EndProductCodeConfigs)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _endProductCodeConfigService.ImportFileAsync(stream);
    }
}
