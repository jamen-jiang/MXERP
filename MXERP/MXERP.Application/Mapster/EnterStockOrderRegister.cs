using Mapster;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.EnterStockOrders;

using MXERP.Application.EnterStockOrders;

namespace MXERP.Application.Mapster;

/// <summary>
/// 入库单映射配置
/// </summary>
/// <remarks>
/// 入库单主体、产品项、审计日志和产品列表由 <see cref="EnterStockOrderSummary"/> 摊平;
/// 关联号(RelationNumber)由查询服务在内存中回填。
/// </remarks>
public sealed class EnterStockOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<EnterStockOrder, EnterStockOrderDto>();

        config
            .ForType<EnterStockOrderSummary, EnterStockOrderDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.EnterStockOrder)
            .Map(dest => dest.SkuInfos, src => src.EnterStockOrderItemSummarys)
            .Map(
                dto => dto.RelationNumber,
                domain =>
                    string.Join(
                        ',',
                        domain
                            .EnterStockOrderItemSummarys.SelectMany(s =>
                                s.EnterStockOrderItem.EnterStockOrderRelations
                            )
                            .Select(s => s.RelationNumber)
                            .Distinct()
                    )
            )
            .Map(dest => dest.AuditLogs, src => src.AuditLogs);

        config
            .ForType<EnterStockOrderItemSummary, EnterStockOrderItemDto>()
            .Map(dest => dest, src => src.EnterStockOrderItem);
    }
}
