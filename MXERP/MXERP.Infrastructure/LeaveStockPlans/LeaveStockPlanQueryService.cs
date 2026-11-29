using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Contracts;
using MXERP.Application.LeaveStockPlans.Queries;
using MXERP.Domain.Brands;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Departments;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.LeaveStockPlans;

/// <summary>
/// 出库计划查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 LeaveStockPlanQueryMapper + LeaveStockPlanItemQueryMapper。
/// 出库计划要摊平部门/门店/公司, 出库计划项要摊平客人产品/品牌/销售产品/产品/供应商/仓库,
/// 关联摊平之后没法再用 ProjectToType(二次投影 EF 翻译不了), 所以都用一次显式 Select。
/// </remarks>
[ScopedService]
public sealed class LeaveStockPlanQueryService : ILeaveStockPlanQueryService
{
    private readonly IReadOnlyRepository<LeaveStockPlan> _leaveStockPlanRepository;
    private readonly IReadOnlyRepository<LeaveStockPlanItem> _leaveStockPlanItemRepository;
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
    public LeaveStockPlanQueryService(
        IReadOnlyRepository<LeaveStockPlan> leaveStockPlanRepository,
        IReadOnlyRepository<LeaveStockPlanItem> leaveStockPlanItemRepository,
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
        _leaveStockPlanRepository = leaveStockPlanRepository;
        _leaveStockPlanItemRepository = leaveStockPlanItemRepository;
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
    public async Task<List<LeaveStockPlanDto>> GetByRelationItemIdAsync(string relationType, long relationItemId, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockPlan> queryable = await _leaveStockPlanRepository.GetQueryableAsync();

        return await ProjectAsync(
            queryable.Where(x => x.RelationType == relationType && x.RelationItemId == relationItemId),
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockPlanDto>> GetListByRelationIdAsync(string relationType, long relationId, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockPlan> queryable = await _leaveStockPlanRepository.GetQueryableAsync();

        return await ProjectAsync(
            queryable.Where(x => x.RelationType == relationType && x.RelationId == relationId),
            cancellationToken
        );
    }

    /// <summary>
    /// 出库计划主体(左连部门/门店/公司) + 出库计划项(左连客人产品/品牌/销售产品/产品/供应商/仓库)
    /// </summary>
    private async Task<List<LeaveStockPlanDto>> ProjectAsync(IQueryable<LeaveStockPlan> queryable, CancellationToken cancellationToken)
    {
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();
        IQueryable<Store> stores = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        var projected = from plan in queryable
                        join department in departments on plan.DepartmentId equals (long?)department.Id into departmentGroup
                        from department in departmentGroup.DefaultIfEmpty()
                        join store in stores on plan.StoreId equals (long?)store.Id into storeGroup
                        from store in storeGroup.DefaultIfEmpty()
                        join company in companies on plan.CompanyId equals (long?)company.Id into companyGroup
                        from company in companyGroup.DefaultIfEmpty()
                        orderby plan.Id
                        select new LeaveStockPlanDto
                        {
                            Id = plan.Id,
                            ProductType = plan.ProductType,
                            RelationType = plan.RelationType,
                            RelationId = plan.RelationId,
                            RelationItemId = plan.RelationItemId,
                            RelationNumber = plan.RelationNumber,
                            RelationCustomerOrderNumber = plan.RelationCustomerOrderNumber,
                            RelationCustomerPONumber = plan.RelationCustomerPONumber,
                            RelationOrderRef = plan.RelationOrderRef,
                            DepartmentId = plan.DepartmentId,
                            DepartmentCode = department == null ? null : department.Code,
                            DepartmentName = department == null ? null : department.Name,
                            StoreCode = store == null ? null : store.Code,
                            StoreName = store == null ? null : store.Name,
                            CompanyId = plan.CompanyId,
                            CompanyCode = company == null ? null : company.Code,
                            CompanyName = company == null ? null : company.Name,
                            Qty = plan.Qty,
                            Remark = plan.Remark,
                            CreatorId = plan.CreatorId,
                            Creator = plan.Creator,
                            CreationTime = plan.CreationTime,
                            LastModifierId = plan.LastModifierId,
                            LastModifier = plan.LastModifier,
                            LastModificationTime = plan.LastModificationTime,
                        };

        List<LeaveStockPlanDto> list = await projected.ToListAsync(cancellationToken);
        if (list.Count == 0)
        {
            return list;
        }

        List<long> ids = list.Select(x => x.Id).ToList();
        IQueryable<LeaveStockPlanItem> items = (await _leaveStockPlanItemRepository.GetQueryableAsync())
            .Where(x => x.LeaveStockPlanId.HasValue && ids.Contains(x.LeaveStockPlanId.Value));
        List<LeaveStockPlanItemDto> itemList = await ProjectItemsAsync(items, cancellationToken);
        ILookup<long?, LeaveStockPlanItemDto> lookup = itemList.ToLookup(x => x.LeaveStockPlanId);

        foreach (LeaveStockPlanDto plan in list)
        {
            plan.SkuInfos = lookup[plan.Id].ToList();
        }

        return list;
    }

    /// <summary>
    /// 出库计划项投影
    /// </summary>
    private async Task<List<LeaveStockPlanItemDto>> ProjectItemsAsync(IQueryable<LeaveStockPlanItem> queryable, CancellationToken cancellationToken)
    {
        IQueryable<CustomerSpu> customerSpus = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Brand> brands = await _brandRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpus = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouses = await _warehouseRepository.GetQueryableAsync();

        return await (from item in queryable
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
                      select new LeaveStockPlanItemDto
                      {
                          Id = item.Id,
                          LeaveStockPlanId = item.LeaveStockPlanId,
                          RelationItemId = item.RelationItemId,
                          CustomerSpuId = item.CustomerSpuId,
                          CustomerSpuCode = customerSpu == null ? null : customerSpu.Code,
                          CustomerSpuBagNumber = customerSpu == null ? null : customerSpu.BagNumber,
                          BrandId = customerSpu == null ? null : (long?)customerSpu.BrandId,
                          BrandCode = brand == null ? null : brand.Code,
                          BrandName = brand == null ? null : brand.Name,
                          SalesSpuId = item.SalesSpuId,
                          SalesSpuCode = salesSpu == null ? null : salesSpu.Code,
                          SalesSpuName = salesSpu == null ? null : salesSpu.Name,
                          SalesSpuDescription = salesSpu == null ? null : salesSpu.Description,
                          SkuId = item.SkuId,
                          SpuId = item.SpuId,
                          SpuCode = spu == null ? null : spu.Code,
                          SpuName = spu == null ? null : spu.Name,
                          SpuDescription = spu == null ? null : spu.Description,
                          SupplierId = spu == null ? null : (long?)spu.SupplierId,
                          SupplierCode = supplier == null ? null : supplier.Code,
                          SupplierName = supplier == null ? null : supplier.Name,
                          WarehouseId = item.WarehouseId,
                          WarehouseCode = warehouse == null ? null : warehouse.Code,
                          WarehouseName = warehouse == null ? null : warehouse.Name,
                          Qty = item.Qty,
                          SpuAttributes = spu == null ? null : spu.Attributes,
                          SkuAttributes = item.SkuAttributes,
                          OtherAttributes = item.OtherAttributes,
                      }).ToListAsync(cancellationToken);
    }
}
