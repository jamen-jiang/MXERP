using MXERP.Domain.Currencies;
using Snow.Messaging;

namespace MXERP.Application.Currencies.Commands;

/// <summary>
/// 导入币种命令: 不存在则新建, 存在则修改(对应 Java 的 ImportCurrencyCommand)
/// </summary>
public sealed class ImportCurrencyCommand : ICommand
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
    public ImportCurrencyCommand(string code, string name, string symbol, decimal acceptRate, decimal adjustRate, bool isStandard, bool isEnable)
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
/// 导入币种处理器: 走领域服务的 importGenerate 语义
/// </summary>
public sealed class ImportCurrencyCommandHandler : ICommandHandler<ImportCurrencyCommand>
{
    private readonly ICurrencyDomainService _domainService;
    private readonly ICurrencyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">币种领域服务</param>
    /// <param name="repository">币种仓储</param>
    public ImportCurrencyCommandHandler(ICurrencyDomainService domainService, ICurrencyRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportCurrencyCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        Currency currency = await _domainService.ImportGenerateAsync(
            command.Code,
            command.Name,
            command.Symbol,
            command.AcceptRate,
            command.AdjustRate,
            command.IsStandard,
            command.IsEnable,
            cancellationToken
        );

        // 领域服务返回的是「新建的实体」或「查出来改过的实体」, 用 Id 判断走新增还是更新
        if (currency.Id == 0)
        {
            await _repository.InsertAsync(currency, autoSave: true, cancellationToken: cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(currency, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
