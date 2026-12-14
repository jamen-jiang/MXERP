using MXERP.Domain.Currencies;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Currencies.Commands;

/// <summary>
/// 添加币种命令: 返回新币种Id(对应 Java 的 AddCurrencyCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyCurrencyCommand extends AddCurrencyCommand。
/// </remarks>
public class AddCurrencyCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">币种代码</param>
    /// <param name="name">币种名称</param>
    /// <param name="symbol">币种符号</param>
    /// <param name="acceptRate">汇率</param>
    /// <param name="adjustRate">调整率</param>
    /// <param name="isStandard">是否本位币</param>
    /// <param name="isEnable">是否启用</param>
    /// <remarks>
    /// 参数不用 bool?: System.Text.Json 要求构造器参数类型与属性类型一致, 缺字段自然为 false, 与 Java 的 requireNonNullElse(..., false) 等价。
    /// </remarks>
    public AddCurrencyCommand(string code, string name, string symbol, decimal acceptRate, decimal adjustRate, bool isStandard, bool isEnable)
    {
        Code = code;
        Name = name;
        Symbol = symbol;
        AcceptRate = acceptRate;
        AdjustRate = adjustRate;

        IsStandard = isStandard;
        IsEnable = isEnable;
    }

    /// <summary>
    /// 币种代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 币种名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 币种符号
    /// </summary>
    public string Symbol { get; private set; }

    /// <summary>
    /// 汇率
    /// </summary>
    public decimal AcceptRate { get; private set; }

    /// <summary>
    /// 调整率
    /// </summary>
    public decimal AdjustRate { get; private set; }

    /// <summary>
    /// 是否本位币
    /// </summary>
    public bool IsStandard { get; private set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; private set; }
}

/// <summary>
/// 添加币种处理器
/// </summary>
[TransientService]
public sealed class AddCurrencyCommandHandler : ICommandHandler<AddCurrencyCommand, long>
{
    private readonly ICurrencyFactory _factory;
    private readonly ICurrencyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">币种工厂</param>
    /// <param name="repository">币种仓储</param>
    public AddCurrencyCommandHandler(ICurrencyFactory factory, ICurrencyRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddCurrencyCommand command, CancellationToken cancellationToken)
    {
        Currency currency = await _factory.CreateAsync(
            command.Code,
            command.Name,
            command.Symbol,
            command.AcceptRate,
            command.AdjustRate,
            command.IsStandard,
            command.IsEnable,
            cancellationToken
        );

        await _repository.InsertAsync(currency, autoSave: true, cancellationToken: cancellationToken);

        return currency.Id;
    }
}
