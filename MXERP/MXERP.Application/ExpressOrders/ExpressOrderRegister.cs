using Mapster;
using MXERP.Application.ExpressOrders.Queries;
using MXERP.Domain.ExpressOrders;
using Snow.ObjectMapping;

namespace MXERP.Application.ExpressOrders;

/// <summary>
/// 快递单查询映射: 详情与按单号查询带出快递单项。
/// <para>子项按 Id 排序; ProjectToType 不会自动补 ORDER BY。</para>
/// </summary>
public sealed class ExpressOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<ExpressOrder, ExpressOrderDto>()
            .Map(dest => dest.ExpressOrderItems, src => src.ExpressOrderItems.OrderBy(x => x.Id));
    }
}
