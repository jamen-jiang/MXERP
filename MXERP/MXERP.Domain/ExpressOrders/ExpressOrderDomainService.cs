using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.ExpressOrders;

/// <summary>
/// 快递单领域服务, 负责跨聚合编排和项同步
/// </summary>
[ScopedService]
public class ExpressOrderDomainService
{
    private readonly ExpressOrderFactory _expressOrderFactory;
    private readonly IExpressOrderRepository _expressOrderRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="expressOrderFactory">快递单工厂</param>
    /// <param name="expressOrderRepository">快递单仓储</param>
    public ExpressOrderDomainService(ExpressOrderFactory expressOrderFactory, IExpressOrderRepository expressOrderRepository)
    {
        _expressOrderFactory = expressOrderFactory;
        _expressOrderRepository = expressOrderRepository;
    }

    /// <summary>
    /// 修改快递单（按Id查询后修改）
    /// </summary>
    /// <param name="id">快递单Id</param>
    /// <param name="customerCode">客户代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>快递单</returns>
    public async Task<ExpressOrder> ModifyAsync(long id, string customerCode, CancellationToken cancellationToken = default)
    {
        ExpressOrder? expressOrder = await _expressOrderRepository.FindAsync(id, cancellationToken);
        if (expressOrder is null)
        {
            throw new UserFriendlyException("快递单不存在!");
        }

        Modify(expressOrder, customerCode);
        return expressOrder;
    }

    /// <summary>
    /// 修改快递单（使用已有聚合）
    /// </summary>
    /// <param name="expressOrder">快递单</param>
    /// <param name="customerCode">客户代码</param>
    public void Modify(ExpressOrder expressOrder, string customerCode)
    {
        expressOrder.Modify(customerCode);
    }

    /// <summary>
    /// 导入生成: 快递单存在则修改, 不存在则创建
    /// </summary>
    /// <param name="number">快递单号</param>
    /// <param name="customerCode">客户代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>快递单</returns>
    public async Task<ExpressOrder> ImportGenerateAsync(string number, string customerCode, CancellationToken cancellationToken = default)
    {
        ExpressOrder? expressOrder = await _expressOrderRepository.GetByNumberAsync(number, cancellationToken);
        if (expressOrder is null)
        {
            return await _expressOrderFactory.CreateAsync(number, customerCode, cancellationToken);
        }

        Modify(expressOrder, customerCode);
        return expressOrder;
    }
}
