using Mapster;
using MXERP.Application.PurchaseRequisitionOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Works;

namespace MXERP.Application.PurchaseRequisitionOrders;

/// <summary>
/// 申购单 Summary 到响应 DTO 的映射。
/// </summary>
public sealed class PurchaseRequisitionOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<PurchaseRequisitionOrderSummary, PurchaseRequisitionOrderDto>()
            .Map(dest => dest.Id, src => src.PurchaseRequisitionOrder.Id)
            .Map(dest => dest.Number, src => src.PurchaseRequisitionOrder.Number)
            .Map(dest => dest.SerialNumber, src => src.SerialNumber)
            .Map(dest => dest.DepartmentId, src => src.PurchaseRequisitionOrder.DepartmentId)
            .Map(
                dest => dest.DepartmentCode,
                src => src.Department == null ? string.Empty : src.Department.Code
            )
            .Map(
                dest => dest.DepartmentNumberCode,
                src => src.Department == null ? null : src.Department.NumberCode
            )
            .Map(
                dest => dest.DepartmentName,
                src => src.Department == null ? string.Empty : src.Department.Name
            )
            .Map(dest => dest.CompanyId, src => src.PurchaseRequisitionOrder.CompanyId)
            .Map(
                dest => dest.CompanyCode,
                src => src.Company == null ? string.Empty : src.Company.Code
            )
            .Map(
                dest => dest.CompanyName,
                src => src.Company == null ? string.Empty : src.Company.Name
            )
            .Map(dest => dest.Qty, src => src.PurchaseRequisitionOrder.Qty)
            .Map(dest => dest.DeductQty, src => src.PurchaseRequisitionOrder.DeductQty)
            .Map(dest => dest.CustomizedQty, src => src.PurchaseRequisitionOrder.CustomizedQty)
            .Map(dest => dest.LeaveStockQty, src => src.PurchaseRequisitionOrder.LeaveStockQty)
            .Map(
                dest => dest.OweQty,
                src => src.PurchaseRequisitionOrder.Qty - src.PurchaseRequisitionOrder.LeaveStockQty
            )
            .Map(dest => dest.PendingLeaveStockQty, src => src.PendingLeaveStockQty)
            .Map(dest => dest.Status, src => src.PurchaseRequisitionOrder.Status)
            .Map(dest => dest.Remark, src => src.PurchaseRequisitionOrder.Remark)
            .Map(
                dest => dest.PurchaseRequisitionOrderItems,
                src => src.PurchaseRequisitionOrderItemSummarys
            )
            .Map(dest => dest.Work, src => src.Work)
            .Map(dest => dest.AuditLogs, src => src.AuditLogs)
            .Map(dest => dest.CreatorId, src => src.PurchaseRequisitionOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.PurchaseRequisitionOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.PurchaseRequisitionOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.PurchaseRequisitionOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.PurchaseRequisitionOrder.LastModifier)
            .Map(
                dest => dest.LastModificationTime,
                src => src.PurchaseRequisitionOrder.LastModificationTime
            );

        config
            .ForType<PurchaseRequisitionOrderItemSummary, PurchaseRequisitionOrderItemDto>()
            .Map(dest => dest.Id, src => src.PurchaseRequisitionOrderItem.Id)
            .Map(
                dest => dest.PurchaseRequisitionOrderId,
                src => src.PurchaseRequisitionOrderItem.PurchaseRequisitionOrderId
            )
            .Map(dest => dest.SpuId, src => src.PurchaseRequisitionOrderItem.SpuId)
            .Map(dest => dest.SkuId, src => src.PurchaseRequisitionOrderItem.SkuId)
            .Map(dest => dest.IsFirst, src => src.PurchaseRequisitionOrderItem.IsFirst)
            .Map(dest => dest.Qty, src => src.PurchaseRequisitionOrderItem.Qty)
            .Map(dest => dest.DeductQty, src => src.PurchaseRequisitionOrderItem.DeductQty)
            .Map(dest => dest.CustomizedQty, src => src.PurchaseRequisitionOrderItem.CustomizedQty)
            .Map(dest => dest.LeaveStockQty, src => src.PurchaseRequisitionOrderItem.LeaveStockQty)
            .Map(
                dest => dest.OweQty,
                src =>
                    src.PurchaseRequisitionOrderItem.Qty
                    - src.PurchaseRequisitionOrderItem.LeaveStockQty
            )
            .Map(dest => dest.WeeklyUsage, src => src.PurchaseRequisitionOrderItem.WeeklyUsage)
            .Map(dest => dest.CurrentQty, src => src.PurchaseRequisitionOrderItem.CurrentQty)
            .Map(dest => dest.Purpose, src => src.PurchaseRequisitionOrderItem.Purpose)
            .Map(
                dest => dest.MustDeliveryOn,
                src => src.PurchaseRequisitionOrderItem.MustDeliveryOn
            )
            .Map(
                dest => dest.DeliveryAddress,
                src => src.PurchaseRequisitionOrderItem.DeliveryAddress
            )
            .Map(dest => dest.DeliveryOn, src => src.PurchaseRequisitionOrderItem.DeliveryOn)
            .Map(dest => dest.Remark, src => src.PurchaseRequisitionOrderItem.Remark)
            .Map(
                dest => dest.SpuCode,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Code
            )
            .Map(
                dest => dest.SpuName,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Name
            )
            .Map(
                dest => dest.SpuDescription,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Description
            )
            .Map(
                dest => dest.SpuAttributes,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Attributes
            )
            .Map(
                dest => dest.SupplierId,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? (long?)null
                        : src.SkuSummary.Supplier.Id
            )
            .Map(
                dest => dest.SupplierCode,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? null
                        : src.SkuSummary.Supplier.Code
            )
            .Map(
                dest => dest.SupplierName,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? null
                        : src.SkuSummary.Supplier.Name
            )
            .Map(dest => dest.Price, src => 0m);

        config
            .ForType<Work, PurchaseRequisitionOrderWorkDto>()
            .Map(dest => dest.WorkLogs, src => src.WorkLogs.OrderBy(x => x.Id));
    }
}
