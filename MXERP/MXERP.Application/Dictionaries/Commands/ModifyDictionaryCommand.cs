using MXERP.Domain.Dictionaries;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Dictionaries.Commands;

/// <summary>
/// 修改字典命令(对应 Java 的 ModifyDictionaryCommand)
/// </summary>
/// <remarks>继承 <see cref="AddDictionaryCommand"/>, 只多一个 Id, 与 Java 的 ModifyDictionaryCommand extends AddDictionaryCommand 一致。</remarks>
public sealed class ModifyDictionaryCommand : AddDictionaryCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">字典Id</param>
    /// <param name="category">字典类型</param>
    /// <param name="name">字典类型名称</param>
    /// <param name="remark">备注</param>
    /// <param name="dictionaryItems">字典项列表</param>
    public ModifyDictionaryCommand(long id, string category, string name, string? remark, IReadOnlyList<DictionaryItemPayload> dictionaryItems)
        : base(category, name, remark, dictionaryItems)
    {
        Id = id;
    }

    /// <summary>
    /// 字典Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改字典处理器
/// </summary>
[TransientService]
public sealed class ModifyDictionaryCommandHandler : ICommandHandler<ModifyDictionaryCommand>
{
    private readonly IDictionaryDomainService _domainService;
    private readonly IDictionaryRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">字典领域服务</param>
    /// <param name="repository">字典仓储</param>
    public ModifyDictionaryCommandHandler(IDictionaryDomainService domainService, IDictionaryRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Dictionary, "command.Id")]
    public async Task HandleAsync(ModifyDictionaryCommand command, CancellationToken cancellationToken)
    {
        // 1. 先按带字典项的方式装载聚合: 同步字典项要跟"库里的现有项"比对,
        //    Snow 的 FindAsync 不 Include 导航, 直接改会把已有项当成新项重复插入。
        Dictionary model = await _repository.GetWithItemsAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"字典{command.Id}不存在!");

        // 2. 领域服务修改(校验类型/名称唯一, 同一上下文内取回的就是上面这个受跟踪实例)
        model = await _domainService.ModifyAsync(command.Id, command.Category, command.Name, command.Remark, cancellationToken);

        // 3. 载荷转领域载体, 同步字典项
        List<DictionaryItemData> items = command.DictionaryItems
            .Select(item => new DictionaryItemData(item.Value, item.Label, item.Sort, item.Remark))
            .ToList();
        await _domainService.SyncDictionaryItemsAsync(model, items, cancellationToken);

        // 4. 保存
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
