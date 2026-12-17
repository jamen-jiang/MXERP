using Snow.DependencyInjection;

namespace MXERP.Domain.Currencies;

/// <summary>
/// 币种领域服务: 存在则修改, 不存在则创建
/// </summary>
[ScopedService]
public class CurrencyDomainService
{
    private readonly CurrencyFactory _factory;
    private readonly ICurrencyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">工厂</param>
    /// <param name="repository">仓储</param>
    public CurrencyDomainService(CurrencyFactory factory, ICurrencyRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 导入生成货币(存在则修改, 不存在则创建)
    /// </summary>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="symbol">符号</param>
    /// <param name="acceptRate">接受汇率</param>
    /// <param name="adjustRate">调整汇率</param>
    /// <param name="isStandard">是否标准</param>
    /// <param name="isEnable">是否启用</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回货币</returns>
    public async Task<Currency> ImportGenerateAsync(string code, string name, string symbol, decimal acceptRate, decimal adjustRate, bool isStandard, bool isEnable, CancellationToken cancellationToken = default)
    {
        Currency? model = await _repository.GetByCodeAsync(code, cancellationToken);
        if (model is null)
        {
            return await _factory.CreateAsync(code, name, symbol, acceptRate, adjustRate, isStandard, isEnable, cancellationToken);
        }

        model.Modify(name, symbol, acceptRate, adjustRate, isStandard, isEnable);
        return model;
    }
}
