using Mapster;
using MXERP.Application.LeaveWarehouseOrders;
using MXERP.Application.LeaveWarehouseOrders.Queries;
using MXERP.Application.LeaveWarehouseOrderItems.Queries;
using MXERP.Application.Summarys;
using Snow.DependencyInjection;

namespace MXERP.Application.Mapster;

/// <summary>
/// 出仓单映射配置: 对齐 Java 侧 Mapper 的列到字段映射
/// </summary>
public sealed class LeaveWarehouseOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<LeaveWarehouseOrderSummary, LeaveWarehouseOrderDto>()
            .Map(dest => dest, src => src.LeaveWarehouseOrder)
            .Map(dest => dest.CustomerGroupCode, src => src.CustomerGroup.Code)
            .Map(dest => dest.CustomerGroupName, src => src.CustomerGroup.Name)
            .Map(dest => dest.CustomerGroupAddress, src => src.CustomerGroup.Address)
            .Map(dest => dest.CustomerGroupPayMode, src => src.CustomerGroup.PayMode)
            .Map(dest => dest.SendCompanyCode, src => src.SendCompany.Code)
            .Map(dest => dest.SendCompanyName, src => src.SendCompany.Name)
            .Map(dest => dest.DeliveryCompanyCode, src => src.DeliveryCompany.Code)
            .Map(dest => dest.DeliveryCompanyName, src => src.DeliveryCompany.Name);

        config
            .ForType<LeaveWarehouseOrderItemSummary, LeaveWarehouseOrderItemDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.LeaveWarehouseOrderItem)
            .Map(dest => dest.RelationType, src => src.LeaveStockBatch.RelationType)
            .Map(dest => dest.RelationId, src => src.LeaveStockBatch.RelationId)
            .Map(dest => dest.RelationNumber, src => src.LeaveStockBatch.RelationNumber)
            .Map(
                dest => dest.RelationCustomerOrderNumber,
                src => src.LeaveStockBatch.RelationCustomerOrderNumber
            )
            .Map(
                dest => dest.RelationCustomerPONumber,
                src => src.LeaveStockBatch.RelationCustomerPONumber
            )
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu.Name)
            .Map(dest => dest.SpuCode, src => src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu.Name)
            .Map(dest => dest.CurrencyCode, src => src.Currency.Code)
            .Map(dest => dest.WarehouseId, src => src.LeaveWarehouseOrderItem.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse.Name);

        config
            .ForType<LeaveWarehouseOrderItemExpandedSummary, LeaveWarehouseOrderItemExpandedDto>()
            .Map(dest => dest, src => src.LeaveWarehouseOrderItem)
            .Map(dto => dto.RelationType, domain => domain.LeaveStockBatch.RelationType)
            .Map(dto => dto.RelationId, domain => domain.LeaveStockBatch.RelationId)
            .Map(dto => dto.RelationNumber, domain => domain.LeaveStockBatch.RelationNumber)
            .Map(
                dto => dto.RelationCustomerOrderNumber,
                domain => domain.LeaveStockBatch.RelationCustomerOrderNumber
            )
            .Map(
                dto => dto.RelationCustomerPONumber,
                domain => domain.LeaveStockBatch.RelationCustomerPONumber
            )
            .Map(dto => dto.SalesSpuCode, domain => domain.SalesSpu.Code)
            .Map(dto => dto.SalesSpuName, domain => domain.SalesSpu.Name)
            .Map(dto => dto.SpuCode, domain => domain.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.Spu.Name)
            .Map(dto => dto.ProductType, domain => domain.LeaveWarehouseOrder.ProductType)
            .Map(dto => dto.Type, domain => domain.LeaveWarehouseOrder.Type)
            .Map(dto => dto.Number, domain => domain.LeaveWarehouseOrder.Number)
            .Map(dto => dto.IsPrinted, domain => domain.LeaveWarehouseOrder.IsPrinted)
            .Map(dto => dto.PrinterId, domain => domain.LeaveWarehouseOrder.PrinterId)
            .Map(dto => dto.Printer, domain => domain.LeaveWarehouseOrder.Printer)
            .Map(dto => dto.PrintedTime, domain => domain.LeaveWarehouseOrder.PrintedTime)
            .Map(dto => dto.CreatorId, domain => domain.LeaveWarehouseOrder.CreatorId)
            .Map(dto => dto.Creator, domain => domain.LeaveWarehouseOrder.Creator)
            .Map(dto => dto.CreationTime, domain => domain.LeaveWarehouseOrder.CreationTime)
            .Map(dto => dto.LastModifierId, domain => domain.LeaveWarehouseOrder.LastModifierId)
            .Map(dto => dto.LastModifier, domain => domain.LeaveWarehouseOrder.LastModifier)
            .Map(
                dto => dto.LastModificationTime,
                domain => domain.LeaveWarehouseOrder.LastModificationTime
            )
            .Map(dto => dto.CustomerGroupCode, domain => domain.CustomerGroup.Code)
            .Map(dto => dto.CustomerGroupName, domain => domain.CustomerGroup.Name)
            .Map(dto => dto.CurrencyCode, domain => domain.Currency.Code)
            .Map(dto => dto.WarehouseId, domain => domain.LeaveWarehouseOrderItem.WarehouseId)
            .Map(dto => dto.WarehouseCode, domain => domain.Warehouse.Code)
            .Map(dto => dto.WarehouseName, domain => domain.Warehouse.Name)
            .Map(dto => dto.SendCompanyCode, domain => domain.SendCompany.Code)
            .Map(dto => dto.SendCompanyName, domain => domain.SendCompany.Name)
            .Map(dto => dto.Sender, domain => domain.LeaveWarehouseOrder.Sender)
            .Map(dto => dto.SenderTelephone, domain => domain.LeaveWarehouseOrder.SenderTelephone)
            .Map(dto => dto.SendArea, domain => domain.LeaveWarehouseOrder.SendArea)
            .Map(dto => dto.SendAddress, domain => domain.LeaveWarehouseOrder.SendAddress)
            .Map(dto => dto.DeliveryCompanyCode, domain => domain.DeliveryCompany.Code)
            .Map(dto => dto.DeliveryCompanyName, domain => domain.DeliveryCompany.Name)
            .Map(dto => dto.Deliveryer, domain => domain.LeaveWarehouseOrder.Deliveryer)
            .Map(
                dto => dto.DeliveryerTelephone,
                domain => domain.LeaveWarehouseOrder.DeliveryerTelephone
            )
            .Map(dto => dto.DeliveryArea, domain => domain.LeaveWarehouseOrder.DeliveryArea)
            .Map(dto => dto.DeliveryAddress, domain => domain.LeaveWarehouseOrder.DeliveryAddress);

        config
            .ForType<LeaveWarehouseOrderItemExpandedSummary, StatementItemBillDto>()
            .Map(dest => dest.LeaveWarehouseOrderId, src => src.LeaveWarehouseOrder.Id)
            .Map(dest => dest.Number, src => src.LeaveWarehouseOrder.Number)
            .Map(
                dest => dest.LeaveStockBatchId,
                src => src.LeaveWarehouseOrderItem.LeaveStockBatchId
            )
            .Map(
                dest => dest.LeaveStockBatchNumber,
                src => src.LeaveWarehouseOrderItem.LeaveStockBatchNumber
            )
            .Map(dest => dest.RelationType, src => src.LeaveStockBatch.RelationType)
            .Map(dest => dest.RelationId, src => src.LeaveStockBatch.RelationId)
            .Map(dest => dest.RelationNumber, src => src.LeaveStockBatch.RelationNumber)
            .Map(
                dest => dest.RelationCustomerOrderNumber,
                src => src.LeaveStockBatch.RelationCustomerOrderNumber
            )
            .Map(
                dest => dest.RelationCustomerPONumber,
                src => src.LeaveStockBatch.RelationCustomerPONumber
            )
            .Map(dest => dest.SalesSpuId, src => src.LeaveWarehouseOrderItem.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu.Name)
            .Map(dest => dest.SpuId, src => src.LeaveWarehouseOrderItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu.Name)
            .Map(dest => dest.Qty, src => src.LeaveWarehouseOrderItem.Qty)
            .Map(dest => dest.Price, src => src.LeaveWarehouseOrderItem.Price)
            .Map(dest => dest.CurrencyCode, src => src.Currency.Code);
    }
}
