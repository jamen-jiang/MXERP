namespace MXERP.Application.SignInLogs.Queries;

/// <summary>
/// 登录日志响应: 与 Java 侧 SignInLogResponse 字段一致
/// <para>Java 的这个类不继承 BaseResponse(没有审计字段), 所以这里也不继承 <c>AuditedEntityDto</c>, 只带主键。</para>
/// <para>实体上的 Token / RefreshToken / OldRefreshToken 不在响应里, 也不参与映射。</para>
/// </summary>
public sealed class SignInLogDto
{
    /// <summary>
    /// 登录日志Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 登录类型
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 用户Id(可空)
    /// </summary>
    public long? UserId { get; set; }

    /// <summary>
    /// 登录账号(可空)
    /// </summary>
    public string? UserCode { get; set; }

    /// <summary>
    /// 用户名称(可空)
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime StartedTime { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime EndedTime { get; set; }

    /// <summary>
    /// 耗时(毫秒)
    /// </summary>
    public long ElapsedMilliseconds { get; set; }

    /// <summary>
    /// IP地址(可空)
    /// </summary>
    public string? Ip { get; set; }

    /// <summary>
    /// 客户端地点(可空)
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// 客户端 UserAgent(可空)
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 浏览器(可空)
    /// </summary>
    public string? Browser { get; set; }

    /// <summary>
    /// 操作系统(可空)
    /// </summary>
    public string? Os { get; set; }

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// 错误信息(可空)
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 异常信息(可空)
    /// </summary>
    public string? Exception { get; set; }
}

