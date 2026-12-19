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
            .Map(dto => dto.RetailOrderTrackings, domain => domain.RetailOrderTrackingSummarys)
            .Map(dto => dto.AuditLogs, domain => domain.AuditLogs)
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
            .Map(dto => dto.Special, domain => domain.RetailOrder.Process.Special)
            .Map(dto => dto.SpecialCode, domain => domain.RetailOrder.Process.SpecialCode)
            .Map(dto => dto.ZuanKong, domain => domain.RetailOrder.Process.ZuanKong)
            .Map(dto => dto.Frame, domain => domain.RetailOrder.Process.Frame)
            .Map(
                dest => dest.RetailOrderTrackings,
                src =>
                    src.RetailOrderTrackingSummarys.OrderBy(x => x.RetailOrderTracking.CreationTime)
            )
            .Map(
                dest => dest.AuditLogs,
                src => src.AuditLogs.OrderByDescending(x => x.CreationTime)
            )
            .AfterMapping(
                (src, dest) =>
                {
                    ApplyRightEye(dest, src.RetailOrderItemSummaryR);
                    ApplyLeftEye(dest, src.RetailOrderItemSummaryL);
                }
            );

        config
            .ForType<RetailOrderTrackingMainSummary, RetailOrderTrackingDto>()
            .Map(dest => dest, src => src.RetailOrderTracking)
            .Map(
                dest => dest.OutDepartmentName,
                src => src.OutDepartment == null ? null : src.OutDepartment.Name
            )
            .Map(
                dest => dest.InDepartmentName,
                src => src.InDepartment == null ? null : src.InDepartment.Name
            )
            .Map(
                dest => dest.WorkStepName,
                src => src.RetailOrderWorkStep == null ? null : src.RetailOrderWorkStep.Name
            )
            .Map(dest => dest.EmployeeName, src => src.Employee == null ? null : src.Employee.Name);
    }

    /// <summary>
    /// 右眼明细填充。
    /// </summary>
    private static void ApplyRightEye(RetailOrderDto dto, RetailOrderItemSummary itemSummary)
    {
        RetailOrderItem item = itemSummary.RetailOrderItem;
        Spu? spu = itemSummary.SpuSummary == null ? null : itemSummary.SpuSummary.Spu;
        dto.RetailOrderItemIdR = item.Id;
        dto.SalesSpuIdR = item.SalesSpuId;
        dto.SalesSpuCodeR = itemSummary.SalesSpu == null ? string.Empty : itemSummary.SalesSpu.Code;
        dto.SalesSpuNameR = itemSummary.SalesSpu == null ? string.Empty : itemSummary.SalesSpu.Name;
        dto.SalesSpuDescriptionR =
            itemSummary.SalesSpu == null ? null : itemSummary.SalesSpu.Description;
        dto.SalesSpuPacketInfoR =
            itemSummary.SalesSpu == null ? null : itemSummary.SalesSpu.RetailOrderPacketInfo;
        dto.CustomerSpuIdR = item.CustomerSpuId;
        dto.CustomerSpuCodeR =
            itemSummary.CustomerSpu == null ? null : itemSummary.CustomerSpu.Code;
        dto.CustomerSpuBagNumberR =
            itemSummary.CustomerSpu == null ? null : itemSummary.CustomerSpu.BagNumber;
        dto.BrandIdR = spu == null ? null : spu.BrandId;
        dto.BrandCodeR =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.SpuBrand == null
                ? null
                : itemSummary.SpuSummary.SpuBrand.Code;
        dto.BrandNameR =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.SpuBrand == null
                ? null
                : itemSummary.SpuSummary.SpuBrand.Name;
        dto.SpuIdR = item.SpuId;
        dto.SpuCodeR = spu == null ? string.Empty : spu.Code;
        dto.SpuNameR = spu == null ? string.Empty : spu.Name;
        dto.SpuDescriptionR = spu == null ? null : spu.Description;
        dto.SupplierIdR =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.Supplier == null
                ? null
                : itemSummary.SpuSummary.Supplier.Id;
        dto.SupplierCodeR =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.Supplier == null
                ? string.Empty
                : itemSummary.SpuSummary.Supplier.Code;
        dto.SupplierNameR =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.Supplier == null
                ? string.Empty
                : itemSummary.SpuSummary.Supplier.Name;
        dto.SupplierNumberR =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.Supplier == null
                ? null
                : itemSummary.SpuSummary.Supplier.Number;
        dto.WarehouseIdR = item.WarehouseId;
        dto.WarehouseCodeR =
            itemSummary.Warehouse == null ? string.Empty : itemSummary.Warehouse.Code;
        dto.WarehouseNameR =
            itemSummary.Warehouse == null ? string.Empty : itemSummary.Warehouse.Name;
        dto.SphR = item.Sph;
        dto.CylR = item.Cyl;
        dto.AddR = item.Add;
        dto.DiameterR = item.Diameter;
        dto.AxisR = item.Axis;
        dto.PdR = item.Pd;
        dto.PhR = item.Ph;
        dto.BaseR = item.Base;
        dto.CenterThicknessR = item.CenterThickness;
        dto.KnifeSideR = item.KnifeSide;
        dto.DecenterR = item.Decenter;
        dto.PrismR = item.Prism;
        dto.ShelfR = GetShelf(spu, "Shelf1");
        dto.QtyR = item.Qty;
        dto.LeaveStockQtyR = item.LeaveStockQty;
    }

    /// <summary>
    /// 左眼明细填充。
    /// </summary>
    private static void ApplyLeftEye(RetailOrderDto dto, RetailOrderItemSummary itemSummary)
    {
        RetailOrderItem item = itemSummary.RetailOrderItem;
        Spu? spu = itemSummary.SpuSummary == null ? null : itemSummary.SpuSummary.Spu;
        dto.RetailOrderItemIdL = item.Id;
        dto.SalesSpuIdL = item.SalesSpuId;
        dto.SalesSpuCodeL = itemSummary.SalesSpu == null ? string.Empty : itemSummary.SalesSpu.Code;
        dto.SalesSpuNameL = itemSummary.SalesSpu == null ? string.Empty : itemSummary.SalesSpu.Name;
        dto.SalesSpuDescriptionL =
            itemSummary.SalesSpu == null ? null : itemSummary.SalesSpu.Description;
        dto.SalesSpuPacketInfoL =
            itemSummary.SalesSpu == null ? null : itemSummary.SalesSpu.RetailOrderPacketInfo;
        dto.CustomerSpuIdL = item.CustomerSpuId;
        dto.CustomerSpuCodeL =
            itemSummary.CustomerSpu == null ? null : itemSummary.CustomerSpu.Code;
        dto.CustomerSpuBagNumberL =
            itemSummary.CustomerSpu == null ? null : itemSummary.CustomerSpu.BagNumber;
        dto.BrandIdL = spu == null ? null : spu.BrandId;
        dto.BrandCodeL =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.SpuBrand == null
                ? null
                : itemSummary.SpuSummary.SpuBrand.Code;
        dto.BrandNameL =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.SpuBrand == null
                ? null
                : itemSummary.SpuSummary.SpuBrand.Name;
        dto.SpuIdL = item.SpuId;
        dto.SpuCodeL = spu == null ? string.Empty : spu.Code;
        dto.SpuNameL = spu == null ? string.Empty : spu.Name;
        dto.SpuDescriptionL = spu == null ? null : spu.Description;
        dto.SupplierIdL =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.Supplier == null
                ? null
                : itemSummary.SpuSummary.Supplier.Id;
        dto.SupplierCodeL =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.Supplier == null
                ? string.Empty
                : itemSummary.SpuSummary.Supplier.Code;
        dto.SupplierNameL =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.Supplier == null
                ? string.Empty
                : itemSummary.SpuSummary.Supplier.Name;
        dto.SupplierNumberL =
            itemSummary.SpuSummary == null || itemSummary.SpuSummary.Supplier == null
                ? null
                : itemSummary.SpuSummary.Supplier.Number;
        dto.WarehouseIdL = item.WarehouseId;
        dto.WarehouseCodeL =
            itemSummary.Warehouse == null ? string.Empty : itemSummary.Warehouse.Code;
        dto.WarehouseNameL =
            itemSummary.Warehouse == null ? string.Empty : itemSummary.Warehouse.Name;
        dto.SphL = item.Sph;
        dto.CylL = item.Cyl;
        dto.AddL = item.Add;
        dto.DiameterL = item.Diameter;
        dto.AxisL = item.Axis;
        dto.PdL = item.Pd;
        dto.PhL = item.Ph;
        dto.BaseL = item.Base;
        dto.CenterThicknessL = item.CenterThickness;
        dto.KnifeSideL = item.KnifeSide;
        dto.DecenterL = item.Decenter;
        dto.PrismL = item.Prism;
        dto.ShelfL = GetShelf(spu, "Shelf2");
        dto.QtyL = item.Qty;
        dto.LeaveStockQtyL = item.LeaveStockQty;
    }

    /// <summary>
    /// 从产品属性里取镜架位。
    /// </summary>
    private static string? GetShelf(Spu? spu, string key)
    {
        if (spu?.Attributes == null)
        {
            return null;
        }

        return spu.Attributes.TryGetValue(key, out object? value) ? value?.ToString() : null;
    }
}
