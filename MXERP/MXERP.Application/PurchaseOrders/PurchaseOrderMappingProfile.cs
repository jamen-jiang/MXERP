using Mapster;
using MXERP.Application.PurchaseOrders.Queries;
using MXERP.Domain.Common.Enums;
using CompanyEntity = MXERP.Domain.Companies.Company;
using PositionEntity = MXERP.Domain.Positions.Position;
using PurchaseOrderEntity = MXERP.Domain.PurchaseOrders.PurchaseOrder;
using PurchaseOrderItemEntity = MXERP.Domain.PurchaseOrders.PurchaseOrderItem;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;
using SpuEntity = MXERP.Domain.Spus.Spu;
using UnitEntity = MXERP.Domain.Units.Unit;
using WarehouseEntity = MXERP.Domain.Warehouses.Warehouse;

namespace MXERP.Application.PurchaseOrders;

/// <summary>
/// 采购单映射: 对应 Java 侧 PurchaseOrderQueryMapper.xml 的列映射
/// </summary>
/// <remarks>
/// 与 Java 的差异: 流水号(SerialNumber)里的序号是相关子查询, 无法在 LINQ 里翻译,
/// 因此不在这里映射, 由 <c>PurchaseOrderQueryService</c> 在内存里补齐。
/// </remarks>
public sealed class PurchaseOrderMappingProfile : IRegister
{
    /// <summary>
    /// 注册映射
    /// </summary>
    /// <param name="config">映射配置</param>
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<PurchaseOrderJoinShape, PurchaseOrderDto>()
            .Map(dest => dest.Id, src => src.PurchaseOrder.Id)
            .Map(dest => dest.ProductType, src => src.PurchaseOrder.ProductType)
            .Map(dest => dest.Number, src => src.PurchaseOrder.Number)
            .Map(dest => dest.RelationType, src => src.PurchaseOrder.RelationType)
            .Map(dest => dest.CompanyId, src => src.PurchaseOrder.CompanyId)
            .Map(dest => dest.PositionId, src => src.PurchaseOrder.PositionId)
            .Map(dest => dest.PositionCategory, src => src.Position == null ? null : src.Position.Category)
            .Map(dest => dest.PositionCode, src => src.Position == null
                ? null
                : src.PurchaseOrder.ProductType == nameof(ProductTypeEnum.EndProduct)
                    ? src.Position.EndProductCode
                    : src.PurchaseOrder.ProductType == nameof(ProductTypeEnum.SemiProduct)
                        ? src.Position.SemiProductCode
                        : null)
            .Map(dest => dest.SupplierId, src => src.PurchaseOrder.SupplierId)
            .Map(dest => dest.Qty, src => src.PurchaseOrder.Qty)
            .Map(dest => dest.EnterStockQty, src => src.PurchaseOrder.EnterStockQty)
            .Map(dest => dest.OweQty, src => src.PurchaseOrder.Qty - src.PurchaseOrder.EnterStockQty)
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
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.CompanyShortName, src => src.Company == null || src.Company.ShortName == null ? string.Empty : src.Company.ShortName)
            .Map(dest => dest.CompanyTelephone, src => src.Company == null || src.Company.Telephone == null ? string.Empty : src.Company.Telephone)
            .Map(dest => dest.CompanyFax, src => src.Company == null || src.Company.Fax == null ? string.Empty : src.Company.Fax)
            .Map(dest => dest.CompanyAddress, src => src.Company == null || src.Company.Address == null ? string.Empty : src.Company.Address)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? string.Empty : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? string.Empty : src.Supplier.Name)
            .Map(dest => dest.SupplierTelephone, src => src.Supplier == null ? null : src.Supplier.Telephone)
            .Map(dest => dest.SupplierFax, src => src.Supplier == null ? null : src.Supplier.Fax)
            .Map(dest => dest.SupplierContactPerson, src => src.Supplier == null ? null : src.Supplier.ContactPerson)
            .Map(dest => dest.SupplierAddress, src => src.Supplier == null ? null : src.Supplier.Address)
            .Map(dest => dest.CreatorId, src => src.PurchaseOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.PurchaseOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.PurchaseOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.PurchaseOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.PurchaseOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.PurchaseOrder.LastModificationTime);

        config.ForType<PurchaseOrderItemJoinShape, PurchaseOrderItemDto>()
            .Map(dest => dest.Id, src => src.Item.Id)
            .Map(dest => dest.PurchaseOrderId, src => src.Item.PurchaseOrderId == null ? 0L : src.Item.PurchaseOrderId.Value)
            .Map(dest => dest.SpuId, src => src.Item.SpuId)
            .Map(dest => dest.SkuId, src => src.Item.SkuId)
            .Map(dest => dest.WarehouseId, src => src.Item.WarehouseId)
            .Map(dest => dest.Qty, src => src.Item.Qty)
            .Map(dest => dest.EnterStockQty, src => src.Item.EnterStockQty)
            .Map(dest => dest.OweQty, src => src.Item.Qty - src.Item.EnterStockQty)
            .Map(dest => dest.Price, src => src.Item.Price == null ? 0m : src.Item.Price.Value)
            .Map(dest => dest.TaxRate, src => src.Item.TaxRate)
            .Map(dest => dest.Discount, src => src.Item.Discount)
            .Map(dest => dest.Money, src => src.Item.Money)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SpuAttributes, src => src.Spu == null ? null : src.Spu.Attributes)
            .Map(dest => dest.SupplierId, src => src.Supplier == null ? (long?)null : src.Supplier.Id)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? null : src.Supplier.Name)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name)
            .Map(dest => dest.Unit, src => src.Unit == null ? null : src.Unit.Code)
            .Map(dest => dest.SkuAttributes, src => src.Item.SkuAttributes)
            .Map(dest => dest.OtherAttributes, src => src.Item.OtherAttributes);
    }
}
