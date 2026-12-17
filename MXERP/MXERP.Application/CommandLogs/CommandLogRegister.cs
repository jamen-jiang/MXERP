using Mapster;
using MXERP.Application.CommandLogs.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.CommandLogs;

/// <summary>
/// 命令日志查询映射: 把 <see cref="CommandLogSummary"/> 摊平成 <see cref="CommandLogDto"/>
/// <para>详情映射带 Request/Response/ErrorMessage/Exception 原值; 分页由查询服务基于 Fork 配置投影, 只算 Has* 标记。</para>
/// <para>操作日志缺失时接口模块/名称/地址为 null。</para>
/// </summary>
public sealed class CommandLogRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<CommandLogSummary, CommandLogDto>()
            .Map(dest => dest, src => src.CommandLog)
            .Map(
                dest => dest.ApiModule,
                src => src.OperationLog == null ? (string?)null : src.OperationLog.ApiModule
            )
            .Map(
                dest => dest.ApiName,
                src => src.OperationLog == null ? (string?)null : src.OperationLog.ApiName
            )
            .Map(
                dest => dest.ApiUrl,
                src => src.OperationLog == null ? (string?)null : src.OperationLog.ApiUrl
            )
            .Map(
                dest => dest.HasRequest,
                src => src.CommandLog.Request != null && src.CommandLog.Request.Length > 0
            )
            .Map(
                dest => dest.HasResponse,
                src => src.CommandLog.Response != null && src.CommandLog.Response.Length > 0
            )
            .Map(
                dest => dest.HasErrorMessage,
                src => src.CommandLog.ErrorMessage != null && src.CommandLog.ErrorMessage.Length > 0
            )
            .Map(
                dest => dest.HasException,
                src => src.CommandLog.Exception != null && src.CommandLog.Exception.Length > 0
            );
    }
}
