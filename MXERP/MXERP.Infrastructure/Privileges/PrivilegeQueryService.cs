using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Privileges.Queries;
using MXERP.Domain.Privileges;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Privileges;

/// <summary>
/// 权限查询服务实现(对应 Java 的 PrivilegeQueryServiceImpl)
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class PrivilegeQueryService : IPrivilegeQueryService
{
    private readonly IReadOnlyRepository<Privilege> _privilegeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="privilegeRepository">权限仓储</param>
    public PrivilegeQueryService(IReadOnlyRepository<Privilege> privilegeRepository)
    {
        _privilegeRepository = privilegeRepository;
    }

    /// <inheritdoc />
    public async Task<List<PrivilegeDto>> GetListByMasterAsync(string master, long masterValue, CancellationToken cancellationToken = default)
    {
        IQueryable<Privilege> queryable = await _privilegeRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Master == master && x.MasterValue == masterValue)
            .ProjectToType<PrivilegeDto>()
            .ToListAsync(cancellationToken);
    }
}
