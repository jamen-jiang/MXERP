using MXERP.Domain.SpecAttributes;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpecAttributes.Commands;

/// <summary>
/// 添加属性命令: 返回新属性Id(对应 Java 的 AddSpecAttributeCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifySpecAttributeCommand extends AddSpecAttributeCommand。
/// </remarks>
public class AddSpecAttributeCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="code">属性代码</param>
    /// <param name="name">属性名称</param>
    /// <param name="inputType">输入类型</param>
    /// <param name="dataType">数据类型</param>
    /// <param name="sort">排序(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="attributeItems">属性项列表(可空)</param>
    /// <param name="attributeValidateRules">属性校验规则列表(可空)</param>
    public AddSpecAttributeCommand(string productType, string code, string name, string inputType, string dataType, int? sort, string? remark, IReadOnlyList<SpecAttributeItemPayload>? attributeItems, IReadOnlyList<SpecAttributeValidateRulePayload>? attributeValidateRules)
    {
        ProductType = productType;
        Code = code;
        Name = name;
        InputType = inputType;
        DataType = dataType;
        Sort = sort;
        Remark = remark;
        SpecAttributeItems = attributeItems ?? [];
        SpecAttributeValidateRules = attributeValidateRules ?? [];
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; }

    /// <summary>
    /// 属性代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 属性名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 输入类型
    /// </summary>
    public string InputType { get; private set; }

    /// <summary>
    /// 数据类型
    /// </summary>
    public string DataType { get; private set; }

    /// <summary>
    /// 排序(可空)
    /// </summary>
    public int? Sort { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 属性项列表
    /// </summary>
    public IReadOnlyList<SpecAttributeItemPayload> SpecAttributeItems { get; private set; }

    /// <summary>
    /// 属性校验规则列表
    /// </summary>
    public IReadOnlyList<SpecAttributeValidateRulePayload> SpecAttributeValidateRules { get; private set; }
}

/// <summary>
/// 添加属性命令处理器
/// </summary>
[TransientService]
public sealed class AddSpecAttributeCommandHandler : ICommandHandler<AddSpecAttributeCommand, long>
{
    private readonly SpecAttributeFactory _factory;
    private readonly SpecAttributeDomainService _domainService;
    private readonly ISpecAttributeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">属性工厂</param>
    /// <param name="domainService">属性领域服务</param>
    /// <param name="repository">属性仓储</param>
    public AddSpecAttributeCommandHandler(SpecAttributeFactory factory, SpecAttributeDomainService domainService, ISpecAttributeRepository repository)
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddSpecAttributeCommand command, CancellationToken cancellationToken)
    {
        // 1. 工厂创建聚合(内部校验 产品类型+代码 唯一)
        Domain.SpecAttributes.SpecAttribute model = await _factory.CreateAsync(
            command.ProductType,
            command.Code,
            command.Name,
            command.InputType,
            command.DataType,
            command.Sort,
            command.Remark,
            cancellationToken);

        // 2. 同步属性项
        List<SpecAttributeItemData> items = command.SpecAttributeItems
            .Select(item => new SpecAttributeItemData(item.Value, item.Name, item.IsDefault, item.Sort))
            .ToList();
        await _domainService.SyncSpecAttributeItemsAsync(model, items, cancellationToken);

        // 3. 同步校验规则
        List<SpecAttributeValidateRuleData> rules = command.SpecAttributeValidateRules
            .Select(rule => new SpecAttributeValidateRuleData(rule.Expression, rule.ErrorMessage, rule.Sort))
            .ToList();
        await _domainService.SyncSpecAttributeValidateRulesAsync(model, rules, cancellationToken);

        // 4. 保存(级联写入属性项与校验规则)
        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);

        return model.Id;
    }
}
