using MXERP.Application.Companies.Commands;
using MXERP.Application.Companies.Queries;
using MXERP.Application.Companies.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 公司管理: 路由与参数形状对齐 Java 侧 CompanyController(@RequestMapping("/Company"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/Company/{动作名}。</para>
/// </summary>
[Tags("公司管理")]
public sealed class CompanyController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly CompanyService _companyService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="companyService">公司导入服务</param>
    public CompanyController(ICommandBus commandBus, IQueryBus queryBus, CompanyService companyService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _companyService = companyService;
    }

    /// <summary>
    /// 下拉用的全量公司
    /// </summary>
    /// <returns>公司列表</returns>
    [EndpointSummary("查询公司基础资料列表")]
    [Cacheable(CacheConst.Companies)]
    [HttpGet]
    public Task<List<CompanyDto>> GetBasicCompanies()
    {
        return _queryBus.QueryAsync(new GetCompaniesQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize/code/name)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询公司分页列表")]
    [Permission("System_Company_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<CompanyDto>> Query([FromQuery] GetPageCompaniesQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">公司Id</param>
    /// <returns>公司</returns>
    [EndpointSummary("按Id查询公司详情")]
    [Permission("System_Company_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<CompanyDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetCompanyByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加公司命令</param>
    /// <returns>新公司Id</returns>
    [EndpointSummary("公司添加")]
    [Permission("System_Company_Add")]
    [CacheEvict(CacheConst.Companies)]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddCompanyCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改公司命令</param>
    /// <returns>被修改的公司Id</returns>
    [EndpointSummary("公司修改")]
    [Permission("System_Company_Modify")]
    [CacheEvict(CacheConst.Companies)]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifyCompanyCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">公司Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("公司删除")]
    [Permission("System_Company_Remove")]
    [CacheEvict(CacheConst.Companies)]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的公司");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveCompanyCommand(id));
        }
    }

    /// <summary>
    /// 导出导入模板
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("公司导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportCompanyImportTemplateQuery());

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="file">上传的文件</param>
    /// <returns>表示导入过程的任务</returns>
    [EndpointSummary("公司导入")]
    [Permission("System_Company_Add", "System_Company_Modify")]
    [CacheEvict(CacheConst.Companies)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _companyService.ImportFileAsync(stream);
    }
}
