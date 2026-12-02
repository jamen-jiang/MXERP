using MXERP.Application.Currencies.Commands;
using MXERP.Application.Currencies.Queries;
using MXERP.Application.Currencies.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 币种管理: 路由与参数形状对齐 Java 侧 CurrencyController(@RequestMapping("/Currency"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/Currency/{动作名}。</para>
/// </summary>
[Tags("币种管理")]
public sealed class CurrencyController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly CurrencyService _currencyService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="currencyService">币种导入服务</param>
    public CurrencyController(ICommandBus commandBus, IQueryBus queryBus, CurrencyService currencyService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _currencyService = currencyService;
    }

    /// <summary>
    /// 下拉用的全量币种
    /// </summary>
    /// <returns>币种列表</returns>
    [EndpointSummary("查询币种基础资料列表")]
    [Cacheable(CacheConst.Currencies)]
    [HttpGet]
    public Task<List<CurrencyDto>> GetBasicCurrencies()
    {
        return _queryBus.QueryAsync(new GetCurrenciesQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize/code/name)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询币种分页列表")]
    [Permission("System_Currency_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<CurrencyDto>> Query([FromQuery] GetPageCurrenciesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">币种Id</param>
    /// <returns>币种</returns>
    [EndpointSummary("按Id查询币种详情")]
    [Permission("System_Currency_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<CurrencyDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetCurrencyByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加币种命令</param>
    /// <returns>新币种Id</returns>
    [EndpointSummary("币种添加")]
    [Permission("System_Currency_Add")]
    [CacheEvict(CacheConst.Currencies)]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddCurrencyCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改币种命令</param>
    /// <returns>被修改的币种Id</returns>
    [EndpointSummary("币种修改")]
    [Permission("System_Currency_Modify")]
    [CacheEvict(CacheConst.Currencies)]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifyCurrencyCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">币种Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("币种删除")]
    [Permission("System_Currency_Remove")]
    [CacheEvict(CacheConst.Currencies)]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的币种");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveCurrencyCommand(id));
        }
    }

    /// <summary>
    /// 导出导入模板
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("币种导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportCurrencyImportTemplateQuery());

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="file">上传的文件</param>
    /// <returns>表示导入过程的任务</returns>
    [EndpointSummary("币种导入")]
    [Permission("System_Currency_Add", "System_Currency_Modify")]
    [CacheEvict(CacheConst.Currencies)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _currencyService.ImportFileAsync(stream);
    }
}
