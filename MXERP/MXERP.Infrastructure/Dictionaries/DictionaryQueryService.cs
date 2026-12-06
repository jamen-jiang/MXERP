using Microsoft.EntityFrameworkCore;
using Mapster;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Dictionaries.Queries;
using MXERP.Domain.Dictionaries;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Dictionaries;

/// <summary>
/// 字典查询服务(对应 Java 的 DictionaryQueryServiceImpl)
/// <para>投影统一走 <c>ProjectToType</c>: 字典项的排序在
/// <c>DictionaryMappingProfile</c> 里声明, 由 Mapster 翻译成 SQL 的 ORDER BY。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class DictionaryQueryService : IDictionaryQueryService
{
    private readonly IReadOnlyRepository<Dictionary> _dictionaryRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dictionaryRepository">字典只读仓储</param>
    public DictionaryQueryService(
        IReadOnlyRepository<Dictionary> dictionaryRepository)
    {
        _dictionaryRepository = dictionaryRepository;
    }

    /// <inheritdoc />
    public async Task<DictionaryDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Dictionary> queryable = await _dictionaryRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == id)
            .ProjectToType<DictionaryDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<DictionaryDto>> GetPageAsync(GetPageDictionariesQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Dictionary> queryable = await _dictionaryRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Category.IsNullOrWhiteSpace(), x => x.Category.Contains(query.Category!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<DictionaryDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<DictionaryDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<DictionaryDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<ComboBoxDto>> GetComboBoxsAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Dictionary> queryable = await _dictionaryRepository.GetQueryableAsync();

        // 与 Java 的 getComboBoxs 一致: 取全部字典(带字典项), 顺序同 getList 的 CreatedOn DESC,
        // 没有字典项的类型不进下拉框(在 SQL 里用 Any 过滤, 不用加载到内存再判断)
        return await queryable
            .Where(x => x.DictionaryItems.Any())
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<ComboBoxDto>()
            .ToListAsync(cancellationToken);
    }
}
