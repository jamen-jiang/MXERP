using Mapster;
using MXERP.Application.SemiProductRequisitions.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请 Summary 与查询响应映射。
/// </summary>
public sealed class SemiProductRequisitionRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SemiProductRequisitionSummary, SemiProductRequisitionDto>()
            .Map(dest => dest, src => src.SemiProductRequisition)
            .Map(dest => dest.SalesForecastNumber, src => src.SemiProductRequisition.SalesForecastNumber ?? (src.SalesForecast == null ? null : src.SalesForecast.Number))
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? string.Empty : src.Department.Code)
            .Map(dest => dest.DepartmentNumberCode, src => src.Department == null ? null : src.Department.NumberCode)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? string.Empty : src.Department.Name)
            .Map(dest => dest.CustomerCode, src => src.CustomerGroup == null ? null : src.CustomerGroup.Code)
            .Map(dest => dest.CustomerName, src => src.CustomerGroup == null ? null : src.CustomerGroup.Name)
            .Map(dest => dest.Qty, src => src.SemiProductRequisitionItemSummarys.Sum(x => x.SemiProductRequisitionItem.Qty))
            .Map(dest => dest.ForecastQty, src => src.SemiProductRequisitionItemSummarys.Sum(x => x.SemiProductRequisitionItem.ForecastQty))
            .Map(dest => dest.Items, src => src.SemiProductRequisitionItemSummarys);

        config.ForType<SemiProductRequisitionItemSummary, SemiProductRequisitionItemDto>()
            .Map(dest => dest, src => src.SemiProductRequisitionItem)
            .Map(dest => dest.Qty, src => src.SemiProductRequisitionItemSkuSummarys.Sum(x => x.SemiProductRequisitionItemSku.Qty))
            .Map(dest => dest.Skus, src => src.SemiProductRequisitionItemSkuSummarys);

        config.ForType<SemiProductRequisitionItemSkuSummary, SemiProductRequisitionItemSkuDto>()
            .Map(dest => dest, src => src.SemiProductRequisitionItemSku)
            .Map(dest => dest.Diameter, src => src.SemiProductRequisitionItemSku.SpecAttributes == null ? 0 : src.SemiProductRequisitionItemSku.SpecAttributes.Diameter)
            .Map(dest => dest.Base, src => src.SemiProductRequisitionItemSku.SpecAttributes == null ? 0 : src.SemiProductRequisitionItemSku.SpecAttributes.Base)
            .Map(dest => dest.Add, src => src.SemiProductRequisitionItemSku.SpecAttributes == null ? 0 : src.SemiProductRequisitionItemSku.SpecAttributes.Add)
            .Map(dest => dest.EyeType, src => src.SemiProductRequisitionItemSku.SpecAttributes == null ? null : src.SemiProductRequisitionItemSku.SpecAttributes.EyeType)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? null : src.Supplier.Name);
    }
}
