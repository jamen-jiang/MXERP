using Mapster;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.PurchaseOrders.Queries;
using MXERP.Application.Summarys;
using AuditLogEntity = MXERP.Domain.AuditLogs.AuditLog;

namespace MXERP.Application.PurchaseOrders;

/// <summary>
/// 采购单 Summary 到响应 DTO 的映射。
/// </summary>
public sealed class PurchaseOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<PurchaseOrderSummary, PurchaseOrderDto>()
            .Map(dest => dest.Id, src => src.PurchaseOrder.Id)
            .Map(dest => dest.ProductType, src => src.PurchaseOrder.ProductType)
            .Map(dest => dest.Number, src => src.PurchaseOrder.Number)
            .Map(dest => dest.SerialNumber, src => src.SerialNumber)
            .Map(dest => dest.RelationType, src => src.PurchaseOrder.RelationType)
            .Map(dest => dest.RelationNumber, src => src.RelationNumber)
            .Map(dest => dest.CompanyId, src => src.PurchaseOrder.CompanyId)
            .Map(
                dest => dest.CompanyCode,
                src => src.Company == null ? string.Empty : src.Company.Code
            )
            .Map(
                dest => dest.CompanyName,
                src => src.Company == null ? string.Empty : src.Company.Name
            )
            .Map(
                dest => dest.CompanyShortName,
                src =>
                    src.Company == null || src.Company.ShortName == null
                        ? string.Empty
                        : src.Company.ShortName
            )
            .Map(
                dest => dest.CompanyTelephone,
                src =>
                    src.Company == null || src.Company.Telephone == null
                        ? string.Empty
                        : src.Company.Telephone
            )
            .Map(
                dest => dest.CompanyFax,
                src =>
                    src.Company == null || src.Company.Fax == null ? string.Empty : src.Company.Fax
            )
            .Map(
                dest => dest.CompanyAddress,
                src =>
                    src.Company == null || src.Company.Address == null
                        ? string.Empty
                        : src.Company.Address
            )
            .Map(dest => dest.PositionId, src => src.PurchaseOrder.PositionId)
            .Map(
                dest => dest.PositionCategory,
                src => src.Position == null ? null : src.Position.Category
            )
            .Map(dest => dest.PositionCode, src => src.PositionCode)
            .Map(dest => dest.SupplierId, src => src.PurchaseOrder.SupplierId)
            .Map(
                dest => dest.SupplierCode,
                src => src.Supplier == null ? string.Empty : src.Supplier.Code
            )
            .Map(
                dest => dest.SupplierName,
                src => src.Supplier == null ? string.Empty : src.Supplier.Name
            )
            .Map(
                dest => dest.SupplierTelephone,
                src => src.Supplier == null ? null : src.Supplier.Telephone
            )
            .Map(dest => dest.SupplierFax, src => src.Supplier == null ? null : src.Supplier.Fax)
            .Map(
                dest => dest.SupplierContactPerson,
                src => src.Supplier == null ? null : src.Supplier.ContactPerson
            )
            .Map(
                dest => dest.SupplierAddress,
                src => src.Supplier == null ? null : src.Supplier.Address
            )
            .Map(dest => dest.SkuItems, src => src.SkuItems)
            .Map(dest => dest.Qty, src => src.PurchaseOrder.Qty)
            .Map(dest => dest.EnterStockQty, src => src.PurchaseOrder.EnterStockQty)
            .Map(
                dest => dest.OweQty,
                src => src.PurchaseOrder.Qty - src.PurchaseOrder.EnterStockQty
            )
            .Map(dest => dest.Money, src => src.PurchaseOrder.Money)
            .Map(dest => dest.PayMode, src => src.PurchaseOrder.PayMode)
            .Map(dest => dest.DeliveryMode, src => src.PurchaseOrder.DeliveryMode)
            .Map(dest => dest.DeliveryOn, src => src.PurchaseOrder.DeliveryOn)
            .Map(dest => dest.Deliveryer, src => src.PurchaseOrder.Deliveryer)
            .Map(dest => dest.DeliveryerTelephone, src => src.PurchaseOrder.DeliveryerTelephone)
            .Map(dest => dest.DeliveryArea, src => src.PurchaseOrder.DeliveryArea)
            .Map(dest => dest.DeliveryAddress, src => src.PurchaseOrder.DeliveryAddress)
            .Map(dest => dest.Status, src => src.PurchaseOrder.Status)
            .Map(dest => dest.Purpose, src => src.PurchaseOrder.Purpose)
            .Map(dest => dest.Remark, src => src.PurchaseOrder.Remark)
            .Map(dest => dest.SkuInfos, src => src.PurchaseOrderItemSummarys)
            .Map(dest => dest.AuditLogs, src => src.AuditLogs)
            .Map(dest => dest.CreatorId, src => src.PurchaseOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.PurchaseOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.PurchaseOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.PurchaseOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.PurchaseOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.PurchaseOrder.LastModificationTime);

        config
            .ForType<PurchaseOrderItemSummary, PurchaseOrderItemDto>()
            .Map(dest => dest.Id, src => src.PurchaseOrderItem.Id)
            .Map(dest => dest.PurchaseOrderId, src => src.PurchaseOrderItem.PurchaseOrderId)
            .Map(dest => dest.SpuId, src => src.PurchaseOrderItem.SpuId)
            .Map(dest => dest.SkuId, src => src.PurchaseOrderItem.SkuId)
            .Map(dest => dest.WarehouseId, src => src.PurchaseOrderItem.WarehouseId)
            .Map(dest => dest.Qty, src => src.PurchaseOrderItem.Qty)
            .Map(dest => dest.EnterStockQty, src => src.PurchaseOrderItem.EnterStockQty)
            .Map(
                dest => dest.OweQty,
                src => src.PurchaseOrderItem.Qty - src.PurchaseOrderItem.EnterStockQty
            )
            .Map(dest => dest.Price, src => src.PurchaseOrderItem.Price ?? 0m)
            .Map(dest => dest.TaxRate, src => src.PurchaseOrderItem.TaxRate)
            .Map(dest => dest.Discount, src => src.PurchaseOrderItem.Discount)
            .Map(dest => dest.Money, src => src.PurchaseOrderItem.Money)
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
            .Map(
                dest => dest.WarehouseCode,
                src => src.Warehouse == null ? null : src.Warehouse.Code
            )
            .Map(
                dest => dest.WarehouseName,
                src => src.Warehouse == null ? null : src.Warehouse.Name
            )
            .Map(
                dest => dest.Unit,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Unit == null
                        ? null
                        : src.SkuSummary.Unit.Code
            )
            .Map(dest => dest.SpecAttributes, src => src.PurchaseOrderItem.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.PurchaseOrderItem.OtherAttributes);

        config
            .ForType<AuditLogEntity, AuditLogDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.EntityType, src => src.EntityType)
            .Map(dest => dest.EntityId, src => src.EntityId)
            .Map(dest => dest.Action, src => src.Action)
            .Map(dest => dest.Remark, src => src.Remark)
            .Map(dest => dest.CreatorId, src => src.CreatorId)
            .Map(dest => dest.Creator, src => src.Creator)
            .Map(dest => dest.CreationTime, src => src.CreationTime);
    }
}
