using System.ComponentModel;

namespace MXERP.Common.Responses;

/// <summary>
/// 接口状态码: 与 Java 侧 ApiStatusEnum 一一对应
/// <para>前端(alova)只读响应体里的 status 字段, 不看 HTTP 状态码, 所以业务失败也返回 HTTP 200。</para>
/// <para>中文名称走 Description 特性, 由 Snow.Core 的 <see cref="System.EnumExtensions.GetDescription{TEnum}"/> 读取。</para>
/// </summary>
public enum ApiStatus
{
    /// <summary>
    /// 令牌无效
    /// </summary>
    [Description("令牌无效")]
    TokenUnvalid = 1,

    /// <summary>
    /// 令牌过期
    /// </summary>
    [Description("令牌过期")]
    TokenExpired = 2,

    /// <summary>
    /// 应用程序错误(默认)
    /// </summary>
    [Description("应用程序错误")]
    AppError = 98,

    /// <summary>
    /// 系统异常
    /// </summary>
    [Description("系统异常")]
    Exception = 99,

    /// <summary>
    /// 应用程序错误提示(把具体信息直接展示给用户)
    /// </summary>
    [Description("应用程序错误提示")]
    AppShowTip = 100,

    /// <summary>
    /// 成功
    /// </summary>
    [Description("成功")]
    Success = 200,

    /// <summary>
    /// 没访问权限
    /// </summary>
    [Description("没访问权限")]
    Unauthorized = 401,

    /// <summary>
    /// 禁止访问
    /// </summary>
    [Description("403")]
    Forbidden = 403,
}
