using Mapster;
using MXERP.Application.OperationLogs.Queries;
using Snow.ObjectMapping;

namespace MXERP.Application.OperationLogs;

/// <summary>
/// 操作日志查询映射: 把实体摊平成 <see cref="OperationLogDto"/>
/// <para>详情映射带 Request / Response / ErrorMessage / Exception 原值; 分页映射只算 Has* 标记, 不带大字段内容
/// (对应 Java 侧 <c>CASE WHEN ... IS NOT NULL AND LEN(...) &gt; 0 THEN 1 ELSE 0 END</c>)。</para>
/// </summary>
public sealed class OperationLogMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<OperationLogDetailShape, OperationLogDto>()
            .Map(dest => dest.Id, src => src.OperationLog.Id)
            .Map(dest => dest.TraceId, src => src.OperationLog.TraceId)
            .Map(dest => dest.UserId, src => src.OperationLog.UserId)
            .Map(dest => dest.UserName, src => src.OperationLog.UserName)
            .Map(dest => dest.StartedTime, src => src.OperationLog.StartedTime)
            .Map(dest => dest.EndedTime, src => src.OperationLog.EndedTime)
            .Map(dest => dest.ElapsedMilliseconds, src => src.OperationLog.ElapsedMilliseconds)
            .Map(dest => dest.ApiModule, src => src.OperationLog.ApiModule)
            .Map(dest => dest.ApiName, src => src.OperationLog.ApiName)
            .Map(dest => dest.ApiUrl, src => src.OperationLog.ApiUrl)
            .Map(dest => dest.ApiMethod, src => src.OperationLog.ApiMethod)
            .Map(dest => dest.Ip, src => src.OperationLog.Ip)
            .Map(dest => dest.City, src => src.OperationLog.City)
            .Map(dest => dest.UserAgent, src => src.OperationLog.UserAgent)
            .Map(dest => dest.Browser, src => src.OperationLog.Browser)
            .Map(dest => dest.Os, src => src.OperationLog.Os)
            .Map(dest => dest.Request, src => src.OperationLog.Request)
            .Map(dest => dest.HasRequest, src => src.OperationLog.Request != null && src.OperationLog.Request.Length > 0)
            .Map(dest => dest.Response, src => src.OperationLog.Response)
            .Map(dest => dest.HasResponse, src => src.OperationLog.Response != null && src.OperationLog.Response.Length > 0)
            .Map(dest => dest.IsSuccess, src => src.OperationLog.IsSuccess)
            .Map(dest => dest.ErrorMessage, src => src.OperationLog.ErrorMessage)
            .Map(dest => dest.HasErrorMessage, src => src.OperationLog.ErrorMessage != null && src.OperationLog.ErrorMessage.Length > 0)
            .Map(dest => dest.Exception, src => src.OperationLog.Exception)
            .Map(dest => dest.HasException, src => src.OperationLog.Exception != null && src.OperationLog.Exception.Length > 0);

        config.ForType<OperationLogPageShape, OperationLogDto>()
            .Map(dest => dest.Id, src => src.OperationLog.Id)
            .Map(dest => dest.TraceId, src => src.OperationLog.TraceId)
            .Map(dest => dest.UserId, src => src.OperationLog.UserId)
            .Map(dest => dest.UserName, src => src.OperationLog.UserName)
            .Map(dest => dest.StartedTime, src => src.OperationLog.StartedTime)
            .Map(dest => dest.EndedTime, src => src.OperationLog.EndedTime)
            .Map(dest => dest.ElapsedMilliseconds, src => src.OperationLog.ElapsedMilliseconds)
            .Map(dest => dest.ApiModule, src => src.OperationLog.ApiModule)
            .Map(dest => dest.ApiName, src => src.OperationLog.ApiName)
            .Map(dest => dest.ApiUrl, src => src.OperationLog.ApiUrl)
            .Map(dest => dest.ApiMethod, src => src.OperationLog.ApiMethod)
            .Map(dest => dest.Ip, src => src.OperationLog.Ip)
            .Map(dest => dest.City, src => src.OperationLog.City)
            .Map(dest => dest.UserAgent, src => src.OperationLog.UserAgent)
            .Map(dest => dest.Browser, src => src.OperationLog.Browser)
            .Map(dest => dest.Os, src => src.OperationLog.Os)
            .Map(dest => dest.HasRequest, src => src.OperationLog.Request != null && src.OperationLog.Request.Length > 0)
            .Map(dest => dest.HasResponse, src => src.OperationLog.Response != null && src.OperationLog.Response.Length > 0)
            .Map(dest => dest.IsSuccess, src => src.OperationLog.IsSuccess)
            .Map(dest => dest.HasErrorMessage, src => src.OperationLog.ErrorMessage != null && src.OperationLog.ErrorMessage.Length > 0)
            .Map(dest => dest.HasException, src => src.OperationLog.Exception != null && src.OperationLog.Exception.Length > 0);
    }
}

