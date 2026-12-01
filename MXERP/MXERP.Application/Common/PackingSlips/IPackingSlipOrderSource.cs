using MXERP.Application.PackingSlips.Commands;

namespace MXERP.Application.Common.PackingSlips;

/// <summary>
/// 装箱单原始单数据源
/// </summary>
/// <remarks>
/// <para>对应 Java 侧的 JpdbGateway.getAs501Order 与 Mddb65102Gateway.getYjjdk。</para>
/// <para>.NET 侧尚未接入这两个外部系统, 这里先抽象成端口: 取不到数据时返回 null,
/// 调用方按 Java 的 "原始单数据为空!" / "装箱单订单号X已存在!" 分支处理;
/// 后续接入真实客户端只需替换实现, 上层流程无需改动。</para>
/// </remarks>
public interface IPackingSlipOrderSource
{
    /// <summary>
    /// 按采集单号取客户单号(对应 Java mddb65102Client.getYjjdk)
    /// </summary>
    /// <param name="colNumber">采集单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客户单号, 取不到返回 null</returns>
    Task<string?> GetCustomerOrderNumberByColNumberAsync(string colNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按客户单号取原始单数据(对应 Java jpdbGateway.getAs501Order)
    /// </summary>
    /// <param name="orderNumber">客户单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>原始单映射出的装箱单数据, 取不到返回 null</returns>
    Task<PackingSlipPayload?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default);
}
