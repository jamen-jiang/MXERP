using Mapster;
using MXERP.Application.CommandLogs.Queries;
using Snow.ObjectMapping;

namespace MXERP.Application.CommandLogs;

/// <summary>
/// 命令日志查询映射: 把「命令日志左连接操作日志」的中间形状摊平成 <see cref="CommandLogDto"/>
/// <para>详情映射带 Request/Response/ErrorMessage/Exception 原值; 分页映射只算 Has* 标记, 不带大字段内容
/// (对应 Java 侧 <c>CASE WHEN ... IS NOT NULL AND LEN(...) &gt; 0 THEN 1 ELSE 0 END</c>)。</para>
/// <para>操作日志缺失时接口模块/名称/地址为 null。</para>
/// </summary>
public sealed class CommandLogMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<CommandLogJoinShape, CommandLogDto>()
            .Map(dest => dest.Id, src => src.CommandLog.Id)
            .Map(dest => dest.TraceId, src => src.CommandLog.TraceId)
            .Map(dest => dest.UserId, src => src.CommandLog.UserId)
            .Map(dest => dest.UserName, src => src.CommandLog.UserName)
            .Map(dest => dest.StartedTime, src => src.CommandLog.StartedTime)
            .Map(dest => dest.EndedTime, src => src.CommandLog.EndedTime)
            .Map(dest => dest.ElapsedMilliseconds, src => src.CommandLog.ElapsedMilliseconds)
            .Map(dest => dest.ApiModule, src => src.OperationLog == null ? (string?)null : src.OperationLog.ApiModule)
            .Map(dest => dest.ApiName, src => src.OperationLog == null ? (string?)null : src.OperationLog.ApiName)
            .Map(dest => dest.ApiUrl, src => src.OperationLog == null ? (string?)null : src.OperationLog.ApiUrl)
            .Map(dest => dest.Name, src => src.CommandLog.Name)
            .Map(dest => dest.TypeName, src => src.CommandLog.TypeName)
            .Map(dest => dest.Request, src => src.CommandLog.Request)
            .Map(dest => dest.HasRequest, src => src.CommandLog.Request != null && src.CommandLog.Request.Length > 0)
            .Map(dest => dest.Response, src => src.CommandLog.Response)
            .Map(dest => dest.HasResponse, src => src.CommandLog.Response != null && src.CommandLog.Response.Length > 0)
            .Map(dest => dest.IsSuccess, src => src.CommandLog.IsSuccess)
            .Map(dest => dest.ErrorMessage, src => src.CommandLog.ErrorMessage)
            .Map(dest => dest.HasErrorMessage, src => src.CommandLog.ErrorMessage != null && src.CommandLog.ErrorMessage.Length > 0)
            .Map(dest => dest.Exception, src => src.CommandLog.Exception)
            .Map(dest => dest.HasException, src => src.CommandLog.Exception != null && src.CommandLog.Exception.Length > 0);

        config.ForType<CommandLogPageShape, CommandLogDto>()
            .Map(dest => dest.Id, src => src.CommandLog.Id)
            .Map(dest => dest.TraceId, src => src.CommandLog.TraceId)
            .Map(dest => dest.UserId, src => src.CommandLog.UserId)
            .Map(dest => dest.UserName, src => src.CommandLog.UserName)
            .Map(dest => dest.StartedTime, src => src.CommandLog.StartedTime)
            .Map(dest => dest.EndedTime, src => src.CommandLog.EndedTime)
            .Map(dest => dest.ElapsedMilliseconds, src => src.CommandLog.ElapsedMilliseconds)
            .Map(dest => dest.ApiModule, src => src.OperationLog == null ? (string?)null : src.OperationLog.ApiModule)
            .Map(dest => dest.ApiName, src => src.OperationLog == null ? (string?)null : src.OperationLog.ApiName)
            .Map(dest => dest.ApiUrl, src => src.OperationLog == null ? (string?)null : src.OperationLog.ApiUrl)
            .Map(dest => dest.Name, src => src.CommandLog.Name)
            .Map(dest => dest.TypeName, src => src.CommandLog.TypeName)
            .Map(dest => dest.HasRequest, src => src.CommandLog.Request != null && src.CommandLog.Request.Length > 0)
            .Map(dest => dest.HasResponse, src => src.CommandLog.Response != null && src.CommandLog.Response.Length > 0)
            .Map(dest => dest.IsSuccess, src => src.CommandLog.IsSuccess)
            .Map(dest => dest.HasErrorMessage, src => src.CommandLog.ErrorMessage != null && src.CommandLog.ErrorMessage.Length > 0)
            .Map(dest => dest.HasException, src => src.CommandLog.Exception != null && src.CommandLog.Exception.Length > 0);
    }
}
