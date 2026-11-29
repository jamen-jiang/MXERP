using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Dictionaries.Queries;
using MXERP.Domain.Dictionaries;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Dictionaries;

/// <summary>
/// 字典查询服务(对应 Java 的 DictionaryQueryServiceImpl)
/// </summary>
[ScopedService]
public class DictionaryQueryService : IDictionaryQueryService
{
    private readonly IReadOnlyRepository<Dictionary> _dictionaryRepository;
    private readonly IReadOnlyRepository<DictionaryItem> _dictionaryItemRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dictionaryRepository">字典只读仓储</param>
    /// <param name="dictionaryItemRepository">字典项只读仓储</param>
    public DictionaryQueryService(
        IReadOnlyRepository<Dictionary> dictionaryRepository,
        IReadOnlyRepository<DictionaryItem> dictionaryItemRepository)
    {
        _dictionaryRepository = dictionaryRepository;
        _dictionaryItemRepository = dictionaryItemRepository;
    }

    /// <inheritdoc />
    public async Task<DictionaryDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Dictionary> queryable = await _dictionaryRepository.GetQueryableAsync();

        Dictionary? model = await queryable
            .Include(x => x.DictionaryItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return model is null ? null : ToDto(model);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<DictionaryDto>> GetPageAsync(GetPageDictionariesQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<Dictionary> queryable = await _dictionaryRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Category.IsNullOrWhiteSpace(), x => x.Category.Contains(query.Category!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 字典项挂在聚合内的集合上: 先分页拿字典, 再按字典Id批量取项, 避免 Join 把行数放大影响分页
        List<Dictionary> models = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        if (models.Count == 0)
        {
            return new PagedResultDto<DictionaryDto>(totalCount, []);
        }

        long[] ids = models.Select(x => x.Id).ToArray();
        IQueryable<DictionaryItem> itemQueryable = await _dictionaryItemRepository.GetQueryableAsync();
        List<DictionaryItem> items = await itemQueryable
            .Where(x => x.DictionaryId != null && ids.Contains(x.DictionaryId.Value))
            .ToListAsync(cancellationToken);

        ILookup<long?, DictionaryItem> itemLookup = items.ToLookup(x => x.DictionaryId);
        List<DictionaryDto> list = models.Select(model => ToDto(model, itemLookup)).ToList();

        return new PagedResultDto<DictionaryDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<ComboBoxDto>> GetComboBoxsAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Dictionary> queryable = await _dictionaryRepository.GetQueryableAsync();

        List<Dictionary> models = await queryable
            .Include(x => x.DictionaryItems)
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);

        List<ComboBoxDto> result = [];
        foreach (Dictionary model in models)
        {
            List<DictionaryItem> items = SortItems(model.GetDictionaryItems());

            // 与 Java 一致: 没有字典项的类型不进下拉框
            if (items.Count == 0)
            {
                continue;
            }

            result.Add(new ComboBoxDto
            {
                Category = model.Category,
                ComboBoxItems = items.Select(item => new ComboBoxItemDto { Value = item.Value, Label = item.Label }).ToList(),
            });
        }

        return result;
    }

    private static DictionaryDto ToDto(Dictionary model, ILookup<long?, DictionaryItem>? itemLookup = null)
    {
        IEnumerable<DictionaryItem> items = itemLookup is null ? model.GetDictionaryItems() : itemLookup[model.Id];

        return new DictionaryDto
        {
            Id = model.Id,
            Category = model.Category,
            Name = model.Name,
            Remark = model.Remark,
            CreatorId = model.CreatorId,
            Creator = model.Creator,
            CreationTime = model.CreationTime,
            LastModifierId = model.LastModifierId,
            LastModifier = model.LastModifier,
            LastModificationTime = model.LastModificationTime,
            DictionaryItems = SortItems(items)
                .Select(item => new DictionaryItemDto
                {
                    Id = item.Id,
                    DictionaryId = item.DictionaryId,
                    Value = item.Value,
                    Label = item.Label,
                    Sort = item.Sort,
                    Remark = item.Remark,
                })
                .ToList(),
        };
    }

    /// <summary>
    /// 字典项排序: 与 Java 的 Comparator.comparing(sort).nullsLast 一致, Sort 为空的排在最后
    /// </summary>
    /// <param name="items">字典项</param>
    /// <returns>排好序的列表</returns>
    private static List<DictionaryItem> SortItems(IEnumerable<DictionaryItem> items)
    {
        return items
            .OrderBy(item => item.Sort is null)
            .ThenBy(item => item.Sort)
            .ThenBy(item => item.Id)
            .ToList();
    }
}
