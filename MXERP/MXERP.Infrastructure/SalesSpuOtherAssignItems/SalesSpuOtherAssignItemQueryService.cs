using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SalesSpuOtherAssignItems.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.SalesSpuOtherAssignItems;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.SalesSpuOtherAssignItems;

/// <summary>
/// 销售产品其他分配项查询服务实现
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class SalesSpuOtherAssignItemQueryService : ISalesSpuOtherAssignItemQueryService
{
    private readonly IReadOnlyRepository<SalesSpuOtherAssignItem> _assignItems;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpus;
    private readonly IReadOnlyRepository<Company> _companies;
    private readonly IReadOnlyRepository<Spu> _spus;
    private readonly IReadOnlyRepository<Supplier> _suppliers;
    private readonly IReadOnlyRepository<Warehouse> _warehouses;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="assignItems">销售产品其他分配项仓储</param>
    /// <param name="salesSpus">销售产品仓储</param>
    /// <param name="companies">公司仓储</param>
    /// <param name="spus">产品仓储</param>
    /// <param name="suppliers">供应商仓储</param>
    /// <param name="warehouses">仓库仓储</param>
    public SalesSpuOtherAssignItemQueryService(IReadOnlyRepository<SalesSpuOtherAssignItem> assignItems, IReadOnlyRepository<SalesSpu> salesSpus, IReadOnlyRepository<Company> companies, IReadOnlyRepository<Spu> spus, IReadOnlyRepository<Supplier> suppliers, IReadOnlyRepository<Warehouse> warehouses)
    {
        _assignItems = assignItems;
        _salesSpus = salesSpus;
        _companies = companies;
        _spus = spus;
        _suppliers = suppliers;
        _warehouses = warehouses;
    }

    /// <inheritdoc />
    public async Task<SalesSpuOtherAssignItemDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<SalesSpuOtherAssignItemJoinShape> queryable = await BuildJoinQueryAsync();
        return await queryable
            .Where(x => x.SalesSpuOtherAssignItem.Id == id)
            .ProjectToType<SalesSpuOtherAssignItemDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SalesSpuOtherAssignItemDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<SalesSpuOtherAssignItemJoinShape> queryable = await BuildJoinQueryAsync();
        return await queryable
            .OrderByDescending(x => x.SalesSpuOtherAssignItem.CreationTime)
            .ThenByDescending(x => x.SalesSpuOtherAssignItem.Id)
            .ProjectToType<SalesSpuOtherAssignItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SalesSpuOtherAssignItemDto>> GetPageAsync(GetPageSalesSpuOtherAssignItemsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SalesSpuOtherAssignItemJoinShape> queryable = await BuildJoinQueryAsync();
        queryable = queryable.Where(x => x.SalesSpu != null && x.SalesSpu.ProductType == nameof(ProductTypeEnum.EndProduct));

        if (query.CompanyId.HasValue && query.CompanyId.Value > 0)
        {
            long companyId = query.CompanyId.Value;
            queryable = queryable.Where(x => x.SalesSpu != null && x.SalesSpu.CompanyId == companyId);
        }

        if (!string.IsNullOrWhiteSpace(query.SalesSpuCode))
        {
            string salesSpuCode = query.SalesSpuCode;
            queryable = queryable.Where(x => x.SalesSpu != null && x.SalesSpu.Code.Contains(salesSpuCode));
        }

        if (!string.IsNullOrWhiteSpace(query.Coating))
        {
            string coating = query.Coating;
            queryable = queryable.Where(x => x.SalesSpuOtherAssignItem.Coating == coating);
        }

        if (query.SpuId.HasValue && query.SpuId.Value > 0)
        {
            long spuId = query.SpuId.Value;
            queryable = queryable.Where(x => x.SalesSpuOtherAssignItem.SpuId == spuId);
        }

        if (query.WarehouseId.HasValue && query.WarehouseId.Value > 0)
        {
            long warehouseId = query.WarehouseId.Value;
            queryable = queryable.Where(x => x.SalesSpuOtherAssignItem.WarehouseId == warehouseId);
        }

        int totalCount = await queryable.CountAsync(cancellationToken);
        List<SalesSpuOtherAssignItemDto> items = await queryable
            .OrderByDescending(x => x.SalesSpuOtherAssignItem.CreationTime)
            .ThenByDescending(x => x.SalesSpuOtherAssignItem.Id)
            .PageBy(query)
            .ProjectToType<SalesSpuOtherAssignItemDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SalesSpuOtherAssignItemDto>(totalCount, items);
    }

    private async Task<IQueryable<SalesSpuOtherAssignItemJoinShape>> BuildJoinQueryAsync()
    {
        IQueryable<SalesSpuOtherAssignItem> assignItems = await _assignItems.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpus = await _salesSpus.GetQueryableAsync();
        IQueryable<Company> companies = await _companies.GetQueryableAsync();
        IQueryable<Spu> spus = await _spus.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _suppliers.GetQueryableAsync();
        IQueryable<Warehouse> warehouses = await _warehouses.GetQueryableAsync();

        return from assignItem in assignItems.AsNoTracking()
               join salesSpu in salesSpus on assignItem.SalesSpuId equals salesSpu.Id into salesSpuJoin
               from salesSpu in salesSpuJoin.DefaultIfEmpty()
               join company in companies on (long?)salesSpu.CompanyId equals company.Id into companyJoin
               from company in companyJoin.DefaultIfEmpty()
               join spu in spus on assignItem.SpuId equals spu.Id into spuJoin
               from spu in spuJoin.DefaultIfEmpty()
               join supplier in suppliers on (long?)spu.SupplierId equals supplier.Id into supplierJoin
               from supplier in supplierJoin.DefaultIfEmpty()
               join warehouse in warehouses on assignItem.WarehouseId equals warehouse.Id into warehouseJoin
               from warehouse in warehouseJoin.DefaultIfEmpty()
               select new SalesSpuOtherAssignItemJoinShape
               {
                   SalesSpuOtherAssignItem = assignItem,
                   SalesSpu = salesSpu,
                   Company = company,
                   Spu = spu,
                   Supplier = supplier,
                   Warehouse = warehouse
               };
    }
}
