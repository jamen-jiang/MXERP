using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace MXERP.Loggings;

/// <summary>
/// 请求日志使用的 HTTP 上下文扩展
/// </summary>
internal static class HttpContextExtensions
{
    private static readonly JsonSerializerOptions ParameterSerializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>
    /// 读取请求体原始字符串(启用缓冲, 读取后重置位置, 不影响后续模型绑定)
    /// </summary>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <returns>请求体文本</returns>
    public static async Task<string> ReadRequestBodyStringAsync(this HttpContext httpContext)
    {
        HttpRequest request = httpContext.Request;

        // 启用缓冲, 确保流支持 Seek 和多次读取
        request.EnableBuffering();

        // 安全重置到开头(防止流已被部分读取)
        if (request.Body.CanSeek && request.Body.Position != 0)
        {
            request.Body.Position = 0;
        }

        // 读取全部内容(leaveOpen: true 保证不会关闭底层流)
        using var reader = new StreamReader(request.Body, leaveOpen: true);
        string body = await reader.ReadToEndAsync();

        // 读取完成后重置位置, 供后续模型绑定或其他组件使用
        if (request.Body.CanSeek)
        {
            request.Body.Position = 0;
        }

        return body;
    }

    /// <summary>
    /// 获取请求参数的字符串表示(用于日志记录)
    /// </summary>
    /// <remarks>
    /// 按优先级依次尝试:
    /// 1. 查询字符串(QueryString) → 返回 JSON 键值对
    /// 2. 表单数据(Form, 含文件) → 返回包含字段和文件名的 JSON
    /// 3. 请求体(Body) → 直接返回原始内容(通常为 JSON)
    /// </remarks>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <returns>请求参数文本</returns>
    public static async Task<string> GetRequestParametersStringAsync(this HttpContext httpContext)
    {
        List<string> parts = [];

        // ----- 1. 查询字符串 -----
        if (!string.IsNullOrWhiteSpace(httpContext.Request.QueryString.Value))
        {
            foreach (KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues> kv in httpContext.Request.Query)
            {
                string key = JsonSerializer.Serialize(kv.Key, ParameterSerializerOptions);
                string value = JsonSerializer.Serialize(kv.Value.ToArray(), ParameterSerializerOptions);
                parts.Add($"{key}:{value}");
            }

            return "{" + string.Join(",", parts) + "}";
        }

        // ----- 2. 表单数据(含文件) -----
        if (httpContext.Request.HasFormContentType)
        {
            // 2.1 普通表单字段
            foreach (KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues> kv in httpContext.Request.Form)
            {
                string key = JsonSerializer.Serialize(kv.Key, ParameterSerializerOptions);
                string value = JsonSerializer.Serialize(kv.Value.ToArray(), ParameterSerializerOptions);
                parts.Add($"{key}:{value}");
            }

            // 2.2 上传的文件(只取文件名)
            if (httpContext.Request.Form.Files.Count > 0)
            {
                List<string> fileParts = [];
                foreach (IFormFile file in httpContext.Request.Form.Files)
                {
                    fileParts.Add(JsonSerializer.Serialize(new { name = file.FileName }, ParameterSerializerOptions));
                }

                parts.Add($"\"files\":[{string.Join(",", fileParts)}]");
            }

            return "{" + string.Join(",", parts) + "}";
        }

        // ----- 3. 请求体(Body) -----
        string body = await httpContext.ReadRequestBodyStringAsync();
        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(body);
                body = JsonSerializer.Serialize(document.RootElement, ParameterSerializerOptions);
            }
            catch
            {
                // 不是合法 JSON 时原样返回(可能是纯文本等)
            }
        }

        return body;
    }

    /// <summary>
    /// 获取客户端IP
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public static string GetClientIp(this HttpContext context)
    {
        if (context == null)
            return "";
        var result = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(result))
        {
            result = context.Connection.RemoteIpAddress?.ToString();
        }
        if (string.IsNullOrEmpty(result) || result.Contains("::1"))
            result = "127.0.0.1";

        result = result.Replace("::ffff:", "127.0.0.1");

        //Ip规则校验
        var regResult = Regex.IsMatch(
            result,
            @"^((2[0-4]\d|25[0-5]|[01]?\d\d?)\.){3}(2[0-4]\d|25[0-5]|[01]?\d\d?)$"
        );

        result = regResult ? result : "127.0.0.1";
        return result;
    }

    /// <summary>
    /// 获取浏览器标识
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public static string? GetUserAgent(this HttpContext context)
    {
        return context.Request.Headers.UserAgent;
    }
}
