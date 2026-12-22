using Mapster;
using MXERP.Application.PurchaseBatches;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

/// <summary>
/// 采购批次查询视图映射。
/// </summary>
public sealed class PurchaseBatchRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<PurchaseBatchSummary, PurchaseBatchDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.PurchaseBatch)
            .Map(dest => dest.DepartmentCode, src => src.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.Department.Name)
            .Map(dest => dest.StoreCode, src => src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store.Name)
            .Map(dest => dest.CompanyCode, src => src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company.Name)
            .Map(dest => dest.CustomerGroupCode, src => src.CustomerGroup.Code)
            .Map(dest => dest.CustomerGroupName, src => src.CustomerGroup.Name)
            .Map(dest => dest.SalesSpuId, src => src.PurchaseBatchItemSummary.SalesSpu.Id)
            .Map(dest => dest.SalesSpuCode, src => src.PurchaseBatchItemSummary.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.PurchaseBatchItemSummary.SalesSpu.Name)
            .Map(
                dest => dest.SalesSpuDescription,
                src => src.PurchaseBatchItemSummary.SalesSpu.Description
            )
            .Map(
                dest => dest.SkuInfos,
                src => src.PurchaseBatchItemSummarys.OrderBy(x => x.PurchaseBatchItem.Id)
            )
            .Map(dest => dest.AuditLogs, src => src.AuditLogs.OrderByDescending(x => x.Id))
            .Map(dto => dto.RelationId, domain => domain.RelationId)
            .Map(dto => dto.RelationItemId, domain => domain.RelationItemId);

        config
            .ForType<PurchaseBatchItemSummary, PurchaseBatchItemDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto, domain => domain.PurchaseBatchItem)
            .Map(dto => dto.SalesSpuCode, domain => domain.SalesSpu.Code)
            .Map(dto => dto.SalesSpuName, domain => domain.SalesSpu.Name)
            .Map(dto => dto.SalesSpuDescription, domain => domain.SalesSpu.Description)
            .Map(dto => dto.SalesSpuPacketInfo, domain => domain.SalesSpu.BulkOrderPacketInfo)
            .Map(dto => dto.CustomerSpuCode, domain => domain.CustomerSpu.Code)
            .Map(dto => dto.CustomerSpuBagNumber, domain => domain.CustomerSpu.BagNumber)
            .Map(dto => dto.BrandCode, domain => domain.Brand.Code)
            .Map(dto => dto.BrandName, domain => domain.Brand.Name);
    }
}
