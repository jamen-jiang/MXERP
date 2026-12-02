using MXERP.Application.TaxRates.Commands;
using MXERP.Application.TaxRates.Queries;
using MXERP.Application.TaxRates.Services;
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
/// 税率管理: 路由与参数形状对齐 Java 侧 TaxRateController(@RequestMapping("/TaxRate"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/TaxRate/{动作名}。</para>
/// </summary>
[Tags("税率管理")]
public sealed class TaxRateController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly TaxRateService _taxRateService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="taxRateService">税率导入服务</param>
    public TaxRateController(ICommandBus commandBus, IQueryBus queryBus, TaxRateService taxRateService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _taxRateService = taxRateService;
    }

    /// <summary>
    /// 下拉用的全量税率
    /// </summary>
    /// <returns>税率列表</returns>
    [EndpointSummary("查询税率基础资料列表")]
    [Cacheable(CacheConst.TaxRates)]
    [HttpGet]
    public Task<List<TaxRateDto>> GetBasicTaxRates()
    {
        return _queryBus.QueryAsync(new GetTaxRatesQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize/code/name)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询税率分页列表")]
    [Permission("System_TaxRate_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<TaxRateDto>> Query([FromQuery] GetPageTaxRatesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">税率Id</param>
    /// <returns>税率</returns>
    [EndpointSummary("按Id查询税率详情")]
    [Permission("System_TaxRate_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<TaxRateDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetTaxRateByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加税率命令</param>
    /// <returns>新税率Id</returns>
    [EndpointSummary("税率添加")]
    [Permission("System_TaxRate_Add")]
    [CacheEvict(CacheConst.TaxRates)]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddTaxRateCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改税率命令</param>
    /// <returns>被修改的税率Id</returns>
    [EndpointSummary("税率修改")]
    [Permission("System_TaxRate_Modify")]
    [CacheEvict(CacheConst.TaxRates)]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifyTaxRateCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">税率Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("税率删除")]
    [Permission("System_TaxRate_Remove")]
    [CacheEvict(CacheConst.TaxRates)]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的税率");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveTaxRateCommand(id));
        }
    }

    /// <summary>
    /// 导出导入模板
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("税率导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportTaxRateImportTemplateQuery());

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="file">上传的文件</param>
    /// <returns>每行的导入结果</returns>
    [EndpointSummary("税率导入")]
    [Permission("System_TaxRate_Add", "System_TaxRate_Modify")]
    [CacheEvict(CacheConst.TaxRates)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();

        return await _taxRateService.ImportFileAsync(stream);
    }
}
