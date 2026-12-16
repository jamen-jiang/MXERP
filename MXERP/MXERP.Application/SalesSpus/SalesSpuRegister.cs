using Mapster;
using MXERP.Application.SalesSpus.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.SalesSpus;

/// <summary>
/// 销售产品映射配置: 视图投影 -> 响应
/// </summary>
public sealed class SalesSpuRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SalesSpuSummary, SalesSpuDto>()
            .Map(dest => dest.Id, src => src.SalesSpu.Id)
            .Map(dest => dest.ProductType, src => src.SalesSpu.ProductType)
            .Map(dest => dest.CompanyId, src => src.SalesSpu.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.CompanySummary == null ? string.Empty : src.CompanySummary.Company.Code)
            .Map(dest => dest.CompanyName, src => src.CompanySummary == null ? string.Empty : src.CompanySummary.Company.Name)
            .Map(dest => dest.Code, src => src.SalesSpu.Code)
            .Map(dest => dest.Name, src => src.SalesSpu.Name)
            .Map(dest => dest.Description, src => src.SalesSpu.Description)
            .Map(dest => dest.BulkOrderPacketInfo, src => src.SalesSpu.BulkOrderPacketInfo)
            .Map(dest => dest.RetailOrderPacketInfo, src => src.SalesSpu.RetailOrderPacketInfo)
            .Map(dest => dest.Price, src => src.SalesSpu.Price)
            .Map(dest => dest.CurrencyCode, src => src.CompanySummary == null || src.CompanySummary.Currency == null ? string.Empty : src.CompanySummary.Currency.Code)
            .Map(dest => dest.Attributes, src => src.SalesSpu.Attributes)
            .Map(dest => dest.SalesSpuAssignItems, src => src.SalesSpuAssignItemSummarys.OrderBy(x => x.SalesSpuAssignItem.Sequence))
            .Map(dest => dest.SalesSpuWorkSteps, src => src.SalesSpuWorkStepSummarys.OrderBy(x => x.WorkStep == null ? 0 : x.WorkStep.Sequence))
            .Map(dest => dest.SalesSpuRoutings, src => new List<SalesSpuRoutingDto>())
            .Map(dest => dest.AttachmentIds, src => src.AttachmentIds == null ? null : src.AttachmentIds.ToList())
            .Map(dest => dest.MarkingAttachmentIds, src => src.MarkingAttachmentIds == null ? null : src.MarkingAttachmentIds.ToList())
            .Map(dest => dest.CreationTime, src => src.SalesSpu.CreationTime)
            .Map(dest => dest.CreatorId, src => src.SalesSpu.CreatorId)
            .Map(dest => dest.Creator, src => src.SalesSpu.Creator)
            .Map(dest => dest.LastModificationTime, src => src.SalesSpu.LastModificationTime)
            .Map(dest => dest.LastModifierId, src => src.SalesSpu.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.SalesSpu.LastModifier)
            .Ignore(dest => dest.SalesSpuAssignItems)
            .Ignore(dest => dest.SalesSpuWorkSteps);

        config.ForType<SalesSpuAssignItemSummary, SalesSpuAssignItemDto>()
            .Map(dest => dest.Id, src => src.SalesSpuAssignItem.Id)
            .Map(dest => dest.SalesSpuId, src => src.SalesSpuAssignItem.SalesSpuId)
            .Map(dest => dest.Sequence, src => src.SalesSpuAssignItem.Sequence)
            .Map(dest => dest.SpuId, src => src.SalesSpuAssignItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.SpuSummary == null ? string.Empty : src.SpuSummary.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SpuSummary == null ? string.Empty : src.SpuSummary.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SpuSummary == null ? null : src.SpuSummary.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.SpuSummary == null ? (long?)null : src.SpuSummary.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SpuSummary == null || src.SpuSummary.Supplier == null ? null : src.SpuSummary.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.SpuSummary == null || src.SpuSummary.Supplier == null ? null : src.SpuSummary.Supplier.Name)
            .Map(dest => dest.SupplierNumber, src => src.SpuSummary == null || src.SpuSummary.Supplier == null ? null : src.SpuSummary.Supplier.Number)
            .Map(dest => dest.WarehouseId, src => src.SalesSpuAssignItem.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? string.Empty : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? string.Empty : src.Warehouse.Name)
            .Map(dest => dest.IsPriorityCustomized, src => src.SalesSpuAssignItem.IsPriorityCustomized);

        config.ForType<SalesSpuWorkStepSummary, SalesSpuWorkStepDto>()
            .Map(dest => dest.Id, src => src.SalesSpuWorkStep.Id)
            .Map(dest => dest.SalesSpuId, src => src.SalesSpuWorkStep.SalesSpuId)
            .Map(dest => dest.WorkStepId, src => src.SalesSpuWorkStep.WorkStepId)
            .Map(dest => dest.Sequence, src => src.WorkStep == null ? 0 : src.WorkStep.Sequence)
            .Map(dest => dest.WorkStepCode, src => src.WorkStep == null ? string.Empty : src.WorkStep.Code)
            .Map(dest => dest.WorkStepName, src => src.WorkStep == null ? string.Empty : src.WorkStep.Name);
        config.ForType<SalesSpuSpecificInfoSummary, SalesSpuSpecificInfoDto>()
            .Map(dest => dest.SalesSpuId, src => src.SalesSpu.Id)
            .Map(dest => dest.ProductType, src => src.SalesSpu.ProductType)
            .Map(dest => dest.CompanyId, src => src.SalesSpu.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.CompanySummary == null ? string.Empty : src.CompanySummary.Company.Code)
            .Map(dest => dest.CompanyName, src => src.CompanySummary == null ? string.Empty : src.CompanySummary.Company.Name)
            .Map(dest => dest.Code, src => src.SalesSpu.Code)
            .Map(dest => dest.Name, src => src.SalesSpu.Name)
            .Map(dest => dest.Description, src => src.SalesSpu.Description)
            .Map(dest => dest.BulkOrderPacketInfo, src => src.SalesSpu.BulkOrderPacketInfo)
            .Map(dest => dest.RetailOrderPacketInfo, src => src.SalesSpu.RetailOrderPacketInfo)
            .Map(dest => dest.Price, src => src.SalesSpu.Price)
            .Map(dest => dest.CurrencyCode, src => src.CompanySummary == null || src.CompanySummary.Currency == null ? string.Empty : src.CompanySummary.Currency.Code)
            .Map(dest => dest.Attributes, src => src.SalesSpu.Attributes)
            .Map(dest => dest.Sequence, src => src.SalesSpuAssignItem.Sequence)
            .Map(dest => dest.SpuId, src => src.SalesSpuAssignItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.SpuSummary == null ? string.Empty : src.SpuSummary.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SpuSummary == null ? string.Empty : src.SpuSummary.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SpuSummary == null ? null : src.SpuSummary.Spu.Description)
            .Map(dest => dest.WarehouseId, src => src.SalesSpuAssignItem.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? string.Empty : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? string.Empty : src.Warehouse.Name)
            .Map(dest => dest.IsPriorityCustomized, src => src.SalesSpuAssignItem.IsPriorityCustomized)
            .Ignore(dest => dest.SalesSpuWorkSteps);

        config.ForType<SalesSpuRoutingSummary, SalesSpuRoutingDto>()
            .Map(dest => dest.Id, src => src.SalesSpuRouting.Id)
            .Map(dest => dest.SalesSpuId, src => src.SalesSpuRouting.SalesSpuId)
            .Map(dest => dest.SpuId, src => src.SalesSpuRouting.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? string.Empty : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? string.Empty : src.Spu.Name)
            .Map(dest => dest.RoutingId, src => src.SalesSpuRouting.RoutingId)
            .Map(dest => dest.RoutingCode, src => src.Routing == null ? string.Empty : src.Routing.Code)
            .Map(dest => dest.RoutingName, src => src.Routing == null ? string.Empty : src.Routing.Name);
    }
}
