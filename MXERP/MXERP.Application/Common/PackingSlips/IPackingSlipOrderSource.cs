using MXERP.Application.PackingSlips.Commands;

namespace MXERP.Application.Common.PackingSlips;

/// <summary>
/// 装箱单原始单数据源
/// </summary>
/// <remarks>
/// <para>对应 Java 侧的 JpdbGateway.getAs501Order 与 Mddb65102Gateway.getYjjdk / getYjjdkFromCustomerOrderNumber。</para>
/// <para>取不到数据时返回 null, 调用方按 Java 的 "原始单数据为空!" / "装箱单订单号X已存在!" 分支处理;
/// 对方返回失败状态时由实现抛 UserFriendlyException(带对方的 message), 与 Java 一致。</para>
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
    /// 按客户单号取采集单号(对应 Java mddb65102Client.getYjjdkFromCustomerOrderNumber)
    /// </summary>
    /// <param name="customerOrderNumber">客户单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采集单号(SerialNumber), 取不到返回 null</returns>
    Task<string?> GetSerialNumberByCustomerOrderNumberAsync(string customerOrderNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// 取 AS501 原始单并映射成装箱单数据(对应 Java jpdbGateway.getAs501Order)
    /// </summary>
    /// <param name="number">本地单号(散镜订单号 / 采集单号), 作为装箱单的 orderNumber</param>
    /// <param name="customerOrderNumber">用于回调 JPDB 的客户单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>原始单映射出的装箱单数据, 取不到返回 null</returns>
    Task<PackingSlipPayload?> GetByOrderNumberAsync(string number, string customerOrderNumber, CancellationToken cancellationToken = default);
}
