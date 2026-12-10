using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Attributes.Queries;
using MXERP.Domain.Attributes;
using MXERP.Domain.Common.Enums;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using AttributeEntity = MXERP.Domain.Attributes.Attribute;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Attributes;

/// <summary>
/// 属性查询服务实现: 对应 Java 侧 AttributeQueryServiceImpl + AttributeQueryMapper.xml
/// <para>投影走 Mapster 的 <c>ProjectToType</c> + <see cref="MXERP.Application.Attributes.AttributeRegister"/>:
/// 主表按成员名对齐, 两个子集合的 ORDER BY 写在 Profile 里, 与 Java 的嵌套 select(fetchType=eager) 等价。</para>
/// <para>一次投影里带两个集合导航, 关系型提供程序默认会拼成一条带 JOIN 的大 SQL(items × rules 行数放大);
/// Snow 的 UseSqlServer 扩展里全局配了 <c>UseQuerySplittingBehavior(SplitQuery)</c>, EF 会把集合投影拆成多条 SQL, 代价与
/// 原来"一条主查询 + 两条子查询"持平。</para>
/// <para>Java 每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责(集合投影里同样生效), 这里不再重复。</para>
/// <para>缓存只在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 这一层不缓存也不读缓存。</para>
/// </summary>
[ScopedService]
public class AttributeQueryService : IAttributeQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public AttributeQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AttributeDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.Attribute
            .Where(x => x.Id == id)
            .ProjectToType<AttributeDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<AttributeDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        // Java 的 getList 是 ORDER BY a.Sort
        return await _context.Attribute
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.Id)
            .ProjectToType<AttributeDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<AttributeDto>> GetListByProductTypeAndScopeAsync(string productType, AttributeScopeEnum scope, CancellationToken cancellationToken = default)
    {
        if (productType.IsNullOrWhiteSpace()
            || !Enum.TryParse(productType, ignoreCase: true, out ProductTypeEnum parsedType))
        {
            return [];
        }

        string productTypeName = parsedType.ToString();
        string scopeName = scope.ToString();
        return await _context.Attribute
            .Where(x => x.ProductType == productTypeName && x.Scope == scopeName)
            .OrderBy(x => x.Sort ?? 0)
            .ThenBy(x => x.Code)
            .Select(x => new AttributeDto
            {
                ProductType = x.ProductType,
                Scope = x.Scope,
                Code = x.Code,
                Name = x.Name,
                IsRequired = x.IsRequired,
                Sort = x.Sort,
            })
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<AttributeDto>> GetPageAsync(GetPageAttributesQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<AttributeEntity> queryable = _context.Attribute;

        // productType / scope 精确, code / name 模糊(与 Java XML 一致)
        queryable = queryable
            .Where(x => x.ProductType == query.ProductType)
            .WhereIf(!query.Scope.IsNullOrWhiteSpace(), x => x.Scope == query.Scope!)
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // PageBy 接收分页请求(页码从 1 开始), 内部换算成 Skip/Take; 排序与 Java 的 ORDER BY a.CreationTime DESC 一致
        List<AttributeDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<AttributeDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<AttributeDto>(totalCount, list);
    }
}