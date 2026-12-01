namespace MXERP.Application.ExternalOrderLogs.Queries;

/// <summary>
/// 外部订单日志响应: 与 Java 侧 ExternalOrderLogResponse 字段一致
/// <para>Java 的这个类不继承 BaseResponse(没有审计字段), 所以这里也不继承 <c>AuditedEntityDto</c>, 只带主键。</para>
/// </summary>
public sealed class ExternalOrderLogDto
{
    /// <summary>
    /// 外部订单日志Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;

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
    /// 流水號HK(可空)
    /// </summary>
    public string? HKNumber { get; set; }

    /// <summary>
    /// 跟单条码(可空)
    /// </summary>
    public string? DocumentaryBarCode { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 客户PO号(可空)
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 公司订单编号(可空)
    /// </summary>
    public string? OrderRef { get; set; }

    /// <summary>
    /// 客户流水号(可空)
    /// </summary>
    public string? CustomerSerialNumber { get; set; }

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
    /// 客户端UserAgent(可空)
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
    /// 请求数据(可空)
    /// </summary>
    public string? Request { get; set; }

    /// <summary>
    /// 返回数据(可空)
    /// </summary>
    public string? Response { get; set; }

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
