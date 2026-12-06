using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.Common.Contracts;
using MXERP.Application.ExternalLeaveStockOrders.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.ExternalLeaveStockOrders;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using CompanyEntity = MXERP.Domain.Companies.Company;
using DepartmentEntity = MXERP.Domain.Departments.Department;
using EmployeeEntity = MXERP.Domain.Employees.Employee;
using ExternalLeaveStockOrderEntity = MXERP.Domain.ExternalLeaveStockOrders.ExternalLeaveStockOrder;
using ExternalLeaveStockOrderTrackingEntity = MXERP.Domain.ExternalLeaveStockOrders.ExternalLeaveStockOrderTracking;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;
using SpuEntity = MXERP.Domain.Spus.Spu;
using StoreEntity = MXERP.Domain.Stores.Store;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;
using WorkStepEntity = MXERP.Domain.WorkSteps.WorkStep;

namespace MXERP.Infrastructure.ExternalLeaveStockOrders;

/// <summary>
/// 外部出库单查询服务
/// </summary>
/// <remarks>
/// 与 Java 侧 ExternalLeaveStockOrderQueryServiceImpl + ExternalLeaveStockOrderQueryMapper.xml 对齐:
/// 主表左连门店/公司/销售产品/产品/供应商, 工序跟踪与审计日志在投影后批量回填。
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class ExternalLeaveStockOrderQueryService : IExternalLeaveStockOrderQueryService
{
    private readonly IReadOnlyRepository<ExternalLeaveStockOrderEntity> _externalLeaveStockOrderRepository;
    private readonly IReadOnlyRepository<ExternalLeaveStockOrderTrackingEntity> _trackingRepository;
    private readonly IReadOnlyRepository<StoreEntity> _storeRepository;
    private readonly IReadOnlyRepository<CompanyEntity> _companyRepository;
    private readonly IReadOnlyRepository<SalesSpuEntity> _salesSpuRepository;
    private readonly IReadOnlyRepository<SpuEntity> _spuRepository;
    private readonly IReadOnlyRepository<SupplierEntity> _supplierRepository;
    private readonly IReadOnlyRepository<WorkStepEntity> _workStepRepository;
    private readonly IReadOnlyRepository<EmployeeEntity> _employeeRepository;
    private readonly IReadOnlyRepository<DepartmentEntity> _departmentRepository;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="externalLeaveStockOrderRepository">外部出库单仓储</param>
    /// <param name="trackingRepository">外部出库单跟踪仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="workStepRepository">工序仓储</param>
    /// <param name="employeeRepository">员工仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    public ExternalLeaveStockOrderQueryService(
        IReadOnlyRepository<ExternalLeaveStockOrderEntity> externalLeaveStockOrderRepository,
        IReadOnlyRepository<ExternalLeaveStockOrderTrackingEntity> trackingRepository,
        IReadOnlyRepository<StoreEntity> storeRepository,
        IReadOnlyRepository<CompanyEntity> companyRepository,
        IReadOnlyRepository<SalesSpuEntity> salesSpuRepository,
        IReadOnlyRepository<SpuEntity> spuRepository,
        IReadOnlyRepository<SupplierEntity> supplierRepository,
        IReadOnlyRepository<WorkStepEntity> workStepRepository,
        IReadOnlyRepository<EmployeeEntity> employeeRepository,
        IReadOnlyRepository<DepartmentEntity> departmentRepository,
        IAuditLogQueryService auditLogQueryService)
    {
        _externalLeaveStockOrderRepository = externalLeaveStockOrderRepository;
        _trackingRepository = trackingRepository;
        _storeRepository = storeRepository;
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _workStepRepository = workStepRepository;
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<ExternalLeaveStockOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<ExternalLeaveStockOrderJoinShape> queryable = await BuildJoinQueryAsync();

        ExternalLeaveStockOrderDto? dto = await queryable
            .Where(x => x.ExternalLeaveStockOrder.Id == id)
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillDetailsAsync([dto], includeAuditLogs: true, cancellationToken);

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<ExternalLeaveStockOrderDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<ExternalLeaveStockOrderJoinShape> queryable = await BuildJoinQueryAsync();

        List<ExternalLeaveStockOrderDto> list = await queryable
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, includeAuditLogs: false, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<List<ExternalLeaveStockOrderDto>> GetListByIdsAsync(List<long>? ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids?.Distinct().ToList() ?? [];
        if (idList.Count == 0)
        {
            return [];
        }

        IQueryable<ExternalLeaveStockOrderJoinShape> queryable = await BuildJoinQueryAsync();

        List<ExternalLeaveStockOrderDto> list = await queryable
            .Where(x => idList.Contains(x.ExternalLeaveStockOrder.Id))
            .OrderBy(x => x.ExternalLeaveStockOrder.CreationTime)
            .ThenBy(x => x.ExternalLeaveStockOrder.Number)
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, includeAuditLogs: false, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExternalLeaveStockOrderDto>> GetPageAsync(GetPageExternalLeaveStockOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<ExternalLeaveStockOrderEntity> queryable = await _externalLeaveStockOrderRepository.GetQueryableAsync();
        IQueryable<ExternalLeaveStockOrderTrackingEntity> trackingQueryable = await _trackingRepository.GetQueryableAsync();

        queryable = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.ProductType == query.ProductType)
            .WhereIf(!string.IsNullOrWhiteSpace(query.Number), x => x.Number.Contains(query.Number!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.CustomerOrderNumber), x => x.CustomerOrderNumber.Contains(query.CustomerOrderNumber!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.CustomerPONumber), x => x.CustomerPONumber != null && x.CustomerPONumber.Contains(query.CustomerPONumber!))
            .WhereIf(query.StoreId is not null, x => x.StoreId == query.StoreId!.Value)
            .WhereIf(query.CompanyId is not null, x => x.CompanyId == query.CompanyId!.Value)
            .WhereIf(!string.IsNullOrWhiteSpace(query.SalesSpuCode), x => x.SalesSpuCode == query.SalesSpuCode)
            .WhereIf(query.SpuId is not null, x => x.SpuId == query.SpuId!.Value)
            .WhereIf(query.OrderOnStart is not null, x => x.OrderOn >= query.OrderOnStart)
            .WhereIf(query.OrderOnEnd is not null, x => x.OrderOn <= query.OrderOnEnd)
            .WhereIf(query.DeliveryOnStart is not null, x => x.DeliveryOn >= query.DeliveryOnStart)
            .WhereIf(query.DeliveryOnEnd is not null, x => x.DeliveryOn <= query.DeliveryOnEnd)
            .WhereIf(!string.IsNullOrWhiteSpace(query.CreatedByName), x => x.Creator.Contains(query.CreatedByName!))
            .WhereIf(query.CreatedOnStart is not null, x => x.CreationTime >= query.CreatedOnStart)
            .WhereIf(query.CreatedOnEnd is not null, x => x.CreationTime <= query.CreatedOnEnd)
            .WhereIf(query.FinishedTimeStart is not null, x => x.FinishedTime >= query.FinishedTimeStart)
            .WhereIf(query.FinishedTimeEnd is not null, x => x.FinishedTime <= query.FinishedTimeEnd);

        // 状态: 传了就等值过滤, 没传默认排除已取消(与 Java 一致)
        queryable = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(query.Status), x => x.Status == query.Status)
            .WhereIf(string.IsNullOrWhiteSpace(query.Status), x => x.Status != nameof(ExternalLeaveStockOrderStatusEnum.Canceled));

        // 未录入工序: 跟踪里不存在该工序
        if (query.NoInputWorkStepId is not null)
        {
            long workStepId = query.NoInputWorkStepId.Value;
            queryable = queryable.Where(order => !trackingQueryable
                .Any(tracking => tracking.ExternalLeaveStockOrderId == order.Id && tracking.WorkStepId == workStepId));
        }

        // 已录入工序: 跟踪里存在该工序
        if (query.InputWorkStepId is not null)
        {
            long workStepId = query.InputWorkStepId.Value;
            queryable = queryable.Where(order => trackingQueryable
                .Any(tracking => tracking.ExternalLeaveStockOrderId == order.Id && tracking.WorkStepId == workStepId));
        }

        int totalCount = await queryable.CountAsync(cancellationToken);

        IQueryable<ExternalLeaveStockOrderEntity> paged = queryable
            .OrderByDescending(x => x.CreationTime)
            .ThenBy(x => x.IsPrinted)
            .PageBy(query);

        List<long> ids = await paged.Select(x => x.Id).ToListAsync(cancellationToken);
        List<ExternalLeaveStockOrderDto> list = await GetListByIdsAsync(ids, cancellationToken);

        // 分页顺序与 SQL 一致, 避免回查后顺序丢失
        Dictionary<long, int> indexLookup = ids
            .Select((id, index) => new { id, index })
            .ToDictionary(x => x.id, x => x.index);
        list = [.. list.OrderBy(x => indexLookup.TryGetValue(x.Id, out int index) ? index : int.MaxValue)];

        return new PagedResultDto<ExternalLeaveStockOrderDto>(totalCount, list);
    }

    /// <summary>
    /// 回填工序跟踪与审计日志
    /// </summary>
    /// <param name="list">外部出库单列表</param>
    /// <param name="includeAuditLogs">是否回填审计日志</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<ExternalLeaveStockOrderDto> list, bool includeAuditLogs, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();

        IQueryable<ExternalLeaveStockOrderTrackingJoinShape> trackingQueryable = await BuildTrackingQueryAsync(ids);

        ILookup<long, ExternalLeaveStockOrderTrackingDto> trackingLookup = (await trackingQueryable
            .ProjectToType<ExternalLeaveStockOrderTrackingDto>()
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.ExternalLeaveStockOrderId);

        foreach (ExternalLeaveStockOrderDto dto in list)
        {
            dto.ExternalLeaveStockOrderTrackings = [.. trackingLookup[dto.Id]];

            if (includeAuditLogs)
            {
                dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(ExternalLeaveStockOrderEntity), dto.Id, cancellationToken);
            }
        }
    }

    /// <summary>
    /// 构建外部出库单联表查询(左连门店/公司/销售产品/产品/供应商)
    /// </summary>
    /// <returns>联表查询</returns>
    private async Task<IQueryable<ExternalLeaveStockOrderJoinShape>> BuildJoinQueryAsync()
    {
        IQueryable<ExternalLeaveStockOrderEntity> orderQueryable = await _externalLeaveStockOrderRepository.GetQueryableAsync();
        IQueryable<StoreEntity> storeQueryable = await _storeRepository.GetQueryableAsync();
        IQueryable<CompanyEntity> companyQueryable = await _companyRepository.GetQueryableAsync();
        IQueryable<SalesSpuEntity> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<SpuEntity> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<SupplierEntity> supplierQueryable = await _supplierRepository.GetQueryableAsync();

        return
            from order in orderQueryable
            join store in storeQueryable on order.StoreId equals store.Id into storeJoin
            from store in storeJoin.DefaultIfEmpty()
            join company in companyQueryable on order.CompanyId equals company.Id into companyJoin
            from company in companyJoin.DefaultIfEmpty()
            join salesSpu in salesSpuQueryable on order.SalesSpuId equals salesSpu.Id into salesSpuJoin
            from salesSpu in salesSpuJoin.DefaultIfEmpty()
            join spu in spuQueryable on order.SpuId equals spu.Id into spuJoin
            from spu in spuJoin.DefaultIfEmpty()
            join supplier in supplierQueryable on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierJoin
            from supplier in supplierJoin.DefaultIfEmpty()
            select new ExternalLeaveStockOrderJoinShape
            {
                ExternalLeaveStockOrder = order,
                Store = store,
                Company = company,
                SalesSpu = salesSpu,
                Spu = spu,
                Supplier = supplier,
            };
    }

    /// <summary>
    /// 构建工序跟踪联表查询(左连工序/员工/出部门/入部门)
    /// </summary>
    /// <param name="externalLeaveStockOrderIds">外部出库单Id列表</param>
    /// <returns>联表查询</returns>
    private async Task<IQueryable<ExternalLeaveStockOrderTrackingJoinShape>> BuildTrackingQueryAsync(List<long> externalLeaveStockOrderIds)
    {
        IQueryable<ExternalLeaveStockOrderTrackingEntity> trackingQueryable = await _trackingRepository.GetQueryableAsync();
        IQueryable<WorkStepEntity> workStepQueryable = await _workStepRepository.GetQueryableAsync();
        IQueryable<EmployeeEntity> employeeQueryable = await _employeeRepository.GetQueryableAsync();
        IQueryable<DepartmentEntity> departmentQueryable = await _departmentRepository.GetQueryableAsync();

        return
            from tracking in trackingQueryable
            where externalLeaveStockOrderIds.Contains(tracking.ExternalLeaveStockOrderId)
            join workStep in workStepQueryable on tracking.WorkStepId equals (long?)workStep.Id into workStepJoin
            from workStep in workStepJoin.DefaultIfEmpty()
            join employee in employeeQueryable on tracking.EmployeeId equals employee.Id into employeeJoin
            from employee in employeeJoin.DefaultIfEmpty()
            join outDepartment in departmentQueryable on tracking.OutDepartmentId equals outDepartment.Id into outDepartmentJoin
            from outDepartment in outDepartmentJoin.DefaultIfEmpty()
            join inDepartment in departmentQueryable on tracking.InDepartmentId equals inDepartment.Id into inDepartmentJoin
            from inDepartment in inDepartmentJoin.DefaultIfEmpty()
            orderby tracking.CreationTime, tracking.Id
            select new ExternalLeaveStockOrderTrackingJoinShape
            {
                Tracking = tracking,
                WorkStep = workStep,
                Employee = employee,
                OutDepartment = outDepartment,
                InDepartment = inDepartment,
            };
    }
}
