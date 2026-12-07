using Snow.Messaging;
using Snow.Uow;

namespace MXERP.Application.Common.Behaviors;

/// <summary>
/// 工作单元管道行为: 命令自动开启事务帧(对应 Java 的事务包裹)。
/// <para>只包命令: <see cref="ICommand"/>(无返回) 与 <see cref="ICommand{TResponse}"/> 是兄弟接口, 两个都要判; 查询 <see cref="IQuery{TResponse}"/> 直接透传。</para>
/// <para>已有事务帧则直接加入, 不嵌套新事务; 没有则 Begin → 执行 → Commit, 异常 Rollback, 最后 Dispose。</para>
/// <para>分布式锁账本挂在工作单元的 OnCompleted 上, 提交后统一释放。</para>
/// </summary>
/// <typeparam name="TRequest">请求类型</typeparam>
/// <typeparam name="TResponse">返回值类型</typeparam>
public sealed class UnitOfWorkBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    /// <summary>
    /// 工作单元管理器(单例)
    /// </summary>
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="unitOfWorkManager">工作单元管理器</param>
    public UnitOfWorkBehavior(IUnitOfWorkManager unitOfWorkManager)
    {
        _unitOfWorkManager = unitOfWorkManager;
    }

    /// <summary>
    /// 执行管道: 只包命令, 查询透传
    /// </summary>
    /// <param name="request">请求</param>
    /// <param name="next">下一个处理器</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>响应</returns>
    public async Task<TResponse> HandleAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // 只包命令: ICommand(无返回) 与 ICommand<TResponse> 是兄弟接口, 两个都要判; 查询直接透传
        if (request is not ICommand && request is not ICommand<TResponse>)
        {
            return await next(cancellationToken);
        }

        // 已有事务帧就加入, 不嵌套新事务(嵌套命令/事件处理器同帧)
        if (_unitOfWorkManager.Current is { IsDisposed: false })
        {
            return await next(cancellationToken);
        }

        IUnitOfWork unitOfWork = await _unitOfWorkManager.BeginAsync(cancellationToken);
        try
        {
            TResponse response = await next(cancellationToken);
            await unitOfWork.CommitAsync();
            return response;
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
        finally
        {
            await unitOfWork.DisposeAsync();
        }
    }
}

