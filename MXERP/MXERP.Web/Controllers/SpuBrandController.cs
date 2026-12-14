using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SpuBrands.Commands;
using MXERP.Application.SpuBrands.Queries;
using MXERP.Application.SpuBrands.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using Snow.AspNetCore.Security;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;
using Snow.AspNetCore.Caching;

namespace MXERP.Web.Controllers;

/// <summary>
/// 产品品牌管理
/// </summary>
[Tags("产品品牌管理")]
public sealed class SpuBrandController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly SpuBrandService _spuBrandService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="spuBrandService">产品品牌服务</param>
    public SpuBrandController(ICommandBus commandBus, IQueryBus queryBus, SpuBrandService spuBrandService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _spuBrandService = spuBrandService;
    }

    /// <summary>
    /// 查询产品品牌基础资料列表
    /// </summary>
    /// <returns>产品品牌响应列表</returns>
    [EndpointSummary("查询产品品牌基础资料列表")]
    [Cacheable(CacheConst.SpuBrands)]
    [HttpGet]
    public Task<List<SpuBrandDto>> GetBasicSpuBrands()
    {
        return _queryBus.QueryAsync(new GetSpuBrandsQuery());
    }

    /// <summary>
    /// 查询产品品牌分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页响应</returns>
    [EndpointSummary("查询产品品牌分页列表")]
    [Permission("System_SpuBrand_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<PagedResultDto<SpuBrandDto>> Query([FromQuery] GetPageSpuBrandsQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询产品品牌详情
    /// </summary>
    /// <param name="query">按Id查询产品品牌</param>
    /// <returns>产品品牌响应</returns>
    [EndpointSummary("按Id查询产品品牌详情")]
    [Permission("System_SpuBrand_View")]
    [OperationLog(false)]
    [HttpGet]
    public Task<SpuBrandDto> Detail([FromQuery] GetSpuBrandByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 产品品牌添加
    /// </summary>
    /// <param name="command">添加产品品牌命令</param>
    [EndpointSummary("产品品牌添加")]
    [Permission("System_SpuBrand_Add")]
    [CacheEvict(CacheConst.SpuBrands)]
    [OperationLog]
    [HttpPost]
    public async Task Add([FromBody] AddSpuBrandCommand command)
    {
        await _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 产品品牌修改
    /// </summary>
    /// <param name="command">修改产品品牌命令</param>
    [EndpointSummary("产品品牌修改")]
    [Permission("System_SpuBrand_Modify")]
    [CacheEvict(CacheConst.SpuBrands)]
    [OperationLog]
    [HttpPut]
    public async Task Modify([FromBody] ModifySpuBrandCommand command)
    {
        await _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 产品品牌删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("产品品牌删除")]
    [Permission("System_SpuBrand_Remove")]
    [CacheEvict(CacheConst.SpuBrands)]
    [OperationLog]
    [HttpDelete]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的产品品牌");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveSpuBrandCommand(id));
        }
    }

    /// <summary>
    /// 产品品牌导入模版导出
    /// </summary>
    /// <returns>文件</returns>
    [EndpointSummary("产品品牌导入模版导出")]
    [OperationLog(false)]
    [HttpPost]
    public async Task<IActionResult> ExportTemplate()
    {
        FileDto file = await _queryBus.QueryAsync(new ExportSpuBrandImportTemplateQuery());
        return Download(file);
    }

    /// <summary>
    /// 产品品牌导入
    /// </summary>
    /// <param name="file">文件</param>
    [EndpointSummary("产品品牌导入")]
    [Permission("System_SpuBrand_Add", "System_SpuBrand_Modify")]
    [CacheEvict(CacheConst.SpuBrands)]
    [OperationLog]
    [HttpPost]
    public async Task<List<OperationResultDto>> Import([FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _spuBrandService.ImportFileAsync(stream);
    }
}
