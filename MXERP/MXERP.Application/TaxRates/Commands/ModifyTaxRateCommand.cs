using MXERP.Domain.TaxRates;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.TaxRates.Commands;

/// <summary>
/// 修改税率命令(对应 Java 的 ModifyTaxRateCommand)
/// </summary>
/// <remarks>继承 <see cref="AddTaxRateCommand"/>, 只多一个 Id, 与 Java 的 ModifyTaxRateCommand extends AddTaxRateCommand 一致。</remarks>
public sealed class ModifyTaxRateCommand : AddTaxRateCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">税率Id</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="rate">税率值</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    public ModifyTaxRateCommand(long id, string code, string name, decimal rate, int? sort, string? remark)
        : base(code, name, rate, sort, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 税率Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改税率处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddTaxRateCommand"/>, 因此也带返回值, 返回被修改的税率Id。</remarks>
[TransientService]
public sealed class ModifyTaxRateCommandHandler : ICommandHandler<ModifyTaxRateCommand, long>
{
    private readonly ITaxRateRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">税率仓储</param>
    public ModifyTaxRateCommandHandler(ITaxRateRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.TaxRate, "command.Id")]
    public async Task<long> HandleAsync(ModifyTaxRateCommand command, CancellationToken cancellationToken)
    {
        TaxRate taxRate = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException("税率不存在!");

        // 与 Java 一致: 修改不动 code, 只改其余字段
        taxRate.Modify(command.Name, command.Rate, command.Sort, command.Remark);

        await _repository.UpdateAsync(taxRate, autoSave: true, cancellationToken: cancellationToken);

        return taxRate.Id;
    }
}
