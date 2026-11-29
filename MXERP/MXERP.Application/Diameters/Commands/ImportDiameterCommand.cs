using MXERP.Domain.Diameters;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Commands;

/// <summary>
/// 导入直径命令(对应 Java 的 ImportDiameterCommand)
/// </summary>
public sealed class ImportDiameterCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="size">直径大小</param>
    /// <param name="color">颜色</param>
    /// <param name="remark">备注</param>
    public ImportDiameterCommand(int size, string color, string? remark)
    {
        Size = size;
        Color = color;
        Remark = remark;
    }

    /// <summary>
    /// 直径大小
    /// </summary>
    public int Size { get; private set; }

    /// <summary>
    /// 颜色
    /// </summary>
    public string Color { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 导入直径处理器
/// </summary>
public sealed class ImportDiameterCommandHandler : ICommandHandler<ImportDiameterCommand>
{
    private readonly IDiameterDomainService _domainService;
    private readonly IDiameterRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">直径领域服务</param>
    /// <param name="repository">直径仓储</param>
    public ImportDiameterCommandHandler(IDiameterDomainService domainService, IDiameterRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportDiameterCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        Diameter diameter = await _domainService.ImportGenerateAsync(command.Size, command.Color, command.Remark, cancellationToken);

        // 与 Java 的 repository.save 语义一致: Id 为 0 说明是新建, 否则是更新
        if (diameter.Id == 0)
        {
            await _repository.InsertAsync(diameter, autoSave: true, cancellationToken: cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(diameter, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
