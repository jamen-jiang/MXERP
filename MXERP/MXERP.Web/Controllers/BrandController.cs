using MXERP.Application.Brands.Commands;
using MXERP.Application.Brands.Queries;
using MXERP.Application.Brands.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Extensions;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 品牌管理: 路由与参数形状对齐 Java 侧 BrandController(@RequestMapping("/Brand"))
/// <para>路由由 <see cref="ApiControllerBase"/> 提供, 拼成 /api/Brand/{动作名}。</para>
/// </summary>
[Tags("品牌管理")]
public sealed class BrandController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly BrandService _brandService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="brandService">品牌导入服务</param>
    public BrandController(ICommandBus commandBus, IQueryBus queryBus, BrandService brandService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _brandService = brandService;
    }

    /// <summary>
    /// 下拉用的全量品牌
    /// </summary>
    /// <returns>品牌列表</returns>
    [EndpointSummary("查询品牌基础资料列表")]
    [Cacheable(CacheConst.Brands)]
    [HttpGet]
    public Task<List<BrandDto>> GetBasicBrands()
    {
        return _queryBus.QueryAsync(new GetBrandsQuery());
    }

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件(从查询串绑定 pageIndex/pageSize/code/name)</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询品牌分页列表")]
    [Permission("System_Brand_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<BrandDto>> Query([FromQuery] GetPageBrandsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 详情
    /// </summary>
    /// <param name="id">品牌Id</param>
    /// <returns>品牌</returns>
    [EndpointSummary("按Id查询品牌详情")]
    [Permission("System_Brand_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<BrandDto> Detail([FromQuery] long id)
    {
        return _queryBus.QueryAsync(new GetBrandByIdQuery(id));
    }

    /// <summary>
    /// 新增
    /// </summary>
    /// <param name="command">添加品牌命令</param>
    /// <returns>新品牌Id</returns>
    [EndpointSummary("品牌添加")]
    [Permission("System_Brand_Add")]
    [CacheEvict(CacheConst.Brands)]
    [HttpPost]
    [OperationLog]
    public Task<long> Add([FromBody] AddBrandCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="command">修改品牌命令</param>
    /// <returns>被修改的品牌Id</returns>
    [EndpointSummary("品牌修改")]
    [Permission("System_Brand_Modify")]
    [CacheEvict(CacheConst.Brands)]
    [HttpPut]
    [OperationLog]
    public Task<long> Modify([FromBody] ModifyBrandCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 删除: 前端以 ids 查询串传, 支持一次多个
    /// </summary>
    /// <param name="ids">品牌Id集合</param>
    /// <returns>表示删除过程的任务</returns>
    [EndpointSummary("品牌删除")]
    [Permission("System_Brand_Remove")]
    [CacheEvict(CacheConst.Brands)]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的品牌");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveBrandCommand(id));
        }
    }

    /// <summary>
    /// 导出导入模板
    /// </summary>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("品牌导入模版导出")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportBrandImportTemplateQuery());

        Response.Headers.ContentDisposition = file.ContentDisposition;

        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="file">上传的文件</param>
    /// <returns>表示导入过程的任务</returns>
    [EndpointSummary("品牌导入")]
    [Permission("System_Brand_Add", "System_Brand_Modify")]
    [CacheEvict(CacheConst.Brands)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _brandService.ImportFileAsync(stream);
    }
}
