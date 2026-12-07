using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MXERP.Common.Responses;
using Snow.AspNetCore.Api;
using Snow.Application.Dtos;

namespace MXERP.Web.Controllers;

/// <summary>
/// 控制器基类: 统一路由模板与授权兜底
/// <para>路由固定为 <c>/api/{控制器}/{动作}</c>, 动作名即方法名 —— 因此方法名不再带 Async 后缀,
/// 否则路由会变成 /api/Brand/QueryAsync。</para>
/// <para>类上挂 <c>[Authorize]</c>: 默认所有动作都要求已认证, 需要匿名访问的动作单独标 <c>[AllowAnonymous]</c>
/// (登录、刷新令牌、Ping 这类)。未认证时返回真正的 HTTP 401 空响应, 前端 alova 的 tokenRefresher 靠这个状态码触发刷新;</para>
/// <para>已认证但缺权限由 <c>[Permission]</c> 判定, 结果是 HTTP 200 + body.status=403 的统一信封。</para>
/// </summary>
[ApiController]
[Route("/api/[controller]/[action]")]
[Authorize]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>
    /// 将导入结果包装成 Snow 的 OperationResult，由 ApiResultFilter 统一写入响应 results。
    /// </summary>
    protected static OperationResult Operation(IReadOnlyList<OperationResultDto> results)
        => new(results);

    /// <summary>
    /// 将文件载体写成下载响应，文件名交由 FileContentResult 设置 Content-Disposition。
    /// </summary>
    protected FileContentResult Download(FileDto file)
        => File(file.Buffer, file.ContentType, file.FileName);
}
