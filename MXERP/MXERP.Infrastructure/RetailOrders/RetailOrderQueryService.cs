using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Departments;
using MXERP.Domain.Employees;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.RetailOrders;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.SpuBrands;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using MXERP.Domain.WorkSteps;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Infrastructure.RetailOrders;

/// <summary>
/// 散镜订单查询服务实现: 对齐 Java 侧 RetailOrderQueryServiceImpl + RetailOrderQueryMapper.xml 的语义
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class RetailOrderQueryService : IRetailOrderQueryService
{
    /// <summary>
    /// SMD 公司Id(Java 侧常量 SMD_COMPANY_ID)
    /// </summary>
    private const long SmdCompanyId = 349L;

    /// <summary>
    /// 右眼标识
    /// </summary>
    private const string EyeTypeR = "R";

    /// <summary>
    /// 左眼标识
    /// </summary>
    private const string EyeTypeL = "L";

    private readonly IReadOnlyRepository<RetailOrder> _retailOrderRepository;
    private readonly IReadOnlyRepository<RetailOrderItem> _retailOrderItemRepository;
    private readonly IReadOnlyRepository<RetailOrderTracking> _retailOrderTrackingRepository;
    private readonly IReadOnlyRepository<Store> _storeRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<CustomerSpu> _customerSpuRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;
    private readonly IReadOnlyRepository<SpuBrand> _spuBrandRepository;
    private readonly IReadOnlyRepository<Department> _departmentRepository;
    private readonly IReadOnlyRepository<WorkStep> _workStepRepository;
    private readonly IReadOnlyRepository<Employee> _employeeRepository;
    private readonly IReadOnlyRepository<LeaveStockBatch> _leaveStockBatchRepository;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="retailOrderRepository">散镜订单仓储</param>
    /// <param name="retailOrderItemRepository">散镜订单项仓储</param>
    /// <param name="retailOrderTrackingRepository">散镜订单跟踪仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    /// <param name="spuBrandRepository">产品品牌仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="workStepRepository">工序仓储</param>
    /// <param name="employeeRepository">员工仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="auditLogQueryService">操作日志查询服务</param>
    public RetailOrderQueryService(
        IReadOnlyRepository<RetailOrder> retailOrderRepository,
        IReadOnlyRepository<RetailOrderItem> retailOrderItemRepository,
        IReadOnlyRepository<RetailOrderTracking> retailOrderTrackingRepository,
        IReadOnlyRepository<Store> storeRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<CustomerSpu> customerSpuRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository,
        IReadOnlyRepository<SpuBrand> spuBrandRepository,
        IReadOnlyRepository<Department> departmentRepository,
        IReadOnlyRepository<WorkStep> workStepRepository,
        IReadOnlyRepository<Employee> employeeRepository,
        IReadOnlyRepository<LeaveStockBatch> leaveStockBatchRepository,
        IAuditLogQueryService auditLogQueryService)
    {
        _retailOrderRepository = retailOrderRepository;
        _retailOrderItemRepository = retailOrderItemRepository;
        _retailOrderTrackingRepository = retailOrderTrackingRepository;
        _storeRepository = storeRepository;
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
        _spuBrandRepository = spuBrandRepository;
        _departmentRepository = departmentRepository;
        _workStepRepository = workStepRepository;
        _employeeRepository = employeeRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<RetailOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<RetailOrderRow> rowQueryable = await BuildOrderQueryableAsync(cancellationToken);
        RetailOrderRow? row = await rowQueryable.FirstOrDefaultAsync(x => x.Order.Id == id, cancellationToken);
        if (row is null)
        {
            throw new UserFriendlyException("散镜订单不存在!");
        }

        RetailOrderDto dto = ToDto(row);
        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<RetailOrderDto?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        IQueryable<RetailOrderRow> rowQueryable = await BuildOrderQueryableAsync(cancellationToken);
        RetailOrderRow? row = await rowQueryable.FirstOrDefaultAsync(x => x.Order.Number == number, cancellationToken);
        if (row is null)
        {
            throw new UserFriendlyException($"散镜订单{number}不存在!");
        }

        RetailOrderDto dto = ToDto(row);
        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<RetailOrderDto?> GetCanLeaveStockByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        IQueryable<RetailOrderRow> rowQueryable = await BuildOrderQueryableAsync(cancellationToken);
        RetailOrderRow? row = await rowQueryable.FirstOrDefaultAsync(x => x.Order.Number == number, cancellationToken);
        if (row is null)
        {
            throw new UserFriendlyException($"散镜订单{number}不存在!");
        }

        if (row.Order.Status != nameof(RetailOrderStatusEnum.Delivery))
        {
            throw new UserFriendlyException($"散镜订单{number}不是待出库状态!");
        }

        RetailOrderDto dto = ToDto(row);
        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<List<RetailOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        IQueryable<RetailOrderRow> rowQueryable = await BuildOrderQueryableAsync(cancellationToken);
        List<RetailOrderRow> rows = await rowQueryable
            .Where(x => idList.Contains(x.Order.Id))
            .OrderByDescending(x => x.Order.CreationTime)
            .ToListAsync(cancellationToken);
        List<RetailOrderDto> list = rows.Select(ToDto).ToList();
        await FillDetailsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<RetailOrderDto>> GetPageAsync(GetPageRetailOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<RetailOrderRow> rowQueryable = await BuildOrderQueryableAsync(cancellationToken);
        IQueryable<RetailOrderRow> filtered = rowQueryable;
        filtered = filtered.WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Order.Number.Contains(query.Number!));
        if (!query.Group.IsNullOrWhiteSpace())
        {
            filtered = filtered.Where(x => x.Order.CompanyId != SmdCompanyId);
            filtered = string.Equals(query.Group, nameof(CompanyGroupEnum.Other), StringComparison.Ordinal)
                ? filtered.Where(x => x.Company != null && x.Company.Group != null
                    && x.Company.Group != nameof(CompanyGroupEnum.Overseas)
                    && x.Company.Group != nameof(CompanyGroupEnum.Sea))
                : filtered.Where(x => x.Company != null && x.Company.Group == query.Group);
        }

        filtered = filtered.WhereIf(!query.OutArea.IsNullOrWhiteSpace(), x => x.Order.OutArea == query.OutArea);
        filtered = filtered.WhereIf(!query.CustomerOrderNumber.IsNullOrWhiteSpace(), x => x.Order.CustomerOrderNumber.Contains(query.CustomerOrderNumber!));
        filtered = filtered.WhereIf(!query.CustomerPONumber.IsNullOrWhiteSpace(), x => x.Order.CustomerPONumber!.Contains(query.CustomerPONumber!));
        filtered = filtered.WhereIf(!query.DocumentaryBarCode.IsNullOrWhiteSpace(), x => x.Order.DocumentaryBarCode!.Contains(query.DocumentaryBarCode!));
        filtered = filtered.WhereIf(query.StoreId is not null, x => x.Order.StoreId == query.StoreId);
        filtered = filtered.WhereIf(!query.StoreCityCode.IsNullOrWhiteSpace(), x => x.Store != null && x.Store.CityCode == query.StoreCityCode);
        filtered = filtered.WhereIf(query.CompanyId is not null, x => x.Order.CompanyId == query.CompanyId);
        filtered = filtered.WhereIf(!query.Coating.IsNullOrWhiteSpace(), x => x.Order.Process.Coating == query.Coating);
        filtered = filtered.WhereIf(query.IsPrinted is not null, x => x.Order.IsPrinted == query.IsPrinted);
        filtered = filtered.WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.Order.Status == query.Status);
        filtered = filtered.WhereIf(query.Status.IsNullOrWhiteSpace(), x => x.Order.Status != nameof(RetailOrderStatusEnum.Canceled));
        filtered = filtered.WhereIf(!query.CreatedByName.IsNullOrWhiteSpace(), x => x.Order.Creator.Contains(query.CreatedByName!));
        filtered = filtered.WhereIf(query.CreatedOnStart is not null, x => x.Order.CreationTime >= query.CreatedOnStart);
        filtered = filtered.WhereIf(query.CreatedOnEnd is not null, x => x.Order.CreationTime <= query.CreatedOnEnd);
        filtered = filtered.WhereIf(query.FinishedTimeStart is not null, x => x.Order.FinishedTime >= query.FinishedTimeStart);
        filtered = filtered.WhereIf(query.FinishedTimeEnd is not null, x => x.Order.FinishedTime <= query.FinishedTimeEnd);
        filtered = filtered.WhereIf(query.NotInIds.Count > 0, x => !query.NotInIds.Contains(x.Order.Id));

        IQueryable<RetailOrderItemRow> itemQueryable = await BuildItemQueryableAsync(cancellationToken);
        if (HasEyeFilter(query, EyeTypeR))
        {
            IQueryable<long?> matchedR = BuildEyeQueryable(itemQueryable, query, EyeTypeR).Select(x => x.Item.RetailOrderId);
            filtered = filtered.Where(x => matchedR.Contains(x.Order.Id));
        }

        if (HasEyeFilter(query, EyeTypeL))
        {
            IQueryable<long?> matchedL = BuildEyeQueryable(itemQueryable, query, EyeTypeL).Select(x => x.Item.RetailOrderId);
            filtered = filtered.Where(x => matchedL.Contains(x.Order.Id));
        }

        IQueryable<RetailOrderTracking> trackingQueryable = await _retailOrderTrackingRepository.GetQueryableAsync();
        if (!query.Reason.IsNullOrWhiteSpace())
        {
            IQueryable<LatestTrackingRow> latestQueryable = trackingQueryable
                .Where(x => x.RetailOrderId != null)
                .GroupBy(x => x.RetailOrderId)
                .Select(g => new LatestTrackingRow { RetailOrderId = g.Key, CreationTime = g.Max(x => x.CreationTime) });
            IQueryable<long?> reasonMatched = from tracking in trackingQueryable
                                              join latest in latestQueryable on new { tracking.RetailOrderId, tracking.CreationTime } equals new { latest.RetailOrderId, latest.CreationTime }
                                              where tracking.Reason == query.Reason
                                              select tracking.RetailOrderId;
            filtered = filtered.Where(x => reasonMatched.Contains(x.Order.Id));
        }

        if (query.NoInputWorkStepId is not null)
        {
            long workStepId = query.NoInputWorkStepId.Value;
            filtered = filtered.Where(x => !trackingQueryable.Any(t => t.RetailOrderId == x.Order.Id && t.WorkStepId == workStepId));
        }

        if (query.InputWorkStepId is not null)
        {
            long workStepId = query.InputWorkStepId.Value;
            filtered = filtered.Where(x => trackingQueryable.Any(t => t.RetailOrderId == x.Order.Id && t.WorkStepId == workStepId));
        }

        if (query.IsBilling is not null)
        {
            IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
            string relationType = nameof(BusinessOrderTypeEnum.RetailOrder);
            filtered = query.IsBilling.Value
                ? filtered.Where(x => batchQueryable.Any(b => b.RelationId == x.Order.Id
                    && b.RelationType == relationType
                    && b.Status == nameof(LeaveStockBatchStatusEnum.BillIssued)))
                : filtered.Where(x => batchQueryable.Any(b => b.RelationId == x.Order.Id
                    && b.RelationType == relationType
                    && (b.Status == nameof(LeaveStockBatchStatusEnum.Pending) || b.Status == nameof(LeaveStockBatchStatusEnum.Finished))));
        }

        int totalCount = await filtered.CountAsync(cancellationToken);
        List<RetailOrderRow> rows = await filtered
            .OrderByDescending(x => x.Order.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);
        List<RetailOrderDto> list = rows.Select(ToDto).ToList();
        await FillItemsAsync(list, cancellationToken);
        await FillTrackingsAsync(list, cancellationToken);
        return new PagedResultDto<RetailOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<EveryDayOrderQtyDto>> GetEveryDayQtyAsync(CancellationToken cancellationToken = default)
    {
        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(1);
        IQueryable<RetailOrder> orderQueryable = await _retailOrderRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();

        double overseas = await SumQtyByGroupAsync(orderQueryable, companyQueryable, nameof(CompanyGroupEnum.Overseas), start, end, cancellationToken);
        double sea = await SumQtyByGroupAsync(orderQueryable, companyQueryable, nameof(CompanyGroupEnum.Sea), start, end, cancellationToken);
        double other = await SumQtyExcludeGroupsAsync(orderQueryable, companyQueryable, [nameof(CompanyGroupEnum.Overseas), nameof(CompanyGroupEnum.Sea)], start, end, cancellationToken);
        double smd = await SumQtyByCompanyAsync(orderQueryable, SmdCompanyId, start, end, cancellationToken);
        double domestic = await SumQtyByGroupAsync(orderQueryable, companyQueryable, nameof(CompanyGroupEnum.Domestic), start, end, cancellationToken);
        string smdName = await companyQueryable.Where(x => x.Id == SmdCompanyId).Select(x => x.Code).FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        return
        [
            new EveryDayOrderQtyDto { Name = "海外", Group = nameof(CompanyGroupEnum.Overseas), Value = overseas },
            new EveryDayOrderQtyDto { Name = "东南亚", Group = nameof(CompanyGroupEnum.Sea), Value = sea },
            new EveryDayOrderQtyDto { Name = "其他分工厂", Group = nameof(CompanyGroupEnum.Other), Value = other },
            new EveryDayOrderQtyDto { Name = smdName, CompanyId = SmdCompanyId, Value = smd },
            new EveryDayOrderQtyDto { Name = "国内", Group = nameof(CompanyGroupEnum.Domestic), Value = domestic },
        ];
    }

    /// <summary>
    /// 按公司组别统计来单量(排除 SMD 公司)
    /// </summary>
    private static async Task<double> SumQtyByGroupAsync(
        IQueryable<RetailOrder> orderQueryable,
        IQueryable<Company> companyQueryable,
        string groupName,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken)
    {
        double? value = await (from order in orderQueryable
                               join company in companyQueryable on order.CompanyId equals company.Id
                               where order.CreationTime >= start
                                   && order.CreationTime <= end
                                   && company.Group == groupName
                                   && company.Id != SmdCompanyId
                               select (double?)order.Qty).SumAsync(cancellationToken);
        return value ?? 0;
    }

    /// <summary>
    /// 排除指定组别与 SMD 公司后的来单量
    /// </summary>
    private static async Task<double> SumQtyExcludeGroupsAsync(
        IQueryable<RetailOrder> orderQueryable,
        IQueryable<Company> companyQueryable,
        IReadOnlyCollection<string> excludeGroups,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken)
    {
        List<string> groups = excludeGroups.ToList();
        double? value = await (from order in orderQueryable
                               join company in companyQueryable on order.CompanyId equals company.Id
                               where order.CreationTime >= start
                                   && order.CreationTime <= end
                                   && company.Id != SmdCompanyId
                                   && company.Group != null
                                   && !groups.Contains(company.Group)
                               select (double?)order.Qty).SumAsync(cancellationToken);
        return value ?? 0;
    }

    /// <summary>
    /// 按公司Id统计来单量
    /// </summary>
    private static async Task<double> SumQtyByCompanyAsync(
        IQueryable<RetailOrder> orderQueryable,
        long companyId,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken)
    {
        double? value = await orderQueryable
            .Where(x => x.CreationTime >= start && x.CreationTime <= end && x.CompanyId == companyId)
            .Select(x => (double?)x.Qty)
            .SumAsync(cancellationToken);
        return value ?? 0;
    }

    /// <summary>
    /// 散镜订单主体查询(左连门店与公司)
    /// </summary>
    private async Task<IQueryable<RetailOrderRow>> BuildOrderQueryableAsync(CancellationToken cancellationToken)
    {
        IQueryable<RetailOrder> orderQueryable = await _retailOrderRepository.GetQueryableAsync();
        IQueryable<Store> storeQueryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();

        return from order in orderQueryable
               join store in storeQueryable on order.StoreId equals store.Id into storeGroup
               from store in storeGroup.DefaultIfEmpty()
               join company in companyQueryable on order.CompanyId equals company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               select new RetailOrderRow
               {
                   Order = order,
                   Store = store,
                   Company = company,
               };
    }

    /// <summary>
    /// 散镜订单明细查询(左连销售产品/客人产品/产品/供应商/仓库/品牌)
    /// </summary>
    private async Task<IQueryable<RetailOrderItemRow>> BuildItemQueryableAsync(CancellationToken cancellationToken)
    {
        IQueryable<RetailOrderItem> itemQueryable = await _retailOrderItemRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<CustomerSpu> customerSpuQueryable = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();
        IQueryable<SpuBrand> spuBrandQueryable = await _spuBrandRepository.GetQueryableAsync();

        return from item in itemQueryable
               join salesSpu in salesSpuQueryable on item.SalesSpuId equals salesSpu.Id into salesSpuGroup
               from salesSpu in salesSpuGroup.DefaultIfEmpty()
               join customerSpu in customerSpuQueryable on (item.CustomerSpuId ?? 0L) equals customerSpu.Id into customerSpuGroup
               from customerSpu in customerSpuGroup.DefaultIfEmpty()
               join spu in spuQueryable on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join supplier in supplierQueryable on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               join warehouse in warehouseQueryable on item.WarehouseId equals warehouse.Id into warehouseGroup
               from warehouse in warehouseGroup.DefaultIfEmpty()
               join brand in spuBrandQueryable on (spu == null ? (long?)null : spu.BrandId) equals brand.Id into brandGroup
               from brand in brandGroup.DefaultIfEmpty()
               select new RetailOrderItemRow
               {
                   Item = item,
                   SalesSpu = salesSpu,
                   CustomerSpu = customerSpu,
                   Spu = spu,
                   Supplier = supplier,
                   Warehouse = warehouse,
                   Brand = brand,
               };
    }

    /// <summary>
    /// 判断查询条件里是否有指定眼别的过滤项
    /// </summary>
    private static bool HasEyeFilter(GetPageRetailOrdersQuery query, string eyeType)
    {
        return eyeType == EyeTypeR
            ? !query.SalesSpuCodeR.IsNullOrWhiteSpace()
                || !query.CustomerSpuCodeR.IsNullOrWhiteSpace()
                || !query.CustomerSpuBagNumberR.IsNullOrWhiteSpace()
                || query.SpuIdR is not null
                || query.SupplierIdR is not null
                || query.WarehouseIdR is not null
            : !query.SalesSpuCodeL.IsNullOrWhiteSpace()
                || !query.CustomerSpuCodeL.IsNullOrWhiteSpace()
                || !query.CustomerSpuBagNumberL.IsNullOrWhiteSpace()
                || query.SpuIdL is not null
                || query.SupplierIdL is not null
                || query.WarehouseIdL is not null;
    }

    /// <summary>
    /// 按眼别组装明细过滤条件
    /// </summary>
    private static IQueryable<RetailOrderItemRow> BuildEyeQueryable(IQueryable<RetailOrderItemRow> itemQueryable, GetPageRetailOrdersQuery query, string eyeType)
    {
        IQueryable<RetailOrderItemRow> eyeQueryable = itemQueryable.Where(x => x.Item.EyeType == eyeType);
        if (eyeType == EyeTypeR)
        {
            eyeQueryable = eyeQueryable.WhereIf(!query.SalesSpuCodeR.IsNullOrWhiteSpace(), x => x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCodeR);
            eyeQueryable = eyeQueryable.WhereIf(!query.CustomerSpuCodeR.IsNullOrWhiteSpace(), x => x.CustomerSpu != null && x.CustomerSpu.Code!.Contains(query.CustomerSpuCodeR!));
            eyeQueryable = eyeQueryable.WhereIf(!query.CustomerSpuBagNumberR.IsNullOrWhiteSpace(), x => x.CustomerSpu != null && x.CustomerSpu.BagNumber!.Contains(query.CustomerSpuBagNumberR!));
            eyeQueryable = eyeQueryable.WhereIf(query.SpuIdR is not null, x => x.Item.SpuId == query.SpuIdR);
            eyeQueryable = eyeQueryable.WhereIf(query.SupplierIdR is not null, x => x.Spu != null && x.Spu.SupplierId == query.SupplierIdR);
            eyeQueryable = eyeQueryable.WhereIf(query.WarehouseIdR is not null, x => x.Item.WarehouseId == query.WarehouseIdR);
            return eyeQueryable;
        }

        eyeQueryable = eyeQueryable.WhereIf(!query.SalesSpuCodeL.IsNullOrWhiteSpace(), x => x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCodeL);
        eyeQueryable = eyeQueryable.WhereIf(!query.CustomerSpuCodeL.IsNullOrWhiteSpace(), x => x.CustomerSpu != null && x.CustomerSpu.Code!.Contains(query.CustomerSpuCodeL!));
        eyeQueryable = eyeQueryable.WhereIf(!query.CustomerSpuBagNumberL.IsNullOrWhiteSpace(), x => x.CustomerSpu != null && x.CustomerSpu.BagNumber!.Contains(query.CustomerSpuBagNumberL!));
        eyeQueryable = eyeQueryable.WhereIf(query.SpuIdL is not null, x => x.Item.SpuId == query.SpuIdL);
        eyeQueryable = eyeQueryable.WhereIf(query.SupplierIdL is not null, x => x.Spu != null && x.Spu.SupplierId == query.SupplierIdL);
        eyeQueryable = eyeQueryable.WhereIf(query.WarehouseIdL is not null, x => x.Item.WarehouseId == query.WarehouseIdL);
        return eyeQueryable;
    }

    /// <summary>
    /// 回填明细/跟踪/审计日志(详情与列表导出用)
    /// </summary>
    private async Task FillDetailsAsync(List<RetailOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        await FillItemsAsync(list, cancellationToken);
        await FillTrackingsAsync(list, cancellationToken);
        foreach (RetailOrderDto dto in list)
        {
            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(RetailOrder), dto.Id, cancellationToken);
        }
    }

    /// <summary>
    /// 回填左右眼明细
    /// </summary>
    private async Task FillItemsAsync(List<RetailOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();
        IQueryable<RetailOrderItemRow> itemQueryable = await BuildItemQueryableAsync(cancellationToken);
        List<RetailOrderItemRow> rows = await itemQueryable
            .Where(x => x.Item.RetailOrderId != null && ids.Contains(x.Item.RetailOrderId.Value))
            .OrderBy(x => x.Item.Id)
            .ToListAsync(cancellationToken);
        ILookup<long, RetailOrderItemRow> lookup = rows.ToLookup(x => x.Item.RetailOrderId!.Value);
        foreach (RetailOrderDto dto in list)
        {
            foreach (RetailOrderItemRow row in lookup[dto.Id])
            {
                if (row.Item.EyeType == EyeTypeR)
                {
                    ApplyRightEye(dto, row);
                }
                else if (row.Item.EyeType == EyeTypeL)
                {
                    ApplyLeftEye(dto, row);
                }
            }
        }
    }

    /// <summary>
    /// 回填跟踪记录
    /// </summary>
    private async Task FillTrackingsAsync(List<RetailOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();
        IQueryable<RetailOrderTracking> trackingQueryable = await _retailOrderTrackingRepository.GetQueryableAsync();
        IQueryable<Department> departmentQueryable = await _departmentRepository.GetQueryableAsync();
        IQueryable<WorkStep> workStepQueryable = await _workStepRepository.GetQueryableAsync();
        IQueryable<Employee> employeeQueryable = await _employeeRepository.GetQueryableAsync();

        List<RetailOrderTrackingRow> rows = await (from tracking in trackingQueryable
                                                   where tracking.RetailOrderId != null && ids.Contains(tracking.RetailOrderId.Value)
                                                   join outDepartment in departmentQueryable on (tracking.OutDepartmentId ?? 0L) equals outDepartment.Id into outGroup
                                                   from outDepartment in outGroup.DefaultIfEmpty()
                                                   join inDepartment in departmentQueryable on (tracking.InDepartmentId ?? 0L) equals inDepartment.Id into inGroup
                                                   from inDepartment in inGroup.DefaultIfEmpty()
                                                   join workStep in workStepQueryable on (tracking.WorkStepId ?? 0L) equals workStep.Id into workStepGroup
                                                   from workStep in workStepGroup.DefaultIfEmpty()
                                                   join employee in employeeQueryable on (tracking.EmployeeId ?? 0L) equals employee.Id into employeeGroup
                                                   from employee in employeeGroup.DefaultIfEmpty()
                                                   orderby tracking.CreationTime
                                                   select new RetailOrderTrackingRow
                                                   {
                                                       RetailOrderId = tracking.RetailOrderId!.Value,
                                                       Dto = new RetailOrderTrackingDto
                                                       {
                                                           Id = tracking.Id,
                                                           OutDepartmentId = tracking.OutDepartmentId,
                                                           OutDepartmentName = outDepartment == null ? null : outDepartment.Name,
                                                           InDepartmentId = tracking.InDepartmentId,
                                                           InDepartmentName = inDepartment == null ? null : inDepartment.Name,
                                                           WorkStepId = tracking.WorkStepId,
                                                           WorkStepName = workStep == null ? null : workStep.Name,
                                                           Reason = tracking.Reason,
                                                           CreationTime = tracking.CreationTime,
                                                           EmployeeId = tracking.EmployeeId,
                                                           EmployeeName = employee == null ? null : employee.Name,
                                                       },
                                                   }).ToListAsync(cancellationToken);

        ILookup<long, RetailOrderTrackingRow> lookup = rows.ToLookup(x => x.RetailOrderId);
        foreach (RetailOrderDto dto in list)
        {
            dto.RetailOrderTrackings = lookup[dto.Id].Select(x => x.Dto).ToList();
        }
    }

    /// <summary>
    /// 右眼明细填充
    /// </summary>
    private static void ApplyRightEye(RetailOrderDto dto, RetailOrderItemRow row)
    {
        RetailOrderItem item = row.Item;
        dto.RetailOrderItemIdR = item.Id;
        dto.SalesSpuIdR = item.SalesSpuId;
        dto.SalesSpuCodeR = row.SalesSpu == null ? string.Empty : row.SalesSpu.Code;
        dto.SalesSpuNameR = row.SalesSpu == null ? string.Empty : row.SalesSpu.Name;
        dto.SalesSpuDescriptionR = row.SalesSpu == null ? null : row.SalesSpu.Description;
        dto.SalesSpuPacketInfoR = row.SalesSpu == null ? null : row.SalesSpu.RetailOrderPacketInfo;
        dto.CustomerSpuIdR = item.CustomerSpuId;
        dto.CustomerSpuCodeR = row.CustomerSpu == null ? null : row.CustomerSpu.Code;
        dto.CustomerSpuBagNumberR = row.CustomerSpu == null ? null : row.CustomerSpu.BagNumber;
        dto.BrandIdR = row.Spu == null ? null : row.Spu.BrandId;
        dto.BrandCodeR = row.Brand == null ? null : row.Brand.Code;
        dto.BrandNameR = row.Brand == null ? null : row.Brand.Name;
        dto.SpuIdR = item.SpuId;
        dto.SpuCodeR = row.Spu == null ? string.Empty : row.Spu.Code;
        dto.SpuNameR = row.Spu == null ? string.Empty : row.Spu.Name;
        dto.SpuDescriptionR = row.Spu == null ? null : row.Spu.Description;
        dto.SupplierIdR = row.Supplier == null ? null : row.Supplier.Id;
        dto.SupplierCodeR = row.Supplier == null ? string.Empty : row.Supplier.Code;
        dto.SupplierNameR = row.Supplier == null ? string.Empty : row.Supplier.Name;
        dto.SupplierNumberR = row.Supplier == null ? null : row.Supplier.Number;
        dto.WarehouseIdR = item.WarehouseId;
        dto.WarehouseCodeR = row.Warehouse == null ? string.Empty : row.Warehouse.Code;
        dto.WarehouseNameR = row.Warehouse == null ? string.Empty : row.Warehouse.Name;
        dto.SphR = item.Sph;
        dto.CylR = item.Cyl;
        dto.AddR = item.Add;
        dto.DiameterR = item.Diameter;
        dto.AxisR = item.Axis;
        dto.PdR = item.Pd;
        dto.PhR = item.Ph;
        dto.BaseR = item.Base;
        dto.CenterThicknessR = item.CenterThickness;
        dto.KnifeSideR = item.KnifeSide;
        dto.DecenterR = item.Decenter;
        dto.PrismR = item.Prism;
        dto.ShelfR = GetShelf(row.Spu, "Shelf1");
        dto.QtyR = item.Qty;
        dto.LeaveStockQtyR = item.LeaveStockQty;
    }

    /// <summary>
    /// 左眼明细填充
    /// </summary>
    private static void ApplyLeftEye(RetailOrderDto dto, RetailOrderItemRow row)
    {
        RetailOrderItem item = row.Item;
        dto.RetailOrderItemIdL = item.Id;
        dto.SalesSpuIdL = item.SalesSpuId;
        dto.SalesSpuCodeL = row.SalesSpu == null ? string.Empty : row.SalesSpu.Code;
        dto.SalesSpuNameL = row.SalesSpu == null ? string.Empty : row.SalesSpu.Name;
        dto.SalesSpuDescriptionL = row.SalesSpu == null ? null : row.SalesSpu.Description;
        dto.SalesSpuPacketInfoL = row.SalesSpu == null ? null : row.SalesSpu.RetailOrderPacketInfo;
        dto.CustomerSpuIdL = item.CustomerSpuId;
        dto.CustomerSpuCodeL = row.CustomerSpu == null ? null : row.CustomerSpu.Code;
        dto.CustomerSpuBagNumberL = row.CustomerSpu == null ? null : row.CustomerSpu.BagNumber;
        dto.BrandIdL = row.Spu == null ? null : row.Spu.BrandId;
        dto.BrandCodeL = row.Brand == null ? null : row.Brand.Code;
        dto.BrandNameL = row.Brand == null ? null : row.Brand.Name;
        dto.SpuIdL = item.SpuId;
        dto.SpuCodeL = row.Spu == null ? string.Empty : row.Spu.Code;
        dto.SpuNameL = row.Spu == null ? string.Empty : row.Spu.Name;
        dto.SpuDescriptionL = row.Spu == null ? null : row.Spu.Description;
        dto.SupplierIdL = row.Supplier == null ? null : row.Supplier.Id;
        dto.SupplierCodeL = row.Supplier == null ? string.Empty : row.Supplier.Code;
        dto.SupplierNameL = row.Supplier == null ? string.Empty : row.Supplier.Name;
        dto.SupplierNumberL = row.Supplier == null ? null : row.Supplier.Number;
        dto.WarehouseIdL = item.WarehouseId;
        dto.WarehouseCodeL = row.Warehouse == null ? string.Empty : row.Warehouse.Code;
        dto.WarehouseNameL = row.Warehouse == null ? string.Empty : row.Warehouse.Name;
        dto.SphL = item.Sph;
        dto.CylL = item.Cyl;
        dto.AddL = item.Add;
        dto.DiameterL = item.Diameter;
        dto.AxisL = item.Axis;
        dto.PdL = item.Pd;
        dto.PhL = item.Ph;
        dto.BaseL = item.Base;
        dto.CenterThicknessL = item.CenterThickness;
        dto.KnifeSideL = item.KnifeSide;
        dto.DecenterL = item.Decenter;
        dto.PrismL = item.Prism;
        dto.ShelfL = GetShelf(row.Spu, "Shelf2");
        dto.QtyL = item.Qty;
        dto.LeaveStockQtyL = item.LeaveStockQty;
    }

    /// <summary>
    /// 从产品属性里取镜架位(Java 侧 JSON_VALUE(Attributes, '$.Shelf1' / '$.Shelf2'))
    /// </summary>
    private static string? GetShelf(Spu? spu, string key)
    {
        if (spu?.Attributes == null)
        {
            return null;
        }

        return spu.Attributes.TryGetValue(key, out object? value) ? value?.ToString() : null;
    }

    /// <summary>
    /// 主体行转 DTO(左右眼明细与跟踪由 Fill* 回填)
    /// </summary>
    private static RetailOrderDto ToDto(RetailOrderRow row)
    {
        RetailOrder order = row.Order;
        ProcessVO? process = order.Process;
        return new RetailOrderDto
        {
            Id = order.Id,
            Number = order.Number,
            OutArea = order.OutArea,
            SequenceNumber = order.SequenceNumber,
            HkNumber = order.HkNumber,
            CustomerOrderNumber = order.CustomerOrderNumber,
            CustomerPONumber = order.CustomerPONumber,
            DocumentaryBarCode = order.DocumentaryBarCode,
            OutGood = order.OutGood,
            OutGoodTime = order.OutGoodTime,
            Material = order.Material,
            StoreId = order.StoreId,
            StoreCode = row.Store == null ? string.Empty : row.Store.Code,
            StoreName = row.Store == null ? string.Empty : row.Store.Name,
            StoreCityCode = row.Store == null ? string.Empty : row.Store.CityCode ?? string.Empty,
            CompanyId = order.CompanyId,
            CompanyCode = row.Company == null ? string.Empty : row.Company.Code,
            CompanyName = row.Company == null ? string.Empty : row.Company.Name,
            Coating = process == null ? null : process.Coating,
            TintingColor = process == null ? null : process.TintingColor,
            Mirror = process == null ? null : process.Mirror,
            TintingCode = process == null ? null : process.TintingCode,
            TintingName = process == null ? null : process.TintingName,
            Uv = process == null ? null : process.Uv,
            Hard = process == null ? null : process.Hard,
            Polish = process == null ? null : process.Polish,
            Auro = process == null ? null : process.Auro,
            Edge = process == null ? null : process.Edge,
            SuperHole = process == null ? null : process.SuperHole,
            Special = process == null ? null : process.Special,
            SpecialCode = process == null ? null : process.SpecialCode,
            ZuanKong = process == null ? null : process.ZuanKong,
            Frame = process == null ? null : process.Frame,
            Status = order.Status,
            IsPrinted = order.IsPrinted,
            PrinterId = order.PrinterId,
            Printer = order.Printer,
            PrintedTime = order.PrintedTime,
            CheckerId = order.CheckerId,
            Checker = order.Checker,
            CheckedTime = order.CheckedTime,
            FinisherId = order.FinisherId,
            Finisher = order.Finisher,
            FinishedTime = order.FinishedTime,
            CancelerId = order.CancelerId,
            Canceler = order.Canceler,
            CanceledTime = order.CanceledTime,
            Remark = order.Remark,
            CreationTime = order.CreationTime,
            Creator = order.Creator,
            LastModificationTime = order.LastModificationTime,
            LastModifier = order.LastModifier,
        };
    }

    /// <summary>
    /// 散镜订单主体行
    /// </summary>
    private sealed class RetailOrderRow
    {
        /// <summary>
        /// 散镜订单
        /// </summary>
        public RetailOrder Order { get; set; } = null!;

        /// <summary>
        /// 门店(可空)
        /// </summary>
        public Store? Store { get; set; }

        /// <summary>
        /// 公司(可空)
        /// </summary>
        public Company? Company { get; set; }
    }

    /// <summary>
    /// 散镜订单明细行
    /// </summary>
    private sealed class RetailOrderItemRow
    {
        /// <summary>
        /// 明细
        /// </summary>
        public RetailOrderItem Item { get; set; } = null!;

        /// <summary>
        /// 销售产品(可空)
        /// </summary>
        public SalesSpu? SalesSpu { get; set; }

        /// <summary>
        /// 客人产品(可空)
        /// </summary>
        public CustomerSpu? CustomerSpu { get; set; }

        /// <summary>
        /// 产品(可空)
        /// </summary>
        public Spu? Spu { get; set; }

        /// <summary>
        /// 供应商(可空)
        /// </summary>
        public Supplier? Supplier { get; set; }

        /// <summary>
        /// 仓库(可空)
        /// </summary>
        public Warehouse? Warehouse { get; set; }

        /// <summary>
        /// 品牌(可空)
        /// </summary>
        public SpuBrand? Brand { get; set; }
    }

    /// <summary>
    /// 跟踪行
    /// </summary>
    private sealed class RetailOrderTrackingRow
    {
        /// <summary>
        /// 散镜订单Id
        /// </summary>
        public long RetailOrderId { get; set; }

        /// <summary>
        /// 跟踪DTO
        /// </summary>
        public RetailOrderTrackingDto Dto { get; set; } = new();
    }

    /// <summary>
    /// 最新跟踪时间行
    /// </summary>
    private sealed class LatestTrackingRow
    {
        /// <summary>
        /// 散镜订单Id
        /// </summary>
        public long? RetailOrderId { get; set; }

        /// <summary>
        /// 最新创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
