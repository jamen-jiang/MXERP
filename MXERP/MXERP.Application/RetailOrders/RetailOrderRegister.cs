using Mapster;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.RetailOrders;

/// <summary>
/// 散镜订单 Summary 到响应 DTO 的映射。
/// </summary>
public sealed class RetailOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<RetailOrderSummary, RetailOrderDto>()
            .Map(dto => dto, domain => domain.RetailOrder)
            .Map(dto => dto.StoreCode, domain => domain.Store.Code)
            .Map(dto => dto.StoreName, domain => domain.Store.Name)
            .Map(dto => dto.StoreCityCode, domain => domain.Store.CityCode)
            .Map(dto => dto.CustomerGroupCode, domain => domain.CustomerGroup.Code)
            .Map(dto => dto.CustomerGroupName, domain => domain.CustomerGroup.Name)
            .Map(dto => dto.Coating, domain => domain.RetailOrder.Process.Coating)
            .Map(dto => dto.TintingColor, domain => domain.RetailOrder.Process.TintingColor)
            .Map(dto => dto.Mirror, domain => domain.RetailOrder.Process.Mirror)
            .Map(dto => dto.TintingCode, domain => domain.RetailOrder.Process.TintingCode)
            .Map(dto => dto.TintingName, domain => domain.RetailOrder.Process.TintingName)
            .Map(dto => dto.Uv, domain => domain.RetailOrder.Process.Uv)
            .Map(dto => dto.Hard, domain => domain.RetailOrder.Process.Hard)
            .Map(dto => dto.Polish, domain => domain.RetailOrder.Process.Polish)
            .Map(dto => dto.Auro, domain => domain.RetailOrder.Process.Auro)
            .Map(dto => dto.Edge, domain => domain.RetailOrder.Process.Edge)
            .Map(dto => dto.SuperHole, domain => domain.RetailOrder.Process.SuperHole)
            .Map(dto => dto.Special, domain => domain.RetailOrder.Process.Special)
            .Map(dto => dto.SpecialCode, domain => domain.RetailOrder.Process.SpecialCode)
            .Map(dto => dto.ZuanKong, domain => domain.RetailOrder.Process.ZuanKong)
            .Map(dto => dto.Frame, domain => domain.RetailOrder.Process.Frame)
            .Map(
                dto => dto.RetailOrderTrackings,
                domain =>
                    domain.RetailOrderTrackingSummarys.OrderBy(x =>
                        x.RetailOrderTracking.CreationTime
                    )
            )
            .Map(
                dto => dto.AuditLogs,
                domain => domain.AuditLogs.OrderByDescending(x => x.CreationTime)
            )
            .Map(
                dto => dto.RetailOrderItemIdR,
                domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Id
            )
            .Map(
                dto => dto.SalesSpuIdR,
                domain => domain.RetailOrderItemSummaryR.RetailOrderItem.SalesSpuId
            )
            .Map(
                dto => dto.SalesSpuCodeR,
                domain =>
                    domain.RetailOrderItemSummaryR.SalesSpu == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryR.SalesSpu.Code
            )
            .Map(
                dto => dto.SalesSpuNameR,
                domain =>
                    domain.RetailOrderItemSummaryR.SalesSpu == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryR.SalesSpu.Name
            )
            .Map(
                dto => dto.SalesSpuDescriptionR,
                domain =>
                    domain.RetailOrderItemSummaryR.SalesSpu == null
                        ? null
                        : domain.RetailOrderItemSummaryR.SalesSpu.Description
            )
            .Map(
                dto => dto.SalesSpuPacketInfoR,
                domain =>
                    domain.RetailOrderItemSummaryR.SalesSpu == null
                        ? null
                        : domain.RetailOrderItemSummaryR.SalesSpu.RetailOrderPacketInfo
            )
            .Map(
                dto => dto.CustomerSpuIdR,
                domain => domain.RetailOrderItemSummaryR.RetailOrderItem.CustomerSpuId
            )
            .Map(
                dto => dto.CustomerSpuCodeR,
                domain =>
                    domain.RetailOrderItemSummaryR.CustomerSpu == null
                        ? null
                        : domain.RetailOrderItemSummaryR.CustomerSpu.Code
            )
            .Map(
                dto => dto.CustomerSpuBagNumberR,
                domain =>
                    domain.RetailOrderItemSummaryR.CustomerSpu == null
                        ? null
                        : domain.RetailOrderItemSummaryR.CustomerSpu.BagNumber
            )
            .Map(
                dto => dto.BrandIdR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.Spu == null
                        ? null
                        : domain.RetailOrderItemSummaryR.SpuSummary.Spu.BrandId
            )
            .Map(
                dto => dto.BrandCodeR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.SpuBrand == null
                        ? null
                        : domain.RetailOrderItemSummaryR.SpuSummary.SpuBrand.Code
            )
            .Map(
                dto => dto.BrandNameR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.SpuBrand == null
                        ? null
                        : domain.RetailOrderItemSummaryR.SpuSummary.SpuBrand.Name
            )
            .Map(dto => dto.SpuIdR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.SpuId)
            .Map(
                dto => dto.SpuCodeR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.Spu == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryR.SpuSummary.Spu.Code
            )
            .Map(
                dto => dto.SpuNameR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.Spu == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryR.SpuSummary.Spu.Name
            )
            .Map(
                dto => dto.SpuDescriptionR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.Spu == null
                        ? null
                        : domain.RetailOrderItemSummaryR.SpuSummary.Spu.Description
            )
            .Map(
                dto => dto.SupplierIdR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.Supplier == null
                        ? (long?)null
                        : domain.RetailOrderItemSummaryR.SpuSummary.Supplier.Id
            )
            .Map(
                dto => dto.SupplierCodeR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.Supplier == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryR.SpuSummary.Supplier.Code
            )
            .Map(
                dto => dto.SupplierNameR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.Supplier == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryR.SpuSummary.Supplier.Name
            )
            .Map(
                dto => dto.SupplierNumberR,
                domain =>
                    domain.RetailOrderItemSummaryR.SpuSummary == null
                    || domain.RetailOrderItemSummaryR.SpuSummary.Supplier == null
                        ? null
                        : domain.RetailOrderItemSummaryR.SpuSummary.Supplier.Number
            )
            .Map(
                dto => dto.WarehouseIdR,
                domain => domain.RetailOrderItemSummaryR.RetailOrderItem.WarehouseId
            )
            .Map(
                dto => dto.WarehouseCodeR,
                domain =>
                    domain.RetailOrderItemSummaryR.Warehouse == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryR.Warehouse.Code
            )
            .Map(
                dto => dto.WarehouseNameR,
                domain =>
                    domain.RetailOrderItemSummaryR.Warehouse == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryR.Warehouse.Name
            )
            .Map(dto => dto.SphR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Sph)
            .Map(dto => dto.CylR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Cyl)
            .Map(dto => dto.AddR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Add)
            .Map(
                dto => dto.DiameterR,
                domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Diameter
            )
            .Map(dto => dto.AxisR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Axis)
            .Map(dto => dto.PdR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Pd)
            .Map(dto => dto.PhR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Ph)
            .Map(dto => dto.BaseR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Base)
            .Map(
                dto => dto.CenterThicknessR,
                domain => domain.RetailOrderItemSummaryR.RetailOrderItem.CenterThickness
            )
            .Map(
                dto => dto.KnifeSideR,
                domain => domain.RetailOrderItemSummaryR.RetailOrderItem.KnifeSide
            )
            .Map(
                dto => dto.DecenterR,
                domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Decenter
            )
            .Map(dto => dto.PrismR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Prism)
            .Map(
                dto => dto.ShelfR,
                domain =>
                    domain.RetailOrderItemSummaryR.RetailOrderItem.Sph <= 0
                        ? domain.RetailOrderItemSummaryR.Shelf1
                        : domain.RetailOrderItemSummaryR.Shelf2
            )
            .Map(dto => dto.QtyR, domain => domain.RetailOrderItemSummaryR.RetailOrderItem.Qty)
            .Map(
                dto => dto.LeaveStockQtyR,
                domain => domain.RetailOrderItemSummaryR.RetailOrderItem.LeaveStockQty
            )
            .Map(
                dto => dto.RetailOrderItemIdL,
                domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Id
            )
            .Map(
                dto => dto.SalesSpuIdL,
                domain => domain.RetailOrderItemSummaryL.RetailOrderItem.SalesSpuId
            )
            .Map(
                dto => dto.SalesSpuCodeL,
                domain =>
                    domain.RetailOrderItemSummaryL.SalesSpu == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryL.SalesSpu.Code
            )
            .Map(
                dto => dto.SalesSpuNameL,
                domain =>
                    domain.RetailOrderItemSummaryL.SalesSpu == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryL.SalesSpu.Name
            )
            .Map(
                dto => dto.SalesSpuDescriptionL,
                domain =>
                    domain.RetailOrderItemSummaryL.SalesSpu == null
                        ? null
                        : domain.RetailOrderItemSummaryL.SalesSpu.Description
            )
            .Map(
                dto => dto.SalesSpuPacketInfoL,
                domain =>
                    domain.RetailOrderItemSummaryL.SalesSpu == null
                        ? null
                        : domain.RetailOrderItemSummaryL.SalesSpu.RetailOrderPacketInfo
            )
            .Map(
                dto => dto.CustomerSpuIdL,
                domain => domain.RetailOrderItemSummaryL.RetailOrderItem.CustomerSpuId
            )
            .Map(
                dto => dto.CustomerSpuCodeL,
                domain =>
                    domain.RetailOrderItemSummaryL.CustomerSpu == null
                        ? null
                        : domain.RetailOrderItemSummaryL.CustomerSpu.Code
            )
            .Map(
                dto => dto.CustomerSpuBagNumberL,
                domain =>
                    domain.RetailOrderItemSummaryL.CustomerSpu == null
                        ? null
                        : domain.RetailOrderItemSummaryL.CustomerSpu.BagNumber
            )
            .Map(
                dto => dto.BrandIdL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.Spu == null
                        ? null
                        : domain.RetailOrderItemSummaryL.SpuSummary.Spu.BrandId
            )
            .Map(
                dto => dto.BrandCodeL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.SpuBrand == null
                        ? null
                        : domain.RetailOrderItemSummaryL.SpuSummary.SpuBrand.Code
            )
            .Map(
                dto => dto.BrandNameL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.SpuBrand == null
                        ? null
                        : domain.RetailOrderItemSummaryL.SpuSummary.SpuBrand.Name
            )
            .Map(dto => dto.SpuIdL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.SpuId)
            .Map(
                dto => dto.SpuCodeL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.Spu == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryL.SpuSummary.Spu.Code
            )
            .Map(
                dto => dto.SpuNameL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.Spu == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryL.SpuSummary.Spu.Name
            )
            .Map(
                dto => dto.SpuDescriptionL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.Spu == null
                        ? null
                        : domain.RetailOrderItemSummaryL.SpuSummary.Spu.Description
            )
            .Map(
                dto => dto.SupplierIdL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.Supplier == null
                        ? (long?)null
                        : domain.RetailOrderItemSummaryL.SpuSummary.Supplier.Id
            )
            .Map(
                dto => dto.SupplierCodeL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.Supplier == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryL.SpuSummary.Supplier.Code
            )
            .Map(
                dto => dto.SupplierNameL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.Supplier == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryL.SpuSummary.Supplier.Name
            )
            .Map(
                dto => dto.SupplierNumberL,
                domain =>
                    domain.RetailOrderItemSummaryL.SpuSummary == null
                    || domain.RetailOrderItemSummaryL.SpuSummary.Supplier == null
                        ? null
                        : domain.RetailOrderItemSummaryL.SpuSummary.Supplier.Number
            )
            .Map(
                dto => dto.WarehouseIdL,
                domain => domain.RetailOrderItemSummaryL.RetailOrderItem.WarehouseId
            )
            .Map(
                dto => dto.WarehouseCodeL,
                domain =>
                    domain.RetailOrderItemSummaryL.Warehouse == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryL.Warehouse.Code
            )
            .Map(
                dto => dto.WarehouseNameL,
                domain =>
                    domain.RetailOrderItemSummaryL.Warehouse == null
                        ? string.Empty
                        : domain.RetailOrderItemSummaryL.Warehouse.Name
            )
            .Map(dto => dto.SphL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Sph)
            .Map(dto => dto.CylL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Cyl)
            .Map(dto => dto.AddL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Add)
            .Map(
                dto => dto.DiameterL,
                domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Diameter
            )
            .Map(dto => dto.AxisL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Axis)
            .Map(dto => dto.PdL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Pd)
            .Map(dto => dto.PhL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Ph)
            .Map(dto => dto.BaseL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Base)
            .Map(
                dto => dto.CenterThicknessL,
                domain => domain.RetailOrderItemSummaryL.RetailOrderItem.CenterThickness
            )
            .Map(
                dto => dto.KnifeSideL,
                domain => domain.RetailOrderItemSummaryL.RetailOrderItem.KnifeSide
            )
            .Map(
                dto => dto.DecenterL,
                domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Decenter
            )
            .Map(dto => dto.PrismL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Prism)
            .Map(
                dto => dto.ShelfL,
                domain =>
                    domain.RetailOrderItemSummaryL.RetailOrderItem.Sph <= 0
                        ? domain.RetailOrderItemSummaryL.Shelf1
                        : domain.RetailOrderItemSummaryL.Shelf2
            )
            .Map(dto => dto.QtyL, domain => domain.RetailOrderItemSummaryL.RetailOrderItem.Qty)
            .Map(
                dto => dto.LeaveStockQtyL,
                domain => domain.RetailOrderItemSummaryL.RetailOrderItem.LeaveStockQty
            );

        config
            .ForType<RetailOrderTrackingSummary, RetailOrderTrackingDto>()
            .Map(dto => dto, domain => domain.RetailOrderTracking)
            .Map(
                dto => dto.OutDepartmentName,
                domain => domain.OutDepartment == null ? null : domain.OutDepartment.Name
            )
            .Map(
                dto => dto.InDepartmentName,
                domain => domain.InDepartment == null ? null : domain.InDepartment.Name
            )
            .Map(
                dto => dto.WorkStepName,
                domain =>
                    domain.RetailOrderWorkStep == null ? null : domain.RetailOrderWorkStep.Name
            )
            .Map(
                dto => dto.EmployeeName,
                domain => domain.Employee == null ? null : domain.Employee.Name
            );
    }
}
