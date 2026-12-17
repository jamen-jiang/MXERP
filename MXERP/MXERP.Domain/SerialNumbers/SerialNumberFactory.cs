using Snow.DependencyInjection;
using Snow.Exceptions;
using MXERP.Domain.Common.Enums;

namespace MXERP.Domain.SerialNumbers;

[ScopedService]
public class SerialNumberFactory
{
    private readonly ISerialNumberRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">流水号仓储</param>
    public SerialNumberFactory(ISerialNumberRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建流水号
    /// </summary>
    /// <param name="type">类型</param>
    /// <param name="prefix">前缀</param>
    /// <param name="dateFormat">时间格式(可空)</param>
    /// <param name="pad">补充数量</param>
    /// <param name="padSymbol">补充符号</param>
    /// <param name="isSplit">是否分割</param>
    /// <param name="splitSymbol">分割符号</param>
    /// <param name="rule">规则(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>流水号聚合</returns>
    public async Task<SerialNumber> CreateAsync(string type, string prefix, string? dateFormat, int pad, string padSymbol, bool isSplit, string splitSymbol, string? rule, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByTypeExcludeIdAsync(type, null, cancellationToken))
        {
            throw new UserFriendlyException($"类型{type}已存在!");
        }

        if (await _repository.IsExistByPrefixExcludeIdAsync(prefix, null, cancellationToken))
        {
            throw new UserFriendlyException($"前缀{prefix}已存在!");
        }

        return new SerialNumber(type, prefix, dateFormat, pad, padSymbol, isSplit, splitSymbol, rule);
    }
}
