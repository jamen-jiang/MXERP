using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.CustomerGroups.Queries;
using MXERP.Domain.CustomerGroups;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.CustomerGroups;

/// <summary>
/// 客户分组查询服务实现
/// </summary>
[ScopedService]
public class CustomerGroupQueryService : ICustomerGroupQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public CustomerGroupQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<CustomerGroupDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.CustomerGroupSummary
            .Where(x => x.CustomerGroup.Id == id)
            .ProjectToType<CustomerGroupDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<CustomerGroupDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.CustomerGroupSummary
            .OrderByDescending(x => x.CustomerGroup.CreationTime)
            .ProjectToType<CustomerGroupDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<CustomerGroupDto>> GetPageAsync(GetPageCustomerGroupsQuery query, CancellationToken cancellationToken = default)
    {
        var queryable = _context.CustomerGroupSummary
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.CustomerGroup.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.CustomerGroup.Name.Contains(query.Name!));

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<CustomerGroupDto> list = await queryable
            .OrderByDescending(x => x.CustomerGroup.CreationTime)
            .PageBy(query)
            .ProjectToType<CustomerGroupDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<CustomerGroupDto>(totalCount, list);
    }
}
