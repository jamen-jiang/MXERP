using Mapster;
using MXERP.Application.PurchaseRequisitionOrders.Queries;

namespace MXERP.Application.PurchaseRequisitionOrders;

/// <summary>
/// 申购单映射: 对应 Java 侧 PurchaseRequisitionOrderQueryMapper.xml 与 PurchaseRequisitionOrderItemQueryMapper.xml 的列映射
/// </summary>
/// <remarks>
/// 与 Java 的差异: 流水号(SerialNumber)里的序号是相关子查询, 无法在 LINQ 里翻译,
/// 因此不在这里映射, 由 <c>PurchaseRequisitionOrderQueryService</c> 在内存里补齐;
/// 待出库批次数量(PendingLeaveStockQty)同样在查询服务里补齐。
/// </remarks>
public sealed class PurchaseRequisitionOrderMappingProfile : IRegister
{
    /// <summary>
    /// 注册映射
    /// </summary>
    /// <param name="config">映射配置</param>
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<PurchaseRequisitionOrderJoinShape, PurchaseRequisitionOrderDto>()
            .Map(dest => dest.Id, src => src.PurchaseRequisitionOrder.Id)
            .Map(dest => dest.Number, src => src.PurchaseRequisitionOrder.Number)
            .Map(dest => dest.DepartmentId, src => src.PurchaseRequisitionOrder.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? string.Empty : src.Department.Code)
            .Map(dest => dest.DepartmentNumberCode, src => src.Department == null ? null : src.Department.NumberCode)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? string.Empty : src.Department.Name)
            .Map(dest => dest.CompanyId, src => src.PurchaseRequisitionOrder.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.Qty, src => src.PurchaseRequisitionOrder.Qty)
            .Map(dest => dest.DeductQty, src => src.PurchaseRequisitionOrder.DeductQty)
            .Map(dest => dest.CustomizedQty, src => src.PurchaseRequisitionOrder.CustomizedQty)
            .Map(dest => dest.LeaveStockQty, src => src.PurchaseRequisitionOrder.LeaveStockQty)
            .Map(dest => dest.OweQty, src => src.PurchaseRequisitionOrder.Qty - src.PurchaseRequisitionOrder.LeaveStockQty)
            .Map(dest => dest.Status, src => src.PurchaseRequisitionOrder.Status)
            .Map(dest => dest.Remark, src => src.PurchaseRequisitionOrder.Remark)
            .Map(dest => dest.CreatorId, src => src.PurchaseRequisitionOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.PurchaseRequisitionOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.PurchaseRequisitionOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.PurchaseRequisitionOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.PurchaseRequisitionOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.PurchaseRequisitionOrder.LastModificationTime);

        config.ForType<PurchaseRequisitionOrderItemJoinShape, PurchaseRequisitionOrderItemDto>()
            .Map(dest => dest.Id, src => src.Item.Id)
            .Map(dest => dest.PurchaseRequisitionOrderId, src => src.Item.PurchaseRequisitionOrderId == null ? 0L : src.Item.PurchaseRequisitionOrderId.Value)
            .Map(dest => dest.SpuId, src => src.Item.SpuId)
            .Map(dest => dest.SkuId, src => src.Item.SkuId)
            .Map(dest => dest.IsFirst, src => src.Item.IsFirst)
            .Map(dest => dest.Qty, src => src.Item.Qty)
            .Map(dest => dest.DeductQty, src => src.Item.DeductQty)
            .Map(dest => dest.CustomizedQty, src => src.Item.CustomizedQty)
            .Map(dest => dest.LeaveStockQty, src => src.Item.LeaveStockQty)
            .Map(dest => dest.OweQty, src => src.Item.Qty - src.Item.LeaveStockQty)
            .Map(dest => dest.WeeklyUsage, src => src.Item.WeeklyUsage)
            .Map(dest => dest.CurrentQty, src => src.Item.CurrentQty)
            .Map(dest => dest.Purpose, src => src.Item.Purpose)
            .Map(dest => dest.MustDeliveryOn, src => src.Item.MustDeliveryOn)
            .Map(dest => dest.DeliveryAddress, src => src.Item.DeliveryAddress)
            .Map(dest => dest.DeliveryOn, src => src.Item.DeliveryOn)
            .Map(dest => dest.Remark, src => src.Item.Remark)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SpuAttributes, src => src.Spu == null ? null : src.Spu.Attributes)
            .Map(dest => dest.SupplierId, src => src.Supplier == null ? (long?)null : src.Supplier.Id)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? null : src.Supplier.Name)
            .Map(dest => dest.Price, src => 0m);
    }
}
