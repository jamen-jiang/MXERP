namespace MXERP.Application.OperationLogs.Queries;

/// <summary>
/// 操作日志响应: 与 Java 侧 OperationLogResponse 字段一致
/// <para>Java 的这个类不继承 BaseResponse(没有审计字段), 所以这里也不继承 <c>AuditedEntityDto</c>, 只带主键。</para>
/// <para>Request / Response / ErrorMessage / Exception 是大字段: 列表查询不返回内容, 只返回对应的 Has* 标记; 详情查询才带原值。</para>
/// </summary>
public sealed class OperationLogDto
{
    /// <summary>
    /// 操作日志Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// TraceId
    /// </summary>
    public string TraceId { get; set; } = string.Empty;

    /// <summary>
    /// 用户Id(可空)
    /// </summary>
    public long? UserId { get; set; }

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
    /// 接口模块
    /// </summary>
    public string ApiModule { get; set; } = string.Empty;

    /// <summary>
    /// 接口名称
    /// </summary>
    public string ApiName { get; set; } = string.Empty;

    /// <summary>
    /// 接口地址
    /// </summary>
    public string ApiUrl { get; set; } = string.Empty;

    /// <summary>
    /// 接口提交方法
    /// </summary>
    public string ApiMethod { get; set; } = string.Empty;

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
    /// 请求数据(可空; 列表查询为 null)
    /// </summary>
    public string? Request { get; set; }

    /// <summary>
    /// 是否有请求数据
    /// </summary>
    public bool HasRequest { get; set; }

    /// <summary>
    /// 返回数据(可空; 列表查询为 null)
    /// </summary>
    public string? Response { get; set; }

    /// <summary>
    /// 是否有返回数据
    /// </summary>
    public bool HasResponse { get; set; }

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// 错误信息(可空; 列表查询为 null)
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 是否有错误信息
    /// </summary>
    public bool HasErrorMessage { get; set; }

    /// <summary>
    /// 异常信息(可空; 列表查询为 null)
    /// </summary>
    public string? Exception { get; set; }

    /// <summary>
    /// 是否有异常信息
    /// </summary>
    public bool HasException { get; set; }
}

