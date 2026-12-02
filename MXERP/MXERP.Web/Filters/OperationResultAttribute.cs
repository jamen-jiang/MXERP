using System;

namespace MXERP.Web.Filters;

/// <summary>
/// 操作结果标记: 挂在不需要成功返回值的写操作上。
/// <para>成功时按普通 ApiDto 成功信封返回; 异常时由 ApiDtoExceptionMiddleware
/// 根据该标记把错误明细放进信封的 results 里。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class OperationResultAttribute : Attribute
{
}
