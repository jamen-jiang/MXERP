using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Queries;
using MXERP.Web.Filters;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 枚举管理
/// </summary>
[Tags("枚举管理")]
public sealed class EnumController : ApiControllerBase
{
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryBus">查询总线</param>
    public EnumController(IQueryBus queryBus)
    {
        _queryBus = queryBus;
    }

    /// <summary>
    /// 获取组合列表(可用于下拉框,复选框,单选框)
    /// </summary>
    /// <returns>下拉框列表</returns>
    [EndpointSummary("获取组合列表(可用于下拉框,复选框,单选框)")]
    [AllowAnonymous]
    [HttpGet]
    public Task<List<ComboBoxDto>> GetComboBoxs()
    {
        return _queryBus.QueryAsync(new GetComboBoxsQuery());
    }
}
