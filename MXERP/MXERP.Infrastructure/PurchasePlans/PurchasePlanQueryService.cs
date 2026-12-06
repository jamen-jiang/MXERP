using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.PurchasePlans.Queries;
using MXERP.Domain.Brands;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Departments;
using MXERP.Domain.PurchasePlans;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.PurchasePlans;

/// <summary>
/// 采购计划查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 PurchasePlanQueryMapper + PurchasePlanItemQueryMapper。
/// 采购计划要摊平部门/门店/公司, 采购计划项要摊平客人产品/品牌/销售产品/产品/供应商/仓库;
/// 关联摊平与空值兜底都写在 <see cref="MXERP.Application.PurchasePlans.PurchasePlanMappingProfile"/> 里,
/// 这里只组合具名的 <see cref="PurchasePlanJoinShape"/> / <see cref="PurchasePlanItemJoinShape"/> 再 ProjectToType。
/// <para>子集合(采购计划项)按 Java 的做法先查主表再批量查子表回填, 不放进同一条 SQL:
/// 主表是"按关联项查一条/按关联Id查一批", 子表用 Id 集合过滤即可, 避免集合展开导致行数放大。</para>
/// <para>Java 侧两个 select 都没有 ORDER BY, 这里为了结果稳定补了主表按 Id、子表按 Id 的排序。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class PurchasePlanQueryService : IPurchasePlanQueryService
{
    private readonly IReadOnlyRepository<PurchasePlan> _purchasePlanRepository;
    private readonly IReadOnlyRepository<PurchasePlanItem> _purchasePlanItemRepository;
    private readonly IReadOnlyRepository<Department> _departmentRepository;
    private readonly IReadOnlyRepository<Store> _storeRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<CustomerSpu> _customerSpuRepository;
    private readonly IReadOnlyRepository<Brand> _brandRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchasePlanRepository">采购计划仓储</param>
    /// <param name="purchasePlanItemRepository">采购计划项仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    /// <param name="brandRepository">品牌仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    public PurchasePlanQueryService(
        IReadOnlyRepository<PurchasePlan> purchasePlanRepository,
        IReadOnlyRepository<PurchasePlanItem> purchasePlanItemRepository,
        IReadOnlyRepository<Department> departmentRepository,
        IReadOnlyRepository<Store> storeRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<CustomerSpu> customerSpuRepository,
        IReadOnlyRepository<Brand> brandRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository)
    {
        _purchasePlanRepository = purchasePlanRepository;
        _purchasePlanItemRepository = purchasePlanItemRepository;
        _departmentRepository = departmentRepository;
        _storeRepository = storeRepository;
        _companyRepository = companyRepository;
        _customerSpuRepository = customerSpuRepository;
        _brandRepository = brandRepository;
        _salesSpuRepository = salesSpuRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
    }

    /// <inheritdoc />
    public async Task<PurchasePlanDto?> GetByRelationItemIdAsync(string relationType, long relationItemId, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchasePlan> queryable = await _purchasePlanRepository.GetQueryableAsync();

        List<PurchasePlanDto> list = await ProjectAsync(
            queryable.Where(x => x.RelationType == relationType && x.RelationItemId == relationItemId),
            cancellationToken
        );

        return list.Count == 0 ? null : list[0];
    }

    /// <inheritdoc />
    public async Task<List<PurchasePlanDto>> GetListByRelationIdAsync(string relationType, long relationId, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchasePlan> queryable = await _purchasePlanRepository.GetQueryableAsync();

        return await ProjectAsync(
            queryable.Where(x => x.RelationType == relationType && x.RelationId == relationId),
            cancellationToken
        );
    }

    /// <summary>
    /// 采购计划主体(左连部门/门店/公司) + 采购计划项(左连客人产品/品牌/销售产品/产品/供应商/仓库)
    /// </summary>
    private async Task<List<PurchasePlanDto>> ProjectAsync(IQueryable<PurchasePlan> queryable, CancellationToken cancellationToken)
    {
        List<PurchasePlanDto> list = await (await BuildQueryAsync(queryable))
            .ProjectToType<PurchasePlanDto>()
            .ToListAsync(cancellationToken);

        if (list.Count == 0)
        {
            return list;
        }

        List<long> ids = list.Select(x => x.Id).ToList();
        IQueryable<PurchasePlanItem> items = (await _purchasePlanItemRepository.GetQueryableAsync())
            .Where(x => x.PurchasePlanId.HasValue && ids.Contains(x.PurchasePlanId.Value));

        List<PurchasePlanItemDto> itemList = await (await BuildItemQueryAsync(items))
            .ProjectToType<PurchasePlanItemDto>()
            .ToListAsync(cancellationToken);

        ILookup<long?, PurchasePlanItemDto> lookup = itemList.ToLookup(x => x.PurchasePlanId);

        foreach (PurchasePlanDto plan in list)
        {
            plan.SkuInfos = lookup[plan.Id].ToList();
        }

        return list;
    }

    /// <summary>
    /// 采购计划主体中间形状: 左连接部门/门店/公司, 与 Java 的 From 片段一致
    /// </summary>
    private async Task<IQueryable<PurchasePlanJoinShape>> BuildQueryAsync(IQueryable<PurchasePlan> queryable)
    {
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();
        IQueryable<Store> stores = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        return from plan in queryable
               join department in departments on plan.DepartmentId equals (long?)department.Id into departmentGroup
               from department in departmentGroup.DefaultIfEmpty()
               join store in stores on plan.StoreId equals (long?)store.Id into storeGroup
               from store in storeGroup.DefaultIfEmpty()
               join company in companies on plan.CompanyId equals (long?)company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               orderby plan.Id
               select new PurchasePlanJoinShape
               {
                   Plan = plan,
                   Department = department,
                   Store = store,
                   Company = company,
               };
    }

    /// <summary>
    /// 采购计划项中间形状: 左连接客人产品/品牌/销售产品/产品/供应商/仓库, 与 Java 的 From 片段一致
    /// </summary>
    private async Task<IQueryable<PurchasePlanItemJoinShape>> BuildItemQueryAsync(IQueryable<PurchasePlanItem> queryable)
    {
        IQueryable<CustomerSpu> customerSpus = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Brand> brands = await _brandRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpus = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouses = await _warehouseRepository.GetQueryableAsync();

        return from item in queryable
               join customerSpu in customerSpus on item.CustomerSpuId equals (long?)customerSpu.Id into customerSpuGroup
               from customerSpu in customerSpuGroup.DefaultIfEmpty()
               join brand in brands on (customerSpu == null ? null : (long?)customerSpu.BrandId) equals (long?)brand.Id into brandGroup
               from brand in brandGroup.DefaultIfEmpty()
               join salesSpu in salesSpus on item.SalesSpuId equals (long?)salesSpu.Id into salesSpuGroup
               from salesSpu in salesSpuGroup.DefaultIfEmpty()
               join spu in spus on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join supplier in suppliers on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               join warehouse in warehouses on item.WarehouseId equals warehouse.Id into warehouseGroup
               from warehouse in warehouseGroup.DefaultIfEmpty()
               orderby item.Id
               select new PurchasePlanItemJoinShape
               {
                   Item = item,
                   CustomerSpu = customerSpu,
                   Brand = brand,
                   SalesSpu = salesSpu,
                   Spu = spu,
                   Supplier = supplier,
                   Warehouse = warehouse,
               };
    }
}

