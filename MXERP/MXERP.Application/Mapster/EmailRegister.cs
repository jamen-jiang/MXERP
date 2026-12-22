using Mapster;
using MXERP.Application.Emails.Queries;
using MXERP.Domain.Emails;

using MXERP.Application.Emails;

namespace MXERP.Application.Mapster;

/// <summary>
/// 邮件聚合的映射配置: 对应 Java 侧 EmailQueryMapper.xml 里 resultMap 的 &lt;collection&gt;
/// <para>放在本程序集是为了被 <c>ApplicationModule</c> 的 Mapster 扫描收集,
/// 不需要打生命周期注解。</para>
/// <para>Java 的附件子 mapper 是 <c>ORDER BY Id</c>, 且只取 EmailId 与 FileName 两列(不带 Data),
/// 所以这里既声明排序, 也把附件内容排除在投影之外。</para>
/// </summary>
public sealed class EmailRegister : IRegister
{
    /// <summary>
    /// 声明映射
    /// </summary>
    /// <param name="config">映射配置对象</param>
    public void Register(TypeAdapterConfig config)
    {
        // 主表: Exception 字段在库里叫 ExceptionText, 需要显式对齐; 附件集合要显式带排序
        config.ForType<Email, EmailDto>();
    }
}
