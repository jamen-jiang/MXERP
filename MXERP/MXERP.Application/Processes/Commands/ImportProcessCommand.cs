using MXERP.Domain.Processes;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Processes.Commands;

/// <summary>
/// 导入工序命令(对应 Java ImportProcessCommand)
/// <para>按 (类型, 代码) 判定新增或更新: 与 Java 一致, 走领域服务的 importGenerate。</para>
/// </summary>
public sealed class ImportProcessCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">工序类型</param>
    /// <param name="code">工序代码</param>
    /// <param name="name">工序名称</param>
    /// <param name="price">价格</param>
    /// <param name="cost">成本</param>
    /// <param name="isCFUsable">车房可用</param>
    /// <param name="isKCUsable">库存可用</param>
    /// <param name="remark">备注(可空)</param>
    public ImportProcessCommand(string type, string code, string name, decimal price, decimal cost, bool? isCFUsable, bool? isKCUsable, string? remark)
    {
        Type = type;
        Code = code;
        Name = name;
        Price = price;
        Cost = cost;
        IsCFUsable = isCFUsable ?? false;
        IsKCUsable = isKCUsable ?? false;
        Remark = remark;
    }

    /// <summary>
    /// 工序类型
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// 工序代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 工序名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 价格
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// 成本
    /// </summary>
    public decimal Cost { get; private set; }

    /// <summary>
    /// 车房可用
    /// </summary>
    public bool IsCFUsable { get; private set; }

    /// <summary>
    /// 库存可用
    /// </summary>
    public bool IsKCUsable { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 导入工序命令处理器
/// </summary>
[TransientService]
public sealed class ImportProcessCommandHandler : ICommandHandler<ImportProcessCommand>
{
    private readonly IProcessDomainService _domainService;
    private readonly IProcessRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">工序领域服务</param>
    /// <param name="repository">工序仓储</param>
    public ImportProcessCommandHandler(IProcessDomainService domainService, IProcessRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportProcessCommand command, CancellationToken cancellationToken)
    {
        Process process = await _domainService.ImportGenerateAsync(
            command.Type,
            command.Code,
            command.Name,
            command.Price,
            command.Cost,
            command.IsCFUsable,
            command.IsKCUsable,
            command.Remark,
            cancellationToken);

        await _repository.UpdateAsync(process, autoSave: true, cancellationToken);
    }
}
