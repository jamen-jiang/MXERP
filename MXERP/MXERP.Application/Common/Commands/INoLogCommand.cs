namespace MXERP.Application.Common.Commands;

/// <summary>
/// 免命令日志标记(对应 Java 的 NoLogCommand)
/// <para>实现了该接口的命令不会被 <c>CommandLoggingBehavior</c> 记录:
/// 日志写入命令(操作日志/外部订单日志/命令日志/登录日志)与登录、登出命令, 避免自我记录与无限递归。</para>
/// </summary>
public interface INoLogCommand
{
}
