using Microsoft.EntityFrameworkCore;
using MXERP.Application.ExternalRetailOrderTrackings.Queries;
using MXERP.Domain.Departments;
using MXERP.Domain.Employees;
using MXERP.Domain.ExternalRetailOrderTrackings;
using MXERP.Domain.RetailOrderWorkSteps;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.ExternalRetailOrderTrackings;

/// <summary>
/// 外部散镜订单跟踪查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 ExternalRetailOrderTrackingQueryMapper.xml: 出部门/入部门各 LEFT JOIN 一次
/// Department, 再 LEFT JOIN RetailOrderWorkStep 与 Employee。关联摊平后不能用
/// ProjectToType(二次投影 EF 翻译不了), 直接一次 Select 出目标形状。
/// </remarks>
[ScopedService]
public sealed class ExternalRetailOrderTrackingQueryService : IExternalRetailOrderTrackingQueryService
{
    private readonly IReadOnlyRepository<ExternalRetailOrderTracking> _trackingRepository;
    private readonly IReadOnlyRepository<Department> _departmentRepository;
    private readonly IReadOnlyRepository<RetailOrderWorkStep> _workStepRepository;
    private readonly IReadOnlyRepository<Employee> _employeeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="trackingRepository">跟踪仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="workStepRepository">工序仓储</param>
    /// <param name="employeeRepository">员工仓储</param>
    public ExternalRetailOrderTrackingQueryService(IReadOnlyRepository<ExternalRetailOrderTracking> trackingRepository, IReadOnlyRepository<Department> departmentRepository, IReadOnlyRepository<RetailOrderWorkStep> workStepRepository, IReadOnlyRepository<Employee> employeeRepository)
    {
        _trackingRepository = trackingRepository;
        _departmentRepository = departmentRepository;
        _workStepRepository = workStepRepository;
        _employeeRepository = employeeRepository;
    }

    /// <inheritdoc />
    public async Task<ExternalRetailOrderTrackingDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<ExternalRetailOrderTracking> queryable = await _trackingRepository.GetQueryableAsync();
        IQueryable<ExternalRetailOrderTrackingDto> projected = await ProjectAsync(queryable.Where(x => x.Id == id), cancellationToken);
        return await projected.FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExternalRetailOrderTrackingDto>> GetPageAsync(GetPageExternalRetailOrderTrackingsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<ExternalRetailOrderTracking> queryable = await _trackingRepository.GetQueryableAsync();

        queryable = queryable
            .WhereIf(!query.ExternalRetailOrderNumber.IsNullOrWhiteSpace(), x => x.ExternalRetailOrderNumber.Contains(query.ExternalRetailOrderNumber!))
            .WhereIf(query.EmployeeId.HasValue, x => x.EmployeeId == query.EmployeeId)
            .WhereIf(query.OutDepartmentId.HasValue, x => x.OutDepartmentId == query.OutDepartmentId)
            .WhereIf(query.InDepartmentId.HasValue, x => x.InDepartmentId == query.InDepartmentId)
            .WhereIf(query.WorkStepId.HasValue, x => x.WorkStepId == query.WorkStepId)
            .WhereIf(!query.Reason.IsNullOrWhiteSpace(), x => x.Reason == query.Reason)
            .WhereIf(query.CreatedOnStart.HasValue, x => x.CreationTime >= query.CreatedOnStart)
            .WhereIf(query.CreatedOnEnd.HasValue, x => x.CreationTime <= query.CreatedOnEnd);

        int totalCount = await queryable.CountAsync(cancellationToken);

        IQueryable<ExternalRetailOrderTrackingDto> projected = await ProjectAsync(queryable, cancellationToken);
        List<ExternalRetailOrderTrackingDto> list = await projected
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ExternalRetailOrderTrackingDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<ExternalRetailOrderTrackingDto>> GetLastDateListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<ExternalRetailOrderTracking> queryable = await _trackingRepository.GetQueryableAsync();

        // 每个订单号只取创建时间最新的一条: 排除"存在同订单号且创建时间更晚"的记录,
        // 等价 Java 的 ROW_NUMBER() OVER (PARTITION BY ExternalRetailOrderNumber ORDER BY CreatedOn DESC) = 1
        IQueryable<ExternalRetailOrderTracking> latest = queryable.Where(x =>
            !queryable.Any(y => y.ExternalRetailOrderNumber == x.ExternalRetailOrderNumber && y.CreationTime > x.CreationTime));

        IQueryable<ExternalRetailOrderTrackingDto> projected = await ProjectAsync(latest, cancellationToken);
        return await projected
            .OrderByDescending(x => x.CreationTime)
            .ToListAsync(cancellationToken);
    }

    private async Task<IQueryable<ExternalRetailOrderTrackingDto>> ProjectAsync(IQueryable<ExternalRetailOrderTracking> queryable, CancellationToken cancellationToken)
    {
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();
        IQueryable<RetailOrderWorkStep> workSteps = await _workStepRepository.GetQueryableAsync();
        IQueryable<Employee> employees = await _employeeRepository.GetQueryableAsync();

        return from t in queryable
               join outDepartment in departments on t.OutDepartmentId equals outDepartment.Id into outDepartments
               from outDepartment in outDepartments.DefaultIfEmpty()
               join inDepartment in departments on t.InDepartmentId equals inDepartment.Id into inDepartments
               from inDepartment in inDepartments.DefaultIfEmpty()
               join workStep in workSteps on t.WorkStepId equals (long?)workStep.Id into workStepJoined
               from workStep in workStepJoined.DefaultIfEmpty()
               join employee in employees on t.EmployeeId equals employee.Id into employeeJoined
               from employee in employeeJoined.DefaultIfEmpty()
               select new ExternalRetailOrderTrackingDto
               {
                   Id = t.Id,
                   OutDepartmentId = t.OutDepartmentId,
                   OutDepartmentName = outDepartment == null ? string.Empty : outDepartment.Name,
                   InDepartmentId = t.InDepartmentId,
                   InDepartmentName = inDepartment == null ? string.Empty : inDepartment.Name,
                   WorkStepId = t.WorkStepId,
                   WorkStepName = workStep == null ? string.Empty : workStep.Name,
                   Reason = t.Reason,
                   ExternalRetailOrderNumber = t.ExternalRetailOrderNumber,
                   EmployeeId = t.EmployeeId,
                   EmployeeName = employee == null ? string.Empty : employee.Name,
                   CreatorId = t.CreatorId,
                   Creator = t.Creator,
                   CreationTime = t.CreationTime,
               };
    }
}
