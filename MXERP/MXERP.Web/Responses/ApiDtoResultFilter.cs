using MXERP.Common.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MXERP.Web.Responses;

/// <summary>
/// 统一响应包装: 把控制器返回值包成 ApiDto 信封, HTTP 状态码保持 200
/// <para>对应 Java 侧 ResponseWrapperAdvice。注意不要实现 ISnowFilter —— 那样会被
/// DisableSnowFeaturesAttribute 一并摘掉, 而这里的信封是前端的硬契约。</para>
/// </summary>
public sealed class ApiDtoResultFilter : IAsyncResultFilter, IOrderedFilter
{
    /// <inheritdoc />
    public int Order => -3000;

    /// <inheritdoc />
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult objectResult && !ApiDto.IsApiDto(objectResult.Value))
        {
            if (objectResult.Value is IReadOnlyList<OperationResultDto> operationResults && operationResults.Count > 0)
            {
                context.Result = WrapOperationResults(operationResults);
            }
            else
            {
                object? value = objectResult.Value;

                // 必须新建 ObjectResult, 不能只改 Value:
                // ObjectResultExecutor 会用动作的声明返回类型(Task<PagedResultDto<T>> 之类)去填 DeclaredType,
                // 输出格式化器随后按声明类型强转 Value, 于是 ApiDto<object> 转 PagedResultDto<T> 抛 InvalidCastException。
                // 新建实例的 DeclaredType 是 null, 序列化按运行时类型走。
                context.Result = Wrap(value);
            }
        }
        else if (context.Result is EmptyResult or null)
        {
            // 动作返回 Task / void 时 Result 为空: Java 侧同样回一个 success 信封, 前端按 status 判断。
            // Snow 的 SnowNoContentActionFilter 会把它改成 204, 这里先给出 200 + 信封。
            context.Result = Wrap(null);
        }

        await next();
    }

    private static ObjectResult WrapOperationResults(IReadOnlyList<OperationResultDto> results)
    {
        return new ObjectResult(new ApiDto<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "成功",
            Results = results,
        })
        {
            StatusCode = StatusCodes.Status200OK,
        };
    }

    private static ObjectResult Wrap(object? value)
    {
        return new ObjectResult(value is null ? ApiDto.Success() : ApiDto.Success(value))
        {
            StatusCode = StatusCodes.Status200OK,
        };
    }
}
