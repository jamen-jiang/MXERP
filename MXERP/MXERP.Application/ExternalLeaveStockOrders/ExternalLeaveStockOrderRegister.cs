using Mapster;
using MXERP.Application.ExternalLeaveStockOrders.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.ExternalLeaveStockOrders;

/// <summary>
/// 外部出库单映射配置: 把 <see cref="ExternalLeaveStockOrderSummary"/> 的扁平行摊平成 <see cref="ExternalLeaveStockOrderDto"/>
/// <para>门店/公司/销售产品/产品/供应商均由视图按 LEFT JOIN 结果给出标量列; 工序跟踪与审计日志由查询服务批量回填。</para>
/// </summary>
public sealed class ExternalLeaveStockOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<ExternalLeaveStockOrderSummary, ExternalLeaveStockOrderDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Number, src => src.Number)
            .Map(dest => dest.ProductType, src => src.ProductType)
            .Map(dest => dest.StoreId, src => src.StoreId)
            .Map(dest => dest.StoreCode, src => src.StoreCode)
            .Map(dest => dest.StoreName, src => src.StoreName)
            .Map(dest => dest.CustomerGroupId, src => src.CustomerGroupId)
            .Map(dest => dest.CustomerGroupCode, src => src.CustomerGroupCode)
            .Map(dest => dest.CustomerGroupName, src => src.CustomerGroupName)
            .Map(dest => dest.CustomerOrderNumber, src => src.CustomerOrderNumber)
            .Map(dest => dest.CustomerPONumber, src => src.CustomerPONumber)
            .Map(dest => dest.SalesSpuId, src => src.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpuCode)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpuName)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpuDescription)
            .Map(dest => dest.SalesSpuPacketInfo, src => src.SalesSpuPacketInfo)
            .Map(dest => dest.SpuId, src => src.SpuId)
            .Map(dest => dest.SpuCode, src => src.SpuCode)
            .Map(dest => dest.SpuName, src => src.SpuName)
            .Map(dest => dest.SpuDescription, src => src.SpuDescription)
            .Map(dest => dest.SupplierId, src => src.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SupplierCode)
            .Map(dest => dest.SupplierName, src => src.SupplierName)
            .Map(dest => dest.SupplierNumber, src => src.SupplierNumber)
            .Map(dest => dest.OrderOn, src => src.OrderOn)
            .Map(dest => dest.DeliveryOn, src => src.DeliveryOn)
            .Map(dest => dest.OrderQty, src => src.OrderQty)
            .Map(dest => dest.Qty, src => src.Qty)
            .Map(dest => dest.Status, src => src.Status)
            .Map(dest => dest.SongCangKu, src => src.SongCangKu)
            .Map(dest => dest.FaLiao, src => src.FaLiao)
            .Map(dest => dest.KouZhang, src => src.KouZhang)
            .Map(dest => dest.SongBaoZhuang, src => src.SongBaoZhuang)
            .Map(dest => dest.Etc, src => src.Etc)
            .Map(dest => dest.DaMai, src => src.DaMai)
            .Map(dest => dest.HuangYou, src => src.HuangYou)
            .Map(dest => dest.DaYinTiaoMa, src => src.DaYinTiaoMa)
            .Map(dest => dest.HuanJingDai, src => src.HuanJingDai)
            .Map(dest => dest.TieBeiTie, src => src.TieBeiTie)
            .Map(dest => dest.DaBao, src => src.DaBao)
            .Map(dest => dest.ZhuangXiangMingXi, src => src.ZhuangXiangMingXi)
            .Map(dest => dest.ChuHuoJianCha, src => src.ChuHuoJianCha)
            .Map(dest => dest.FengXiang, src => src.FengXiang)
            .Map(dest => dest.Remark, src => src.Remark)
            .Map(dest => dest.IsPrinted, src => src.IsPrinted)
            .Map(dest => dest.PrinterId, src => src.PrinterId)
            .Map(dest => dest.Printer, src => src.Printer)
            .Map(dest => dest.PrintedTime, src => src.PrintedTime)
            .Map(dest => dest.FinisherId, src => src.FinisherId)
            .Map(dest => dest.Finisher, src => src.Finisher)
            .Map(dest => dest.FinishedTime, src => src.FinishedTime)
            .Map(dest => dest.CancelerId, src => src.CancelerId)
            .Map(dest => dest.Canceler, src => src.Canceler)
            .Map(dest => dest.CanceledTime, src => src.CanceledTime)
            .Map(dest => dest.CreatorId, src => src.CreatorId)
            .Map(dest => dest.Creator, src => src.Creator)
            .Map(dest => dest.CreationTime, src => src.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.LastModificationTime)
            .Ignore(dest => dest.ExternalLeaveStockOrderTrackings)
            .Ignore(dest => dest.AuditLogs);

        config
            .ForType<ExternalLeaveStockOrderTrackingSummary, ExternalLeaveStockOrderTrackingDto>()
            .Map(dest => dest.Id, src => src.ExternalLeaveStockOrderTracking.Id)
            .Map(
                dest => dest.ExternalLeaveStockOrderId,
                src => src.ExternalLeaveStockOrderTracking.ExternalLeaveStockOrderId
            )
            .Map(dest => dest.Reason, src => src.ExternalLeaveStockOrderTracking.Reason)
            .Map(dest => dest.WorkStepId, src => src.ExternalLeaveStockOrderTracking.WorkStepId)
            .Map(
                dest => dest.WorkStepName,
                src => src.WorkStep == null ? (string?)null : src.WorkStep.Name
            )
            .Map(dest => dest.EmployeeId, src => src.ExternalLeaveStockOrderTracking.EmployeeId)
            .Map(
                dest => dest.EmployeeName,
                src => src.Employee == null ? (string?)null : src.Employee.Name
            )
            .Map(
                dest => dest.OutDepartmentId,
                src => src.ExternalLeaveStockOrderTracking.OutDepartmentId
            )
            .Map(
                dest => dest.OutDepartmentName,
                src => src.OutDepartment == null ? (string?)null : src.OutDepartment.Name
            )
            .Map(
                dest => dest.InDepartmentId,
                src => src.ExternalLeaveStockOrderTracking.InDepartmentId
            )
            .Map(
                dest => dest.InDepartmentName,
                src => src.InDepartment == null ? (string?)null : src.InDepartment.Name
            )
            .Map(
                dest => dest.CreationTime,
                src => src.ExternalLeaveStockOrderTracking.CreationTime
            );
    }
}
