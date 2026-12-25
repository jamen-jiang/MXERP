using MXERP.Domain.SpecAttributes;
using SpecAttributeEntity = MXERP.Domain.SpecAttributes.SpecAttribute;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SpecAttributes.Commands;

/// <summary>
/// 修改属性命令(对应 Java 的 ModifySpecAttributeCommand)
/// </summary>
/// <remarks>继承 <see cref="AddSpecAttributeCommand"/>, 只多一个 Id, 与 Java 的 ModifySpecAttributeCommand extends AddSpecAttributeCommand 一致。
/// 注意: 领域对象 <c>SpecAttribute.Modify</c> 不接受 code, 属性代码建好后不可改。</remarks>
public sealed class ModifySpecAttributeCommand : AddSpecAttributeCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">属性Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="code">属性代码(仅反序列化需要, 修改时不生效)</param>
    /// <param name="name">属性名称</param>
    /// <param name="inputType">输入类型</param>
    /// <param name="dataType">数据类型</param>
    /// <param name="sort">排序(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="attributeItems">属性项列表(可空)</param>
    /// <param name="attributeValidateRules">属性校验规则列表(可空)</param>
    public ModifySpecAttributeCommand(long id, string productType, string code, string name, string inputType, string dataType, int? sort, string? remark, IReadOnlyList<SpecAttributeItemPayload>? attributeItems, IReadOnlyList<SpecAttributeValidateRulePayload>? attributeValidateRules)
        : base(productType, code, name, inputType, dataType, sort, remark, attributeItems, attributeValidateRules)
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
public sealed class ModifySpecAttributeCommandHandler : ICommandHandler<ModifySpecAttributeCommand, long>
{
    private readonly SpecAttributeDomainService _domainService;
    private readonly ISpecAttributeRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">属性领域服务</param>
    /// <param name="repository">属性仓储</param>
    public ModifySpecAttributeCommandHandler(SpecAttributeDomainService domainService, ISpecAttributeRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SpecAttribute, "command.Id")]
    public async Task<long> HandleAsync(ModifySpecAttributeCommand command, CancellationToken cancellationToken)
    {
        // Snow 的 FindAsync 不 Include 导航: 同步子集合必须拿到库里的现有项, 否则会把已有项当成新项重复插入
        SpecAttributeEntity model = await _repository.GetWithItemsAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"属性{command.Id}不存在!");

        // 主字段修改(code 不在其中)
        model.Modify(command.Name, command.InputType, command.Sort, command.Remark);

        List<SpecAttributeItemData> items = command.SpecAttributeItems
            .Select(item => new SpecAttributeItemData(item.Value, item.Name, item.IsDefault, item.Sort))
            .ToList();
        await _domainService.SyncSpecAttributeItemsAsync(model, items, cancellationToken);

        List<SpecAttributeValidateRuleData> rules = command.SpecAttributeValidateRules
            .Select(rule => new SpecAttributeValidateRuleData(rule.Expression, rule.ErrorMessage, rule.Sort))
            .ToList();
        await _domainService.SyncSpecAttributeValidateRulesAsync(model, rules, cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);

        return model.Id;
    }
}
