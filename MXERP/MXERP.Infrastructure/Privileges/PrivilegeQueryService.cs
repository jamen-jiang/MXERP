using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Privileges.Queries;
using MXERP.Domain.Privileges;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Privileges;

/// <summary>
/// 权限查询服务实现(对应 Java 的 PrivilegeQueryServiceImpl)
/// </summary>
[ScopedService]
public class PrivilegeQueryService : IPrivilegeQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public PrivilegeQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<PrivilegeDto>> GetListByMasterAsync(string master, long masterValue, CancellationToken cancellationToken = default)
    {
        return await _context.Privilege
            .Where(x => x.Master == master && x.MasterValue == masterValue)
            .ProjectToType<PrivilegeDto>()
            .ToListAsync(cancellationToken);
    }
}