using Microsoft.EntityFrameworkCore;
using MXERP.Application.Attributes.Queries;
using MXERP.Domain.Attributes;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using AttributeEntity = MXERP.Domain.Attributes.Attribute;

namespace MXERP.Infrastructure.Attributes;

/// <summary>
/// 属性查询服务实现: 对应 Java 侧 AttributeQueryServiceImpl + AttributeQueryMapper.xml
/// <para>Java 的 XML 用两个嵌套 select(fetchType=eager) 带出属性项与校验规则, 这里改成按主键批量取子集合再做
/// <c>ToLookup</c> 回填 —— 一条主查询 + 两条子查询, 不会出现 Join 造成的行数放大。</para>
/// <para>Java 每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>缓存只在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 这一层不缓存也不读缓存。</para>
/// </summary>
[ScopedService]
public class AttributeQueryService : IAttributeQueryService
{
    private readonly IReadOnlyRepository<AttributeEntity> _attributeRepository;
    private readonly IReadOnlyRepository<AttributeItem> _attributeItemRepository;
    private readonly IReadOnlyRepository<AttributeValidateRule> _attributeValidateRuleRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attributeRepository">属性仓储</param>
    /// <param name="attributeItemRepository">属性项仓储</param>
    /// <param name="attributeValidateRuleRepository">属性校验规则仓储</param>
    public AttributeQueryService(
        IReadOnlyRepository<AttributeEntity> attributeRepository,
        IReadOnlyRepository<AttributeItem> attributeItemRepository,
        IReadOnlyRepository<AttributeValidateRule> attributeValidateRuleRepository)
    {
        _attributeRepository = attributeRepository;
        _attributeItemRepository = attributeItemRepository;
        _attributeValidateRuleRepository = attributeValidateRuleRepository;
    }

    /// <inheritdoc />
    public async Task<AttributeDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<AttributeEntity> queryable = await _attributeRepository.GetQueryableAsync();

        AttributeDto? dto = await queryable
            .Where(x => x.Id == id)
            .Select(x => new AttributeDto
            {
                Id = x.Id,
                ProductType = x.ProductType,
                Scope = x.Scope,
                Code = x.Code,
                Name = x.Name,
                IsKey = x.IsKey,
                InputType = x.InputType,
                DataType = x.DataType,
                IsRequired = x.IsRequired,
                IsFilter = x.IsFilter,
                Sort = x.Sort,
                Remark = x.Remark,
                CreatorId = x.CreatorId,
                Creator = x.Creator,
                CreationTime = x.CreationTime,
                LastModifierId = x.LastModifierId,
                LastModifier = x.LastModifier,
                LastModificationTime = x.LastModificationTime,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillChildrenAsync([dto], cancellationToken);

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<AttributeDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<AttributeEntity> queryable = await _attributeRepository.GetQueryableAsync();

        List<AttributeDto> list = await queryable
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.Id)
            .Select(x => new AttributeDto
            {
                Id = x.Id,
                ProductType = x.ProductType,
                Scope = x.Scope,
                Code = x.Code,
                Name = x.Name,
                IsKey = x.IsKey,
                InputType = x.InputType,
                DataType = x.DataType,
                IsRequired = x.IsRequired,
                IsFilter = x.IsFilter,
                Sort = x.Sort,
                Remark = x.Remark,
                CreatorId = x.CreatorId,
                Creator = x.Creator,
                CreationTime = x.CreationTime,
                LastModifierId = x.LastModifierId,
                LastModifier = x.LastModifier,
                LastModificationTime = x.LastModificationTime,
            })
            .ToListAsync(cancellationToken);

        await FillChildrenAsync(list, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<AttributeDto>> GetPageAsync(GetPageAttributesQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<AttributeEntity> queryable = await _attributeRepository.GetQueryableAsync();

        // productType / scope 精确, code / name 模糊(与 Java XML 一致)
        queryable = queryable
            .Where(x => x.ProductType == query.ProductType)
            .WhereIf(!query.Scope.IsNullOrWhiteSpace(), x => x.Scope == query.Scope!)
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<AttributeDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .Select(x => new AttributeDto
            {
                Id = x.Id,
                ProductType = x.ProductType,
                Scope = x.Scope,
                Code = x.Code,
                Name = x.Name,
                IsKey = x.IsKey,
                InputType = x.InputType,
                DataType = x.DataType,
                IsRequired = x.IsRequired,
                IsFilter = x.IsFilter,
                Sort = x.Sort,
                Remark = x.Remark,
                CreatorId = x.CreatorId,
                Creator = x.Creator,
                CreationTime = x.CreationTime,
                LastModifierId = x.LastModifierId,
                LastModifier = x.LastModifier,
                LastModificationTime = x.LastModificationTime,
            })
            .ToListAsync(cancellationToken);

        await FillChildrenAsync(list, cancellationToken);

        return new PagedResultDto<AttributeDto>(totalCount, list);
    }

    /// <summary>
    /// 批量回填属性项与校验规则
    /// </summary>
    /// <param name="attributes">已投影的属性响应列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillChildrenAsync(List<AttributeDto> attributes, CancellationToken cancellationToken)
    {
        if (attributes.Count == 0)
        {
            return;
        }

        List<long> attributeIds = attributes.Select(x => x.Id).ToList();

        IQueryable<AttributeItem> itemQueryable = await _attributeItemRepository.GetQueryableAsync();
        ILookup<long?, AttributeItemDto> items = itemQueryable
            .Where(x => x.AttributeId != null && attributeIds.Contains(x.AttributeId.Value))
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.Id)
            .Select(x => new AttributeItemDto
            {
                Id = x.Id,
                AttributeId = x.AttributeId,
                Value = x.Value,
                Name = x.Name,
                IsDefault = x.IsDefault,
                Sort = x.Sort,
            })
            .ToLookup(x => x.AttributeId);

        IQueryable<AttributeValidateRule> ruleQueryable = await _attributeValidateRuleRepository.GetQueryableAsync();
        ILookup<long?, AttributeValidateRuleDto> rules = ruleQueryable
            .Where(x => x.AttributeId != null && attributeIds.Contains(x.AttributeId.Value))
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.Id)
            .Select(x => new AttributeValidateRuleDto
            {
                Id = x.Id,
                AttributeId = x.AttributeId,
                Expression = x.Expression,
                ErrorMessage = x.ErrorMessage,
                Sort = x.Sort,
            })
            .ToLookup(x => x.AttributeId);

        foreach (AttributeDto attribute in attributes)
        {
            attribute.AttributeItems = items[(long?)attribute.Id].ToList();
            attribute.AttributeValidateRules = rules[(long?)attribute.Id].ToList();
        }
    }
}
