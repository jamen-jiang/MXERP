using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Dictionaries;

/// <summary>
/// 字典工厂: 负责创建前的类型/名称唯一性校验
/// </summary>
[ScopedService]
public class DictionaryFactory
{
    private readonly IDictionaryRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">字典仓储</param>
    public DictionaryFactory(IDictionaryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建字典
    /// </summary>
    /// <param name="category">字典类型</param>
    /// <param name="name">字典类型名称</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>字典聚合</returns>
    public async Task<Dictionary> CreateAsync(string category, string name, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCategoryExcludeIdAsync(category, null, cancellationToken))
        {
            throw new UserFriendlyException($"字典类型{category}已存在!");
        }

        if (await _repository.IsExistByNameExcludeIdAsync(name, null, cancellationToken))
        {
            throw new UserFriendlyException($"字典类型名称{name}已存在!");
        }

        return new Dictionary(category, name, remark);
    }
}
