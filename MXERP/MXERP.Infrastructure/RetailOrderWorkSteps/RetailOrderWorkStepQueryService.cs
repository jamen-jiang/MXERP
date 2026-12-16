using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.RetailOrderWorkSteps.Queries;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.RetailOrderWorkSteps;

/// <summary>
/// 散镜订单工作步骤查询服务实现(对应 Java RetailOrderWorkStepQueryServiceImpl)
/// </summary>
/// <remarks>
/// 对应 Java 侧 RetailOrderWorkStepQueryMapper.xml: LEFT JOIN Department 取部门代码/名称, 再自连接 RetailOrderWorkStep 两次
/// (Sequence - 1 与 Sequence + 1, 同 DepartmentId 内) 取上一个/下一个步骤。查询直接使用
/// <see cref="MXERP.Application.Summarys.RetailOrderWorkStepSummary"/>, 关联摊平写在
/// <see cref="MXERP.Application.RetailOrderWorkSteps.RetailOrderWorkStepRegister"/> 里。
/// </remarks>
[ScopedService]
public sealed class RetailOrderWorkStepQueryService : IRetailOrderWorkStepQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public RetailOrderWorkStepQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<RetailOrderWorkStepDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.RetailOrderWorkStepSummary
            .Where(x => x.WorkStep.Id == id)
            .ProjectToType<RetailOrderWorkStepDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<RetailOrderWorkStepDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.RetailOrderWorkStepSummary
            .OrderBy(x => x.WorkStep.Sequence)
            .ProjectToType<RetailOrderWorkStepDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<RetailOrderWorkStepDto>> GetPageAsync(GetPageRetailOrderWorkStepsQuery query, CancellationToken cancellationToken = default)
    {
        var queryable = _context.RetailOrderWorkStepSummary
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.WorkStep.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.WorkStep.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<RetailOrderWorkStepDto> list = await queryable
            .OrderBy(x => x.WorkStep.Sequence)
            .PageBy(query)
            .ProjectToType<RetailOrderWorkStepDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<RetailOrderWorkStepDto>(totalCount, list);
    }
}
