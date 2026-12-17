using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Dictionaries;

/// <summary>
/// 字典领域服务
/// </summary>
[ScopedService]
public class DictionaryDomainService
{
    private readonly DictionaryFactory _factory;
    private readonly IDictionaryRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">字典工厂</param>
    /// <param name="repository">字典仓储</param>
    public DictionaryDomainService(DictionaryFactory factory, IDictionaryRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 修改(按Id查询后修改)
    /// </summary>
    /// <param name="id">字典Id</param>
    /// <param name="category">字典类型</param>
    /// <param name="name">字典类型名称</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>字典聚合</returns>
    public async Task<Dictionary> ModifyAsync(long id, string category, string name, string? remark, CancellationToken cancellationToken = default)
    {
        Dictionary? model = await _repository.FindAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("字典不存在!");
        }

        await ModifyAsync(model, category, name, remark, cancellationToken);
        return model;
    }

    /// <summary>
    /// 同步字典项列表(输入里有则更新/新增, 没有则标记删除)
    /// </summary>
    /// <param name="dictionary">字典</param>
    /// <param name="dictionaryItems">字典项列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task SyncDictionaryItemsAsync(Dictionary dictionary, IReadOnlyList<DictionaryItemData>? dictionaryItems, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DictionaryItemData> inputs = dictionaryItems ?? Array.Empty<DictionaryItemData>();

        HashSet<string> values = new(StringComparer.Ordinal);
        foreach (DictionaryItemData data in inputs)
        {
            if (!values.Add(data.Value))
            {
                throw new UserFriendlyException($"字典项 {data.Value} 已存在!");
            }
        }

        IEnumerable<DictionaryItem> toRemoves = dictionary.GetDictionaryItems().Where(a => !values.Contains(a.Value));
        foreach (DictionaryItem item in toRemoves)
        {
            dictionary.DeleteItem(item.Id);
        }

        Dictionary<string, long> existingDict = dictionary.GetDictionaryItems()
            .GroupBy(x => x.Value, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (DictionaryItemData item in inputs)
        {
            if (existingDict.TryGetValue(item.Value, out long id))
            {
                dictionary.ModifyItem(id, item.Value, item.Label, item.Sort, item.Remark);
            }
            else
            {
                dictionary.AddItem(item.Value, item.Label, item.Sort, item.Remark);
            }
        }

        return Task.CompletedTask;
    }

    private async Task ModifyAsync(Dictionary model, string category, string name, string? remark, CancellationToken cancellationToken)
    {
        if (await _repository.IsExistByCategoryExcludeIdAsync(category, model.Id, cancellationToken))
        {
            throw new UserFriendlyException($"字典类型{category}已存在!");
        }

        if (await _repository.IsExistByNameExcludeIdAsync(name, model.Id, cancellationToken))
        {
            throw new UserFriendlyException($"字典类型名称{name}已存在!");
        }

        model.Modify(category, name, remark);
    }
}
