using Mapster;
using MXERP.Application.SalesSpuOtherAssignItems.Queries;
using MXERP.Application.Summarys;
using Snow.DependencyInjection;

using MXERP.Application.SalesSpuOtherAssignItems;

namespace MXERP.Application.Mapster;

/// <summary>
/// 销售产品其他分配项映射配置
/// </summary>
public sealed class SalesSpuOtherAssignItemRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<SalesSpuOtherAssignItemSummary, SalesSpuOtherAssignItemDto>()
            .Map(dto => dto, domain => domain.SalesSpuOtherAssignItem)
            .Map(dto => dto.SalesSpuCode, domain => domain.SalesSpu.Code)
            .Map(dto => dto.SalesSpuName, domain => domain.SalesSpu.Name)
            .Map(dto => dto.SalesSpuDescription, domain => domain.SalesSpu.Description)
            .Map(dto => dto.CustomerGroupId, domain => domain.CustomerGroup.Id)
            .Map(dto => dto.CustomerGroupCode, domain => domain.CustomerGroup.Code)
            .Map(dto => dto.CustomerGroupName, domain => domain.CustomerGroup.Name)
            .Map(dto => dto.SpuCode, domain => domain.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.Spu.Name)
            .Map(dto => dto.SpuDescription, domain => domain.Spu.Description)
            .Map(dto => dto.SupplierId, domain => domain.Supplier.Id)
            .Map(dto => dto.SupplierCode, domain => domain.Supplier.Code)
            .Map(dto => dto.SupplierName, domain => domain.Supplier.Name)
            .Map(dto => dto.WarehouseCode, domain => domain.Warehouse.Code)
            .Map(dto => dto.WarehouseName, domain => domain.Warehouse.Name);
    }
}
