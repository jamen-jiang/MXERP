using MXERP.Domain.TaxRates;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.TaxRates.Commands;

/// <summary>
/// 导入税率命令: 代码不存在则新建, 已存在则改名称/税率值/排序/备注
/// </summary>
public sealed class ImportTaxRateCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="rate">税率值</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    public ImportTaxRateCommand(string code, string name, decimal rate, int? sort, string? remark)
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
/// 导入税率处理器: 按代码做 upsert
/// </summary>
[TransientService]
public sealed class ImportTaxRateCommandHandler : ICommandHandler<ImportTaxRateCommand>
{
    private readonly ITaxRateFactory _factory;
    private readonly ITaxRateRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">税率工厂</param>
    /// <param name="repository">税率仓储</param>
    public ImportTaxRateCommandHandler(ITaxRateFactory factory, ITaxRateRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportTaxRateCommand command, CancellationToken cancellationToken)
    {
        TaxRate? taxRate = await _repository.GetByCodeAsync(command.Code, cancellationToken);

        if (taxRate is null)
        {
            taxRate = await _factory.CreateAsync(
                command.Code,
                command.Name,
                command.Rate,
                command.Sort,
                command.Remark,
                cancellationToken
            );

            await _repository.InsertAsync(taxRate, autoSave: true, cancellationToken: cancellationToken);
        }
        else
        {
            taxRate.Modify(command.Name, command.Rate, command.Sort, command.Remark);

            await _repository.UpdateAsync(taxRate, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
