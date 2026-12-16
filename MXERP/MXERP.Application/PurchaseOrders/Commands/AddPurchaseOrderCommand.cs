using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseOrders.Commands;

/// <summary>
/// 新增采购单命令: 对应 Java 侧 AddPurchaseOrderCommand
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyPurchaseOrderCommand extends AddPurchaseOrderCommand。
/// <para>Java 侧 <c>PurchaseOrderController</c> 的 <c>/Add</c> 接口整段被注释, 且 <c>AddPurchaseOrderCommandHandler.handle</c>
/// 的方法体也被注释、直接 <c>return 0;</c>, 因此这里同样不落库, 处理程序保持与 Java 一致的空实现。
/// 采购单实际由采购批次生成(<c>PurchaseOrderDomainService.GenerateFromBatchesAsync</c>)。</para>
/// </remarks>
public class AddPurchaseOrderCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="positionId">仓位Id(可空)</param>
    /// <param name="supplierId">供应商Id</param>
    /// <param name="payMode">支付方式(可空)</param>
    /// <param name="deliveryMode">送货方式(可空)</param>
    /// <param name="deliveryOn">收货时间(可空)</param>
    /// <param name="deliveryer">收货人</param>
    /// <param name="deliveryerTelephone">收货人电话</param>
    /// <param name="deliveryArea">收货地区</param>
    /// <param name="deliveryAddress">收货地址</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">产品项列表</param>
    public AddPurchaseOrderCommand(
        string productType,
        long companyId,
        long? positionId,
        long supplierId,
        string? payMode,
        string? deliveryMode,
        DateTime? deliveryOn,
        string deliveryer,
        string deliveryerTelephone,
        string deliveryArea,
        string deliveryAddress,
        string? remark,
        List<PurchaseOrderItemPayload> skuInfos)
    {
        ProductType = productType;
        CompanyId = companyId;
        PositionId = positionId;
        SupplierId = supplierId;
        PayMode = payMode;
        DeliveryMode = deliveryMode;
        DeliveryOn = deliveryOn;
        Deliveryer = deliveryer;
        DeliveryerTelephone = deliveryerTelephone;
        DeliveryArea = deliveryArea;
        DeliveryAddress = deliveryAddress;
        Remark = remark;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; private set; }

    /// <summary>
    /// 仓位Id(可空)
    /// </summary>
    public long? PositionId { get; private set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; private set; }

    /// <summary>
    /// 支付方式(可空)
    /// </summary>
    public string? PayMode { get; private set; }

    /// <summary>
    /// 送货方式(可空)
    /// </summary>
    public string? DeliveryMode { get; private set; }

    /// <summary>
    /// 收货时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; private set; }

    /// <summary>
    /// 收货人
    /// </summary>
    public string Deliveryer { get; private set; }

    /// <summary>
    /// 收货人电话
    /// </summary>
    public string DeliveryerTelephone { get; private set; }

    /// <summary>
    /// 收货地区
    /// </summary>
    public string DeliveryArea { get; private set; }

    /// <summary>
    /// 收货地址
    /// </summary>
    public string DeliveryAddress { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 产品项列表
    /// </summary>
    public List<PurchaseOrderItemPayload> SkuInfos { get; private set; }
}

/// <summary>
/// 新增采购单命令处理器: 与 Java 一致, 方法体为空实现(Java 侧整段被注释, 直接 return 0)
/// </summary>
[TransientService]
public sealed class AddPurchaseOrderCommandHandler : ICommandHandler<AddPurchaseOrderCommand, long>
{
    /// <inheritdoc />
    public Task<long> HandleAsync(AddPurchaseOrderCommand command, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<long>(0);
    }
}
