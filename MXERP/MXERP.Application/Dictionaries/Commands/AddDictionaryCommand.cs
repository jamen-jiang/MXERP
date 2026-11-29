using MXERP.Domain.Dictionaries;
using Snow.Messaging;

namespace MXERP.Application.Dictionaries.Commands;

/// <summary>
/// 添加字典命令(对应 Java 的 AddDictionaryCommand)
/// </summary>
/// <remarks>不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyDictionaryCommand extends AddDictionaryCommand。
/// 构造器参数类型与属性类型保持一致, 否则 System.Text.Json 反序列化会报
/// "Each parameter in the deserialization constructor must bind to an object property or field"。</remarks>
public class AddDictionaryCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="category">字典类型</param>
    /// <param name="name">字典类型名称</param>
    /// <param name="remark">备注</param>
    /// <param name="dictionaryItems">字典项列表</param>
    public AddDictionaryCommand(string category, string name, string? remark, IReadOnlyList<DictionaryItemPayload> dictionaryItems)
    {
        // 与 Java 一致: category / name 进来先 trim; 字典项列表为空时给空集合而不是 null
        Category = category?.Trim() ?? string.Empty;
        Name = name?.Trim() ?? string.Empty;
        Remark = remark;
        DictionaryItems = dictionaryItems ?? [];
    }

    /// <summary>
    /// 字典类型
    /// </summary>
    public string Category { get; private set; }

    /// <summary>
    /// 字典类型名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 字典项列表
    /// </summary>
    public IReadOnlyList<DictionaryItemPayload> DictionaryItems { get; private set; }
}

/// <summary>
/// 添加字典处理器
/// </summary>
public sealed class AddDictionaryCommandHandler : ICommandHandler<AddDictionaryCommand>
{
    private readonly IDictionaryFactory _factory;
    private readonly IDictionaryDomainService _domainService;
    private readonly IDictionaryRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">字典工厂</param>
    /// <param name="domainService">字典领域服务</param>
    /// <param name="repository">字典仓储</param>
    public AddDictionaryCommandHandler(IDictionaryFactory factory, IDictionaryDomainService domainService, IDictionaryRepository repository)
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddDictionaryCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        // 1. 工厂创建聚合根(内部校验类型/名称唯一)
        Dictionary model = await _factory.CreateAsync(command.Category, command.Name, command.Remark, cancellationToken);

        // 2. 载荷转领域载体, 同步字典项
        List<DictionaryItemData> items = command.DictionaryItems
            .Select(item => new DictionaryItemData(item.Value, item.Label, item.Sort, item.Remark))
            .ToList();
        await _domainService.SyncDictionaryItemsAsync(model, items, cancellationToken);

        // 3. 保存(级联写入字典项)
        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
