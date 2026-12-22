using Mapster;
using MXERP.Application.InventoryOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.InventoryOrders;

using MXERP.Application.InventoryOrders;

namespace MXERP.Application.Mapster;

/// <summary>
/// 盘点单映射配置
/// </summary>
/// <remarks>
/// 盘点单主体、盘点单项、审计日志和产品列表(SkuItems)由 <see cref="InventoryOrderSummary"/> 摊平;
/// 产品项由 <see cref="InventoryOrderItemSummary"/> 摊平产品/供应商/仓库字段。
/// </remarks>
public sealed class InventoryOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<InventoryOrder, InventoryOrderDto>();

        config
            .ForType<InventoryOrderSummary, InventoryOrderDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.InventoryOrder)
            .Map(
                dest => dest.SkuInfos,
                src => src.InventoryOrderItemSummarys.OrderBy(x => x.InventoryOrderItem.Id)
            )
            .Map(
                dest => dest.AuditLogs,
                src => src.AuditLogs.OrderByDescending(x => x.CreationTime)
            );

        config
            .ForType<InventoryOrderItemSummary, InventoryOrderItemDto>()
            .Map(dest => dest, src => src.InventoryOrderItem);
    }
}
