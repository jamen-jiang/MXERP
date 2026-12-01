using MXERP.Application.PackingSlips.Queries;

namespace MXERP.Application.Common.Reports;

/// <summary>
/// AS501 镜袋贴纸行(对应 Java As501Bill)
/// </summary>
/// <remarks>
/// <para>属性名与 As501Bill.frx 里的 Bills.* 字段对齐(FastReport 绑定大小写不敏感)。</para>
/// <para>是否出行与 Java 一致: 该眼数量大于 0 且不是 RX。</para>
/// </remarks>
public sealed class As501BillRow
{
    /// <summary>
    /// 订单号
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 门店Id
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 门店代码
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>
    /// 下单人
    /// </summary>
    public string? Orderer { get; set; }

    /// <summary>
    /// 眼别(R/L)
    /// </summary>
    public string EyeType { get; set; } = string.Empty;

    /// <summary>
    /// 销售镜种代码
    /// </summary>
    public string SalesLensCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售镜种名称
    /// </summary>
    public string SalesLensName { get; set; } = string.Empty;

    /// <summary>
    /// SPH
    /// </summary>
    public decimal? Sph { get; set; }

    /// <summary>
    /// CYL
    /// </summary>
    public decimal? Cyl { get; set; }

    /// <summary>
    /// 按眼别组装镜袋贴纸行
    /// </summary>
    /// <param name="model">装箱单</param>
    /// <param name="rightEye">是否右眼</param>
    /// <returns>数量为 0 或该眼为 RX 时返回 null</returns>
    public static As501BillRow? Create(PackingSlipDto model, bool rightEye)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (rightEye)
        {
            if (model.QtyR <= 0 || model.IsRxR)
            {
                return null;
            }

            return new As501BillRow
            {
                OrderNumber = model.OrderNumber,
                CustomerOrderNumber = model.CustomerOrderNumber,
                StoreId = model.StoreId,
                StoreCode = model.StoreCode,
                StoreName = model.StoreName,
                Orderer = model.Orderer,
                EyeType = "R",
                SalesLensCode = model.SalesLensCodeR,
                SalesLensName = model.SalesLensNameR,
                Sph = model.SphR,
                Cyl = model.CylR,
            };
        }

        if (model.QtyL <= 0 || model.IsRxL)
        {
            return null;
        }

        return new As501BillRow
        {
            OrderNumber = model.OrderNumber,
            CustomerOrderNumber = model.CustomerOrderNumber,
            StoreId = model.StoreId,
            StoreCode = model.StoreCode,
            StoreName = model.StoreName,
            Orderer = model.Orderer,
            EyeType = "L",
            SalesLensCode = model.SalesLensCodeL,
            SalesLensName = model.SalesLensNameL,
            Sph = model.SphL,
            Cyl = model.CylL,
        };
    }
}
