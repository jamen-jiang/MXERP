using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SerialNumbers.Queries;
using MXERP.Domain.SerialNumbers;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SerialNumbers;

/// <summary>
/// 流水号查询服务实现: 对应 Java 侧 SerialNumberQueryServiceImpl + SerialNumberQueryMapper.xml
/// <para>Java 的 XML 是单表查询, 没有 JOIN; <c>AND IsDeleted = 0</c> 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>投影走 <c>ProjectToType</c>, 成员名与实体完全对齐, 因此不需要额外的 IRegister 映射。</para>
/// </summary>
[ScopedService]
public class SerialNumberQueryService : ISerialNumberQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public SerialNumberQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<SerialNumberDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.SerialNumber
            .Where(x => x.Id == id)
            .ProjectToType<SerialNumberDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SerialNumberDto>> GetPageAsync(GetPageSerialNumbersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<SerialNumber> queryable = _context.SerialNumber;

        // Java 侧 type 是精确匹配(AND s.Type = #{query.type}), 不是模糊
        queryable = queryable.WhereIf(!query.Type.IsNullOrWhiteSpace(), x => x.Type == query.Type);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY s.CreationTime DESC
        List<SerialNumberDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<SerialNumberDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SerialNumberDto>(totalCount, list);
    }
}