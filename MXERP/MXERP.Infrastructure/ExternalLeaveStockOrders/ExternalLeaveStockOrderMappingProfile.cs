using Mapster;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.ExternalLeaveStockOrders.Queries;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.ExternalLeaveStockOrders;

/// <summary>
/// 外部出库单映射配置
/// </summary>
public sealed class ExternalLeaveStockOrderMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<ExternalLeaveStockOrderJoinShape, ExternalLeaveStockOrderDto>()
            .Map(dest => dest.Id, src => src.ExternalLeaveStockOrder.Id)
            .Map(dest => dest.Number, src => src.ExternalLeaveStockOrder.Number)
            .Map(dest => dest.ProductType, src => src.ExternalLeaveStockOrder.ProductType)
            .Map(dest => dest.StoreId, src => src.ExternalLeaveStockOrder.StoreId)
            .Map(dest => dest.StoreCode, src => src.Store == null ? (string?)null : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? (string?)null : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.ExternalLeaveStockOrder.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? (string?)null : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? (string?)null : src.Company.Name)
            .Map(dest => dest.CustomerOrderNumber, src => src.ExternalLeaveStockOrder.CustomerOrderNumber)
            .Map(dest => dest.CustomerPONumber, src => src.ExternalLeaveStockOrder.CustomerPONumber)
            .Map(dest => dest.SalesSpuId, src => src.ExternalLeaveStockOrder.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? src.ExternalLeaveStockOrder.SalesSpuCode : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? (string?)null : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? (string?)null : src.SalesSpu.Description)
            .Map(dest => dest.SalesSpuPacketInfo, src => src.SalesSpu == null ? (string?)null : src.SalesSpu.BulkOrderPacketInfo)
            .Map(dest => dest.SpuId, src => src.ExternalLeaveStockOrder.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? (string?)null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? (string?)null : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? (string?)null : src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Supplier == null ? (long?)null : src.Supplier.Id)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? (string?)null : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? (string?)null : src.Supplier.Name)
            .Map(dest => dest.SupplierNumber, src => src.Supplier == null ? (string?)null : src.Supplier.Number)
            .Map(dest => dest.OrderOn, src => src.ExternalLeaveStockOrder.OrderOn)
            .Map(dest => dest.DeliveryOn, src => src.ExternalLeaveStockOrder.DeliveryOn)
            .Map(dest => dest.OrderQty, src => src.ExternalLeaveStockOrder.OrderQty)
            .Map(dest => dest.Qty, src => src.ExternalLeaveStockOrder.Qty)
            .Map(dest => dest.Status, src => src.ExternalLeaveStockOrder.Status)
            .Map(dest => dest.SongCangKu, src => src.ExternalLeaveStockOrder.SongCangKu)
            .Map(dest => dest.FaLiao, src => src.ExternalLeaveStockOrder.FaLiao)
            .Map(dest => dest.KouZhang, src => src.ExternalLeaveStockOrder.KouZhang)
            .Map(dest => dest.SongBaoZhuang, src => src.ExternalLeaveStockOrder.SongBaoZhuang)
            .Map(dest => dest.Etc, src => src.ExternalLeaveStockOrder.Etc)
            .Map(dest => dest.DaMai, src => src.ExternalLeaveStockOrder.DaMai)
            .Map(dest => dest.HuangYou, src => src.ExternalLeaveStockOrder.HuangYou)
            .Map(dest => dest.DaYinTiaoMa, src => src.ExternalLeaveStockOrder.DaYinTiaoMa)
            .Map(dest => dest.HuanJingDai, src => src.ExternalLeaveStockOrder.HuanJingDai)
            .Map(dest => dest.TieBeiTie, src => src.ExternalLeaveStockOrder.TieBeiTie)
            .Map(dest => dest.DaBao, src => src.ExternalLeaveStockOrder.DaBao)
            .Map(dest => dest.ZhuangXiangMingXi, src => src.ExternalLeaveStockOrder.ZhuangXiangMingXi)
            .Map(dest => dest.ChuHuoJianCha, src => src.ExternalLeaveStockOrder.ChuHuoJianCha)
            .Map(dest => dest.FengXiang, src => src.ExternalLeaveStockOrder.FengXiang)
            .Map(dest => dest.Remark, src => src.ExternalLeaveStockOrder.Remark)
            .Map(dest => dest.IsPrinted, src => src.ExternalLeaveStockOrder.IsPrinted)
            .Map(dest => dest.PrintedBy, src => src.ExternalLeaveStockOrder.PrintedBy)
            .Map(dest => dest.PrintedByName, src => src.ExternalLeaveStockOrder.PrintedByName)
            .Map(dest => dest.PrintedOn, src => src.ExternalLeaveStockOrder.PrintedOn)
            .Map(dest => dest.FinishedBy, src => src.ExternalLeaveStockOrder.FinishedBy)
            .Map(dest => dest.FinishedByName, src => src.ExternalLeaveStockOrder.FinishedByName)
            .Map(dest => dest.FinishedOn, src => src.ExternalLeaveStockOrder.FinishedOn)
            .Map(dest => dest.CanceledBy, src => src.ExternalLeaveStockOrder.CanceledBy)
            .Map(dest => dest.CanceledByName, src => src.ExternalLeaveStockOrder.CanceledByName)
            .Map(dest => dest.CanceledOn, src => src.ExternalLeaveStockOrder.CanceledOn)
            .Map(dest => dest.CreatorId, src => src.ExternalLeaveStockOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.ExternalLeaveStockOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.ExternalLeaveStockOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.ExternalLeaveStockOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.ExternalLeaveStockOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.ExternalLeaveStockOrder.LastModificationTime)
            .Map(dest => dest.ExternalLeaveStockOrderTrackings, src => new List<ExternalLeaveStockOrderTrackingDto>())
            .Map(dest => dest.AuditLogs, src => new List<AuditLogDto>());

        config.ForType<ExternalLeaveStockOrderTrackingJoinShape, ExternalLeaveStockOrderTrackingDto>()
            .Map(dest => dest.Id, src => src.Tracking.Id)
            .Map(dest => dest.ExternalLeaveStockOrderId, src => src.Tracking.ExternalLeaveStockOrderId)
            .Map(dest => dest.Reason, src => src.Tracking.Reason)
            .Map(dest => dest.WorkStepId, src => src.Tracking.WorkStepId)
            .Map(dest => dest.WorkStepName, src => src.WorkStep == null ? (string?)null : src.WorkStep.Name)
            .Map(dest => dest.EmployeeId, src => src.Tracking.EmployeeId)
            .Map(dest => dest.EmployeeName, src => src.Employee == null ? (string?)null : src.Employee.Name)
            .Map(dest => dest.OutDepartmentId, src => src.Tracking.OutDepartmentId)
            .Map(dest => dest.OutDepartmentName, src => src.OutDepartment == null ? (string?)null : src.OutDepartment.Name)
            .Map(dest => dest.InDepartmentId, src => src.Tracking.InDepartmentId)
            .Map(dest => dest.InDepartmentName, src => src.InDepartment == null ? (string?)null : src.InDepartment.Name)
            .Map(dest => dest.CreationTime, src => src.Tracking.CreationTime);
    }
}
