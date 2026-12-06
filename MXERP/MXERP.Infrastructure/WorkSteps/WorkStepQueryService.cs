using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.WorkSteps.Queries;
using MXERP.Domain.Departments;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using WorkStepEntity = MXERP.Domain.WorkSteps.WorkStep;

namespace MXERP.Infrastructure.WorkSteps;

/// <summary>
/// 工作步骤查询服务实现(对应 Java WorkStepQueryServiceImpl)
/// </summary>
/// <remarks>
/// 对应 Java 侧 WorkStepQueryMapper.xml: LEFT JOIN Department 取部门代码/名称, 再自连接 WorkStep 两次
/// (Sequence - 1 与 Sequence + 1) 取上一个/下一个步骤。关联摊平写在
/// <see cref="MXERP.Application.WorkSteps.WorkStepMappingProfile"/> 里, 这里只组合具名的
/// <see cref="WorkStepJoinShape"/> 再 ProjectToType。
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class WorkStepQueryService : IWorkStepQueryService
{
    private readonly IReadOnlyRepository<WorkStepEntity> _workStepRepository;
    private readonly IReadOnlyRepository<Department> _departmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workStepRepository">工作步骤只读仓储</param>
    /// <param name="departmentRepository">部门只读仓储</param>
    public WorkStepQueryService(
        IReadOnlyRepository<WorkStepEntity> workStepRepository,
        IReadOnlyRepository<Department> departmentRepository)
    {
        _workStepRepository = workStepRepository;
        _departmentRepository = departmentRepository;
    }

    /// <inheritdoc />
    public async Task<WorkStepDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<WorkStepEntity> queryable = await _workStepRepository.GetQueryableAsync();
        IQueryable<WorkStepJoinShape> projected = await ProjectAsync(queryable.Where(x => x.Id == id));

        return await projected
            .ProjectToType<WorkStepDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<WorkStepDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<WorkStepEntity> queryable = await _workStepRepository.GetQueryableAsync();
        IQueryable<WorkStepJoinShape> projected = await ProjectAsync(queryable);

        return await projected
            .OrderBy(x => x.WorkStep.Sequence)
            .ProjectToType<WorkStepDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<WorkStepDto>> GetPageAsync(GetPageWorkStepsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<WorkStepEntity> queryable = await _workStepRepository.GetQueryableAsync();

        queryable = queryable
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        IQueryable<WorkStepJoinShape> projected = await ProjectAsync(queryable);
        List<WorkStepDto> list = await projected
            .OrderBy(x => x.WorkStep.Sequence)
            .PageBy(query)
            .ProjectToType<WorkStepDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<WorkStepDto>(totalCount, list);
    }

    /// <summary>
    /// 中间形状: 工作步骤左连接部门, 再自连接同部门内的上一个/下一个步骤
    /// </summary>
    /// <param name="queryable">工作步骤查询</param>
    /// <returns>中间形状查询</returns>
    private async Task<IQueryable<WorkStepJoinShape>> ProjectAsync(IQueryable<WorkStepEntity> queryable)
    {
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();
        IQueryable<WorkStepEntity> workSteps = await _workStepRepository.GetQueryableAsync();

        return from workStep in queryable
               join department in departments on workStep.DepartmentId equals department.Id into departmentJoined
               from department in departmentJoined.DefaultIfEmpty()
               join prev in workSteps
                   on new { workStep.DepartmentId, Sequence = workStep.Sequence - 1 }
                   equals new { prev.DepartmentId, Sequence = prev.Sequence } into prevJoined
               from prev in prevJoined.DefaultIfEmpty()
               join next in workSteps
                   on new { workStep.DepartmentId, Sequence = workStep.Sequence + 1 }
                   equals new { next.DepartmentId, Sequence = next.Sequence } into nextJoined
               from next in nextJoined.DefaultIfEmpty()
               select new WorkStepJoinShape
               {
                   WorkStep = workStep,
                   Department = department,
                   PrevWorkStep = prev,
                   NextWorkStep = next,
               };
    }
}
