using MXERP.Domain.Attributes;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Attributes.Commands;

/// <summary>
/// 添加属性命令: 返回新属性Id(对应 Java 的 AddAttributeCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyAttributeCommand extends AddAttributeCommand。
/// </remarks>
public class AddAttributeCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="scope">范围:Sku或Spu</param>
    /// <param name="code">属性代码</param>
    /// <param name="name">属性名称</param>
    /// <param name="isKey">是否关键属性</param>
    /// <param name="inputType">输入类型</param>
    /// <param name="dataType">数据类型</param>
    /// <param name="isRequired">是否必填</param>
    /// <param name="isFilter">是否用于筛选</param>
    /// <param name="sort">排序(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="attributeItems">属性项列表(可空)</param>
    /// <param name="attributeValidateRules">属性校验规则列表(可空)</param>
    public AddAttributeCommand(string productType, string scope, string code, string name, bool isKey, string inputType, string dataType, bool isRequired, bool isFilter, int? sort, string? remark, IReadOnlyList<AttributeItemPayload>? attributeItems, IReadOnlyList<AttributeValidateRulePayload>? attributeValidateRules)
    {
        ProductType = productType;
        Scope = scope;
        Code = code;
        Name = name;
        IsKey = isKey;
        InputType = inputType;
        DataType = dataType;
        IsRequired = isRequired;
        IsFilter = isFilter;
        Sort = sort;
        Remark = remark;
        AttributeItems = attributeItems ?? [];
        AttributeValidateRules = attributeValidateRules ?? [];
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; }

    /// <summary>
    /// 范围:Sku或Spu
    /// </summary>
    public string Scope { get; private set; }

    /// <summary>
    /// 属性代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 属性名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 是否关键属性
    /// </summary>
    public bool IsKey { get; private set; }

    /// <summary>
    /// 输入类型
    /// </summary>
    public string InputType { get; private set; }

    /// <summary>
    /// 数据类型
    /// </summary>
    public string DataType { get; private set; }

    /// <summary>
    /// 是否必填
    /// </summary>
    public bool IsRequired { get; private set; }

    /// <summary>
    /// 是否用于筛选
    /// </summary>
    public bool IsFilter { get; private set; }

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
    public IReadOnlyList<AttributeItemPayload> AttributeItems { get; private set; }

    /// <summary>
    /// 属性校验规则列表
    /// </summary>
    public IReadOnlyList<AttributeValidateRulePayload> AttributeValidateRules { get; private set; }
}

/// <summary>
/// 添加属性命令处理器
/// </summary>
[TransientService]
public sealed class AddAttributeCommandHandler : ICommandHandler<AddAttributeCommand, long>
{
    private readonly IAttributeFactory _factory;
    private readonly IAttributeDomainService _domainService;
    private readonly IAttributeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">属性工厂</param>
    /// <param name="domainService">属性领域服务</param>
    /// <param name="repository">属性仓储</param>
    public AddAttributeCommandHandler(IAttributeFactory factory, IAttributeDomainService domainService, IAttributeRepository repository)
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddAttributeCommand command, CancellationToken cancellationToken)
    {
        // 1. 工厂创建聚合(内部校验 产品类型+范围+代码 唯一)
        Domain.Attributes.Attribute model = await _factory.CreateAsync(
            command.ProductType,
            command.Scope,
            command.Code,
            command.Name,
            command.IsKey,
            command.InputType,
            command.DataType,
            command.IsRequired,
            command.IsFilter,
            command.Sort,
            command.Remark,
            cancellationToken);

        // 2. 同步属性项
        List<AttributeItemData> items = command.AttributeItems
            .Select(item => new AttributeItemData(item.Value, item.Name, item.IsDefault, item.Sort))
            .ToList();
        await _domainService.SyncAttributeItemsAsync(model, items, cancellationToken);

        // 3. 同步校验规则
        List<AttributeValidateRuleData> rules = command.AttributeValidateRules
            .Select(rule => new AttributeValidateRuleData(rule.Expression, rule.ErrorMessage, rule.Sort))
            .ToList();
        await _domainService.SyncAttributeValidateRulesAsync(model, rules, cancellationToken);

        // 4. 保存(级联写入属性项与校验规则)
        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);

        return model.Id;
    }
}
