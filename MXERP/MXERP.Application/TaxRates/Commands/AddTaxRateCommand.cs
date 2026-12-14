using MXERP.Domain.TaxRates;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.TaxRates.Commands;

/// <summary>
/// 添加税率命令: 返回新税率Id(对应 Java 的 AddTaxRateCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyTaxRateCommand extends AddTaxRateCommand。
/// </remarks>
public class AddTaxRateCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="rate">税率值</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    public AddTaxRateCommand(string code, string name, decimal rate, int? sort, string? remark)
    {
        Code = code;
        Name = name;
        Rate = rate;
        Sort = sort;
        Remark = remark;
    }

    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 税率值
    /// </summary>
    public decimal Rate { get; private set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加税率处理器
/// </summary>
[TransientService]
public sealed class AddTaxRateCommandHandler : ICommandHandler<AddTaxRateCommand, long>
{
    private readonly ITaxRateFactory _factory;
    private readonly ITaxRateRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">税率工厂</param>
    /// <param name="repository">税率仓储</param>
    public AddTaxRateCommandHandler(ITaxRateFactory factory, ITaxRateRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddTaxRateCommand command, CancellationToken cancellationToken)
    {
        TaxRate taxRate = await _factory.CreateAsync(
            command.Code,
            command.Name,
            command.Rate,
            command.Sort,
            command.Remark,
            cancellationToken
        );

        await _repository.InsertAsync(taxRate, autoSave: true, cancellationToken: cancellationToken);

        return taxRate.Id;
    }
}
