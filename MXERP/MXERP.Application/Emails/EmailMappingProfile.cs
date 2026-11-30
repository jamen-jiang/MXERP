using Mapster;
using MXERP.Application.Emails.Queries;
using MXERP.Domain.Emails;
using Snow.ObjectMapping;

namespace MXERP.Application.Emails;

/// <summary>
/// 邮件聚合的映射配置: 对应 Java 侧 EmailQueryMapper.xml 里 resultMap 的 &lt;collection&gt;
/// <para>放在本程序集是为了被 <c>SnowObjectMappingModule</c> 扫到(它扫描的是模块的 AllAssemblies),
/// 不需要打生命周期注解。</para>
/// <para>Java 的附件子 mapper 是 <c>ORDER BY Id</c>, 且只取 EmailId 与 FileName 两列(不带 Data),
/// 所以这里既声明排序, 也把附件内容排除在投影之外。</para>
/// </summary>
public sealed class EmailMappingProfile : IRegister
{
    /// <summary>
    /// 声明映射
    /// </summary>
    /// <param name="config">映射配置对象</param>
    public void Register(TypeAdapterConfig config)
    {
        // 附件: 只暴露邮件Id与文件名, Data 列不进投影(Java 的 ResultMap 也只映射这两列)
        config.ForType<EmailAttachment, EmailAttachmentDto>();

        // 主表: Exception 字段在库里叫 ExceptionText, 需要显式对齐; 附件集合要显式带排序
        config.ForType<Email, EmailDto>()
            .Map(dest => dest.Exception, src => src.ExceptionText)
            .Map(
                dest => dest.EmailAttachments,
                src => src.EmailAttachments.OrderBy(attachment => attachment.Id));
    }
}
