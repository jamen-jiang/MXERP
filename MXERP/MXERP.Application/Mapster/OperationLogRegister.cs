using Mapster;
using MXERP.Application.OperationLogs.Queries;
using MXERP.Domain.OperationLogs;

using MXERP.Application.OperationLogs;

namespace MXERP.Application.Mapster;

/// <summary>
/// 操作日志查询映射: 把实体摊平成 <see cref="OperationLogDto"/>
/// <para>详情映射带 Request / Response / ErrorMessage / Exception 原值; 分页映射只算 Has* 标记, 不带大字段内容
/// (对应 Java 侧 <c>CASE WHEN ... IS NOT NULL AND LEN(...) &gt; 0 THEN 1 ELSE 0 END</c>)。</para>
/// </summary>
public sealed class OperationLogRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<OperationLog, OperationLogDto>()
            .Map(dto => dto.HasRequest, domain => !string.IsNullOrWhiteSpace(domain.Request))
            .Map(dto => dto.HasResponse, domain => !string.IsNullOrWhiteSpace(domain.Response))
            .Map(
                dto => dto.HasErrorMessage,
                domain => !string.IsNullOrWhiteSpace(domain.ErrorMessage)
            )
            .Map(dto => dto.HasException, domain => !string.IsNullOrWhiteSpace(domain.Exception));
    }
}
