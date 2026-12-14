using MXERP.Domain.Attributes;
using AttributeEntity = MXERP.Domain.Attributes.Attribute;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Attributes.Commands;

/// <summary>
/// 修改属性命令(对应 Java 的 ModifyAttributeCommand)
/// </summary>
/// <remarks>继承 <see cref="AddAttributeCommand"/>, 只多一个 Id, 与 Java 的 ModifyAttributeCommand extends AddAttributeCommand 一致。
/// 注意: 领域对象 <c>Attribute.Modify</c> 不接受 code, 属性代码建好后不可改。</remarks>
public sealed class ModifyAttributeCommand : AddAttributeCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">属性Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="scope">范围:Sku或Spu</param>
    /// <param name="code">属性代码(仅反序列化需要, 修改时不生效)</param>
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
    public ModifyAttributeCommand(long id, string productType, string scope, string code, string name, bool isKey, string inputType, string dataType, bool isRequired, bool isFilter, int? sort, string? remark, IReadOnlyList<AttributeItemPayload>? attributeItems, IReadOnlyList<AttributeValidateRulePayload>? attributeValidateRules)
        : base(productType, scope, code, name, isKey, inputType, dataType, isRequired, isFilter, sort, remark, attributeItems, attributeValidateRules)
    {
        Id = id;
    }

    /// <summary>
    /// 属性Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 修改属性命令处理器
/// </summary>
[TransientService]
public sealed class ModifyAttributeCommandHandler : ICommandHandler<ModifyAttributeCommand, long>
{
    private readonly IAttributeDomainService _domainService;
    private readonly IAttributeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">属性领域服务</param>
    /// <param name="repository">属性仓储</param>
    public ModifyAttributeCommandHandler(IAttributeDomainService domainService, IAttributeRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Attribute, "command.Id")]
    public async Task<long> HandleAsync(ModifyAttributeCommand command, CancellationToken cancellationToken)
    {
        // Snow 的 FindAsync 不 Include 导航: 同步子集合必须拿到库里的现有项, 否则会把已有项当成新项重复插入
        AttributeEntity model = await _repository.GetWithItemsAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"属性{command.Id}不存在!");

        // 主字段修改(code 不在其中)
        model.Modify(command.Name, command.InputType, command.IsRequired, command.IsFilter, command.Sort, command.Remark);

        List<AttributeItemData> items = command.AttributeItems
            .Select(item => new AttributeItemData(item.Value, item.Name, item.IsDefault, item.Sort))
            .ToList();
        await _domainService.SyncAttributeItemsAsync(model, items, cancellationToken);

        List<AttributeValidateRuleData> rules = command.AttributeValidateRules
            .Select(rule => new AttributeValidateRuleData(rule.Expression, rule.ErrorMessage, rule.Sort))
            .ToList();
        await _domainService.SyncAttributeValidateRulesAsync(model, rules, cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);

        return model.Id;
    }
}
