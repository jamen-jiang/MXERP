using MXERP.Domain.Currencies;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Currencies.Commands;

/// <summary>
/// 修改币种命令(对应 Java 的 ModifyCurrencyCommand)
/// </summary>
/// <remarks>继承 <see cref="AddCurrencyCommand"/>, 只多一个 Id, 与 Java 的 ModifyCurrencyCommand extends AddCurrencyCommand 一致。</remarks>
public sealed class ModifyCurrencyCommand : AddCurrencyCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">币种Id</param>
    /// <param name="code">币种代码</param>
    /// <param name="name">币种名称</param>
    /// <param name="symbol">币种符号</param>
    /// <param name="acceptRate">汇率</param>
    /// <param name="adjustRate">调整率</param>
    /// <param name="isStandard">是否本位币</param>
    /// <param name="isEnable">是否启用</param>
    public ModifyCurrencyCommand(long id, string code, string name, string symbol, decimal acceptRate, decimal adjustRate, bool isStandard, bool isEnable)
        : base(code, name, symbol, acceptRate, adjustRate, isStandard, isEnable)
    {
        Id = id;
    }

    /// <summary>
    /// 币种Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改币种处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddCurrencyCommand"/>, 因此也带返回值, 返回被修改的币种Id。</remarks>
[TransientService]
public sealed class ModifyCurrencyCommandHandler : ICommandHandler<ModifyCurrencyCommand, long>
{
    private readonly ICurrencyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">币种仓储</param>
    public ModifyCurrencyCommandHandler(ICurrencyRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Currency, "command.Id")]
    public async Task<long> HandleAsync(ModifyCurrencyCommand command, CancellationToken cancellationToken)
    {
        Currency currency = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"币种{command.Id}不存在!");

        // 与 Java 一致: 修改不动 code, 只改其余字段
        currency.Modify(
            command.Name,
            command.Symbol,
            command.AcceptRate,
            command.AdjustRate,
            command.IsStandard,
            command.IsEnable
        );

        await _repository.UpdateAsync(currency, autoSave: true, cancellationToken: cancellationToken);

        return currency.Id;
    }
}
