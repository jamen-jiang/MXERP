using Snow.DependencyInjection;
using Snow.Exceptions;
using MXERP.Domain.Common.Enums;

namespace MXERP.Domain.SerialNumbers;

[ScopedService]
public class SerialNumberDomainService
{
    private readonly ISerialNumberRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">流水号仓储</param>
    public SerialNumberDomainService(ISerialNumberRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 修改流水号(按Id查询后修改)
    /// </summary>
    /// <param name="id">流水号Id</param>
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
    public async Task<SerialNumber> ModifyAsync(long id, string type, string prefix, string? dateFormat, int pad, string padSymbol, bool isSplit, string splitSymbol, string? rule, CancellationToken cancellationToken = default)
    {
        SerialNumber? serialNumber = await _repository.FindAsync(id, cancellationToken);
        if (serialNumber is null)
        {
            throw new UserFriendlyException("流水号不存在!");
        }

        await ModifyAsync(serialNumber, type, prefix, dateFormat, pad, padSymbol, isSplit, splitSymbol, rule, cancellationToken);
        return serialNumber;
    }

    /// <summary>
    /// 修改流水号(使用已有聚合, 避免重复查询)
    /// </summary>
    /// <param name="serialNumber">流水号聚合</param>
    /// <param name="type">类型</param>
    /// <param name="prefix">前缀</param>
    /// <param name="dateFormat">时间格式(可空)</param>
    /// <param name="pad">补充数量</param>
    /// <param name="padSymbol">补充符号</param>
    /// <param name="isSplit">是否分割</param>
    /// <param name="splitSymbol">分割符号</param>
    /// <param name="rule">规则(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(SerialNumber serialNumber, string type, string prefix, string? dateFormat, int pad, string padSymbol, bool isSplit, string splitSymbol, string? rule, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByTypeExcludeIdAsync(type, serialNumber.Id, cancellationToken))
        {
            throw new UserFriendlyException($"类型{type}已存在!");
        }

        if (await _repository.IsExistByPrefixExcludeIdAsync(prefix, serialNumber.Id, cancellationToken))
        {
            throw new UserFriendlyException($"前缀{prefix}已存在!");
        }

        serialNumber.Modify(type, prefix, dateFormat, pad, padSymbol, isSplit, splitSymbol, rule);
    }
}
