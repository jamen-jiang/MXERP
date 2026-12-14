using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Common.Enums;
using Snow.AspNetCore.Security;

namespace MXERP.Web.Controllers;

/// <summary>
/// 枚举管理
/// </summary>
[Tags("枚举管理")]
public sealed class EnumController : ApiControllerBase
{
    private readonly EnumComboBoxProvider _enumComboBoxProvider;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="enumComboBoxProvider">枚举下拉框提供者</param>
    public EnumController(EnumComboBoxProvider enumComboBoxProvider)
    {
        _enumComboBoxProvider = enumComboBoxProvider;
    }

    /// <summary>
    /// 获取组合列表(可用于下拉框,复选框,单选框)
    /// </summary>
    /// <returns>下拉框列表</returns>
    [EndpointSummary("获取组合列表(可用于下拉框,复选框,单选框)")]
    [AllowAnonymous]
    [HttpGet]
    public List<ComboBoxDto> GetComboBoxs()
    {
        return _enumComboBoxProvider.GetComboBoxs();
    }
}
