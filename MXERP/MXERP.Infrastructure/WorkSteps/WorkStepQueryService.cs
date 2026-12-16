using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.WorkSteps.Queries;
using MXERP.Application.Summarys;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.WorkSteps;

/// <summary>
/// 工作步骤查询服务实现(对应 Java WorkStepQueryServiceImpl)
/// </summary>
/// <remarks>
/// 对应 Java 侧 WorkStepQueryMapper.xml: LEFT JOIN Department 取部门代码/名称, 再自连接 WorkStep 两次
/// (Sequence - 1 与 Sequence + 1, 同 DepartmentId 内) 取上一个/下一个步骤。查询直接使用
/// <see cref="MXERP.Application.Summarys.WorkStepSummary"/>, 关联摊平写在
/// <see cref="MXERP.Application.WorkSteps.WorkStepRegister"/> 里。
/// </remarks>
[ScopedService]
public sealed class WorkStepQueryService : IWorkStepQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public WorkStepQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<WorkStepDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.WorkStepSummary
            .Where(x => x.WorkStep.Id == id)
            .ProjectToType<WorkStepDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<WorkStepDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.WorkStepSummary
            .OrderBy(x => x.WorkStep.Sequence)
            .ProjectToType<WorkStepDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<WorkStepDto>> GetPageAsync(GetPageWorkStepsQuery query, CancellationToken cancellationToken = default)
    {
        var queryable = _context.WorkStepSummary
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.WorkStep.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.WorkStep.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<WorkStepDto> list = await queryable
            .OrderBy(x => x.WorkStep.Sequence)
            .PageBy(query)
            .ProjectToType<WorkStepDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<WorkStepDto>(totalCount, list);
    }
}
