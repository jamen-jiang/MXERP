using Mapster;
using MXERP.Application.LeaveWarehouseOrders.Queries;
using MXERP.Application.Views;
using Snow.DependencyInjection;

namespace MXERP.Application.LeaveWarehouseOrders;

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
            .Map(dest => dest.Id, src => src.LeaveWarehouseOrder.Id)
            .Map(dest => dest.ProductType, src => src.LeaveWarehouseOrder.ProductType)
            .Map(dest => dest.Type, src => src.LeaveWarehouseOrder.Type)
            .Map(dest => dest.Number, src => src.LeaveWarehouseOrder.Number)
            .Map(dest => dest.CompanyId, src => src.LeaveWarehouseOrder.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? null : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? null : src.Company.Name)
            .Map(
                dest => dest.CompanyBillingAddress,
                src => src.Company == null ? null : src.Company.BillingAddress
            )
            .Map(dest => dest.SendCompanyId, src => src.LeaveWarehouseOrder.SendCompanyId)
            .Map(
                dest => dest.SendCompanyCode,
                src => src.SendCompany == null ? null : src.SendCompany.Code
            )
            .Map(
                dest => dest.SendCompanyName,
                src => src.SendCompany == null ? null : src.SendCompany.Name
            )
            .Map(dest => dest.Sender, src => src.LeaveWarehouseOrder.Sender)
            .Map(dest => dest.SenderTelephone, src => src.LeaveWarehouseOrder.SenderTelephone)
            .Map(dest => dest.SendArea, src => src.LeaveWarehouseOrder.SendArea)
            .Map(dest => dest.SendAddress, src => src.LeaveWarehouseOrder.SendAddress)
            .Map(dest => dest.DeliveryCompanyId, src => src.LeaveWarehouseOrder.DeliveryCompanyId)
            .Map(
                dest => dest.DeliveryCompanyCode,
                src => src.DeliveryCompany == null ? null : src.DeliveryCompany.Code
            )
            .Map(
                dest => dest.DeliveryCompanyName,
                src => src.DeliveryCompany == null ? null : src.DeliveryCompany.Name
            )
            .Map(dest => dest.Deliveryer, src => src.LeaveWarehouseOrder.Deliveryer)
            .Map(
                dest => dest.DeliveryerTelephone,
                src => src.LeaveWarehouseOrder.DeliveryerTelephone
            )
            .Map(dest => dest.DeliveryArea, src => src.LeaveWarehouseOrder.DeliveryArea)
            .Map(dest => dest.DeliveryAddress, src => src.LeaveWarehouseOrder.DeliveryAddress)
            .Map(dest => dest.Qty, src => src.LeaveWarehouseOrder.Qty)
            .Map(dest => dest.Money, src => src.LeaveWarehouseOrder.Money)
            .Map(dest => dest.IsPrinted, src => src.LeaveWarehouseOrder.IsPrinted)
            .Map(dest => dest.PrinterId, src => src.LeaveWarehouseOrder.PrinterId)
            .Map(dest => dest.Printer, src => src.LeaveWarehouseOrder.Printer)
            .Map(dest => dest.PrintedTime, src => src.LeaveWarehouseOrder.PrintedTime)
            .Map(dest => dest.CreatorId, src => src.LeaveWarehouseOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.LeaveWarehouseOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.LeaveWarehouseOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.LeaveWarehouseOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.LeaveWarehouseOrder.LastModifier)
            .Map(
                dest => dest.LastModificationTime,
                src => src.LeaveWarehouseOrder.LastModificationTime
            )
            .Map(
                dest => dest.LeaveWarehouseOrderItems,
                src => src.LeaveWarehouseOrderItemSummarys.OrderBy(x => x.LeaveWarehouseOrderItem.Id)
            )
            .Ignore(dest => dest.AuditLogs);

        config
            .ForType<LeaveWarehouseOrderItemSummary, LeaveWarehouseOrderItemDto>()
            .Map(dest => dest.Id, src => src.LeaveWarehouseOrderItem.Id)
            .Map(
                dest => dest.LeaveWarehouseOrderId,
                src => src.LeaveWarehouseOrderItem.LeaveWarehouseOrderId
            )
            .Map(
                dest => dest.LeaveStockBatchId,
                src => src.LeaveWarehouseOrderItem.LeaveStockBatchId
            )
            .Map(
                dest => dest.LeaveStockBatchNumber,
                src => src.LeaveWarehouseOrderItem.LeaveStockBatchNumber
            )
            .Map(
                dest => dest.RelationType,
                src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationType
            )
            .Map(
                dest => dest.RelationId,
                src => src.LeaveStockBatch == null ? (long?)null : src.LeaveStockBatch.RelationId
            )
            .Map(
                dest => dest.RelationNumber,
                src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationNumber
            )
            .Map(
                dest => dest.RelationCustomerOrderNumber,
                src =>
                    src.LeaveStockBatch == null
                        ? null
                        : src.LeaveStockBatch.RelationCustomerOrderNumber
            )
            .Map(
                dest => dest.RelationCustomerPONumber,
                src =>
                    src.LeaveStockBatch == null
                        ? null
                        : src.LeaveStockBatch.RelationCustomerPONumber
            )
            .Map(dest => dest.SalesSpuId, src => src.LeaveWarehouseOrderItem.SalesSpuId)
            .Map(
                dest => dest.SalesSpuCode,
                src =>
                    src.SalesSpu == null
                        ? src.LeaveWarehouseOrderItem.SalesSpuCode
                        : src.SalesSpu.Code
            )
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SpuId, src => src.LeaveWarehouseOrderItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.Qty, src => src.LeaveWarehouseOrderItem.Qty)
            .Map(dest => dest.Price, src => src.LeaveWarehouseOrderItem.Price)
            .Map(dest => dest.CurrencyCode, src => src.Currency == null ? null : src.Currency.Code)
            .Map(dest => dest.Remark, src => src.LeaveWarehouseOrderItem.Remark);

        config
            .ForType<LeaveWarehouseOrderItemExpandedSummary, LeaveWarehouseOrderItemQueryDto>()
            .Map(dest => dest.Id, src => src.LeaveWarehouseOrderItem.Id)
            .Map(
                dest => dest.LeaveWarehouseOrderId,
                src => src.LeaveWarehouseOrder == null ? 0L : src.LeaveWarehouseOrder.Id
            )
            .Map(
                dest => dest.ProductType,
                src =>
                    src.LeaveWarehouseOrder == null
                        ? string.Empty
                        : src.LeaveWarehouseOrder.ProductType
            )
            .Map(
                dest => dest.Type,
                src => src.LeaveWarehouseOrder == null ? string.Empty : src.LeaveWarehouseOrder.Type
            )
            .Map(
                dest => dest.Number,
                src =>
                    src.LeaveWarehouseOrder == null ? string.Empty : src.LeaveWarehouseOrder.Number
            )
            .Map(
                dest => dest.LeaveStockBatchId,
                src => src.LeaveWarehouseOrderItem.LeaveStockBatchId
            )
            .Map(
                dest => dest.LeaveStockBatchNumber,
                src => src.LeaveWarehouseOrderItem.LeaveStockBatchNumber
            )
            .Map(
                dest => dest.RelationType,
                src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationType
            )
            .Map(
                dest => dest.RelationId,
                src => src.LeaveStockBatch == null ? (long?)null : src.LeaveStockBatch.RelationId
            )
            .Map(
                dest => dest.RelationNumber,
                src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationNumber
            )
            .Map(
                dest => dest.RelationCustomerOrderNumber,
                src =>
                    src.LeaveStockBatch == null
                        ? null
                        : src.LeaveStockBatch.RelationCustomerOrderNumber
            )
            .Map(
                dest => dest.RelationCustomerPONumber,
                src =>
                    src.LeaveStockBatch == null
                        ? null
                        : src.LeaveStockBatch.RelationCustomerPONumber
            )
            .Map(
                dest => dest.CompanyId,
                src => src.LeaveWarehouseOrder == null ? 0L : src.LeaveWarehouseOrder.CompanyId
            )
            .Map(dest => dest.CompanyCode, src => src.Company == null ? null : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? null : src.Company.Name)
            .Map(
                dest => dest.SendCompanyId,
                src => src.LeaveWarehouseOrder == null ? 0L : src.LeaveWarehouseOrder.SendCompanyId
            )
            .Map(
                dest => dest.SendCompanyCode,
                src => src.SendCompany == null ? null : src.SendCompany.Code
            )
            .Map(
                dest => dest.SendCompanyName,
                src => src.SendCompany == null ? null : src.SendCompany.Name
            )
            .Map(
                dest => dest.Sender,
                src => src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.Sender
            )
            .Map(
                dest => dest.SenderTelephone,
                src =>
                    src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.SenderTelephone
            )
            .Map(
                dest => dest.SendArea,
                src => src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.SendArea
            )
            .Map(
                dest => dest.SendAddress,
                src => src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.SendAddress
            )
            .Map(
                dest => dest.DeliveryCompanyId,
                src =>
                    src.LeaveWarehouseOrder == null ? 0L : src.LeaveWarehouseOrder.DeliveryCompanyId
            )
            .Map(
                dest => dest.DeliveryCompanyCode,
                src => src.DeliveryCompany == null ? null : src.DeliveryCompany.Code
            )
            .Map(
                dest => dest.DeliveryCompanyName,
                src => src.DeliveryCompany == null ? null : src.DeliveryCompany.Name
            )
            .Map(
                dest => dest.Deliveryer,
                src => src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.Deliveryer
            )
            .Map(
                dest => dest.DeliveryerTelephone,
                src =>
                    src.LeaveWarehouseOrder == null
                        ? null
                        : src.LeaveWarehouseOrder.DeliveryerTelephone
            )
            .Map(
                dest => dest.DeliveryArea,
                src => src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.DeliveryArea
            )
            .Map(
                dest => dest.DeliveryAddress,
                src =>
                    src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.DeliveryAddress
            )
            .Map(dest => dest.SalesSpuId, src => src.LeaveWarehouseOrderItem.SalesSpuId)
            .Map(
                dest => dest.SalesSpuCode,
                src =>
                    src.SalesSpu == null
                        ? src.LeaveWarehouseOrderItem.SalesSpuCode
                        : src.SalesSpu.Code
            )
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SpuId, src => src.LeaveWarehouseOrderItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.Qty, src => src.LeaveWarehouseOrderItem.Qty)
            .Map(dest => dest.Price, src => src.LeaveWarehouseOrderItem.Price)
            .Map(dest => dest.CurrencyCode, src => src.Currency == null ? null : src.Currency.Code)
            .Map(
                dest => dest.IsPrinted,
                src => src.LeaveWarehouseOrder != null && src.LeaveWarehouseOrder.IsPrinted
            )
            .Map(dest => dest.Remark, src => src.LeaveWarehouseOrderItem.Remark)
            .Map(
                dest => dest.PrinterId,
                src => src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.PrinterId
            )
            .Map(
                dest => dest.Printer,
                src => src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.Printer
            )
            .Map(
                dest => dest.PrintedTime,
                src => src.LeaveWarehouseOrder == null ? null : src.LeaveWarehouseOrder.PrintedTime
            )
            .Map(
                dest => dest.CreationTime,
                src =>
                    src.LeaveWarehouseOrder == null ? default : src.LeaveWarehouseOrder.CreationTime
            )
            .Map(
                dest => dest.Creator,
                src =>
                    src.LeaveWarehouseOrder == null ? string.Empty : src.LeaveWarehouseOrder.Creator
            );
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
            .Map(
                dest => dest.RelationType,
                src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationType
            )
            .Map(
                dest => dest.RelationId,
                src => src.LeaveStockBatch == null ? (long?)null : src.LeaveStockBatch.RelationId
            )
            .Map(
                dest => dest.RelationNumber,
                src => src.LeaveStockBatch == null ? null : src.LeaveStockBatch.RelationNumber
            )
            .Map(
                dest => dest.RelationCustomerOrderNumber,
                src =>
                    src.LeaveStockBatch == null
                        ? null
                        : src.LeaveStockBatch.RelationCustomerOrderNumber
            )
            .Map(
                dest => dest.RelationCustomerPONumber,
                src =>
                    src.LeaveStockBatch == null
                        ? null
                        : src.LeaveStockBatch.RelationCustomerPONumber
            )
            .Map(dest => dest.SalesSpuId, src => src.LeaveWarehouseOrderItem.SalesSpuId)
            .Map(
                dest => dest.SalesSpuCode,
                src =>
                    src.SalesSpu == null
                        ? src.LeaveWarehouseOrderItem.SalesSpuCode
                        : src.SalesSpu.Code
            )
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SpuId, src => src.LeaveWarehouseOrderItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.Qty, src => src.LeaveWarehouseOrderItem.Qty)
            .Map(dest => dest.Price, src => src.LeaveWarehouseOrderItem.Price)
            .Map(dest => dest.CurrencyCode, src => src.Currency == null ? null : src.Currency.Code);
    }
}
