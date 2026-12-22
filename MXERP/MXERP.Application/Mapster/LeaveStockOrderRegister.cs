using Mapster;
using MXERP.Application.LeaveStockOrders;
using MXERP.Application.LeaveStockOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.LeaveStockOrders;

namespace MXERP.Application.Mapster;

/// <summary>
/// 出库单映射配置
/// </summary>
/// <remarks>
/// 出库单主体、产品项、审计日志和产品列表由 <see cref="LeaveStockOrderSummary"/> 摊平;
/// 关联号(RelationNumber)由查询服务在内存中回填。
/// </remarks>
public sealed class LeaveStockOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<LeaveStockOrder, LeaveStockOrderDto>();

        config
            .ForType<LeaveStockOrderSummary, LeaveStockOrderDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.LeaveStockOrder)
            .Map(dest => dest.SkuInfos, src => src.LeaveStockOrderItemSummarys)
            .Map(
                dto => dto.RelationNumber,
                domain =>
                    string.Join(
                        ',',
                        domain
                            .LeaveStockOrderItemSummarys.SelectMany(s =>
                                s.LeaveStockOrderItem.LeaveStockOrderRelations
                            )
                            .Select(s => s.RelationNumber)
                            .Distinct()
                    )
            )
            .Map(
                dest => dest.AuditLogs,
                src => src.AuditLogs.OrderByDescending(x => x.CreationTime)
            );

        config
            .ForType<LeaveStockOrderItemSummary, LeaveStockOrderItemDto>()
            .Map(dest => dest, src => src.LeaveStockOrderItem);
    }
}
