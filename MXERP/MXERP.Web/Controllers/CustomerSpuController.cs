using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.CustomersSpus.Commands;
using MXERP.Application.CustomersSpus.Queries;
using MXERP.Application.CustomersSpus.Services;
using MXERP.Common.Consts;
using MXERP.Common.Responses;
using MXERP.Web.Filters;
using Snow.Application.Dtos;
using Snow.Messaging;
using MXERP.Web.Loggings;
using Snow.Exceptions;

namespace MXERP.Web.Controllers;

/// <summary>
/// 客人产品接口(对应 Java CustomerSpuController)
/// </summary>
[Tags("客人产品管理")]
public sealed class CustomerSpuController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;
    private readonly CustomerSpuService _customerSpuService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    /// <param name="customerSpuService">客人产品导入编排服务</param>
    public CustomerSpuController(ICommandBus commandBus, IQueryBus queryBus, CustomerSpuService customerSpuService)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
        _customerSpuService = customerSpuService;
    }

    /// <summary>
    /// 查询客人产品基础资料列表(下拉框用, 带缓存)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>客人产品列表</returns>
    [EndpointSummary("查询客人产品基础资料列表")]
    [Cacheable(CacheConst.CustomerSpus)]
    [HttpGet]
    public Task<List<CustomerSpuDto>> GetBasicCustomerSpus([FromQuery] GetCustomerSpusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 查询客人产品分页列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <returns>分页结果</returns>
    [EndpointSummary("查询客人产品分页列表")]
    [Permission("System_CustomerSpu_View")]
    [HttpGet]
    [OperationLog(false)]
    public Task<PagedResultDto<CustomerSpuDto>> Query([FromQuery] GetPageCustomerSpusQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按Id查询客人产品详情
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <returns>客人产品</returns>
    [EndpointSummary("按Id查询客人产品详情")]
    [HttpGet]
    [OperationLog(false)]
    public Task<CustomerSpuDto> Detail([FromQuery] GetCustomerSpuByIdQuery query)
    {
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 客人产品添加
    /// </summary>
    /// <param name="command">添加客人产品命令</param>
    [EndpointSummary("客人产品添加")]
    [Permission("System_CustomerSpu_Add")]
    [CacheEvict(CacheConst.CustomerSpus)]
    [HttpPost]
    [OperationLog]
    public Task Add([FromBody] AddCustomerSpuCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 客人产品修改
    /// </summary>
    /// <param name="command">修改客人产品命令</param>
    [EndpointSummary("客人产品修改")]
    [Permission("System_CustomerSpu_Modify")]
    [CacheEvict(CacheConst.CustomerSpus)]
    [HttpPut]
    [OperationLog]
    public Task Modify([FromBody] ModifyCustomerSpuCommand command)
    {
        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 客人产品删除
    /// </summary>
    /// <param name="ids">Id列表</param>
    [EndpointSummary("客人产品删除")]
    [Permission("System_CustomerSpu_Remove")]
    [CacheEvict(CacheConst.CustomerSpus)]
    [HttpDelete]
    [OperationLog]
    public async Task Remove([FromQuery(Name = "ids")] long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new UserFriendlyException("请选择要删除的客人产品");
        }

        foreach (long id in ids)
        {
            await _commandBus.SendAsync(new RemoveCustomerSpuCommand(id));
        }
    }

    /// <summary>
    /// 导出客人产品导入模板
    /// </summary>
    /// <param name="query">导出查询</param>
    /// <returns>Excel 文件</returns>
    [EndpointSummary("导出客人产品导入模板")]
    [HttpPost]
    [OperationLog(false)]
    public async Task<IActionResult> ExportTemplate([FromQuery] ExportCustomerSpuImportTemplateQuery query)
    {
        FileDto file = await _queryBus.QueryAsync(query);
        Response.Headers.ContentDisposition = file.ContentDisposition;
        return File(file.Buffer, file.ContentType);
    }

    /// <summary>
    /// 导入客人产品
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="file">Excel 文件</param>
    [EndpointSummary("导入客人产品")]
    [Permission("System_CustomerSpu_Add", "System_CustomerSpu_Modify")]
    [CacheEvict(CacheConst.CustomerSpus)]
    [HttpPost]
    [OperationLog]
    public async Task<List<OperationResultDto>> Import([FromForm] string? productType, [FromForm] IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        await using Stream stream = file.OpenReadStream();
        return await _customerSpuService.ImportFileAsync(productType ?? string.Empty, stream);
    }
}
