using MXERP.Domain.EndProductCodeConfigs;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductCodeConfigs.Commands;

/// <summary>
/// 导入成品代码配置命令: 不存在则新建, 存在则修改(对应 Java 的 ImportEndProductCodeConfigCommand)
/// </summary>
public sealed class ImportEndProductCodeConfigCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="category">分类(Total / Inactive)</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="degreesType">度数类型(+/- 正散 / -/- 负散)</param>
    /// <param name="sort">排序(可空)</param>
    public ImportEndProductCodeConfigCommand(string category, long spuId, string degreesType, int? sort)
    {
        Category = category;
        SpuId = spuId;
        DegreesType = degreesType;
        Sort = sort;
    }

    /// <summary>
    /// 分类(Total / Inactive)
    /// </summary>
    public string Category { get; private set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; private set; }

    /// <summary>
    /// 度数类型(+/- 正散 / -/- 负散)
    /// </summary>
    public string DegreesType { get; private set; }

    /// <summary>
    /// 排序(可空)
    /// </summary>
    public int? Sort { get; private set; }
}

/// <summary>
/// 导入成品代码配置处理器: 走领域服务的 importGenerate 语义
/// </summary>
[TransientService]
public sealed class ImportEndProductCodeConfigCommandHandler : ICommandHandler<ImportEndProductCodeConfigCommand>
{
    private readonly IEndProductCodeConfigDomainService _domainService;
    private readonly IEndProductCodeConfigRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">成品代码配置领域服务</param>
    /// <param name="repository">成品代码配置仓储</param>
    public ImportEndProductCodeConfigCommandHandler(IEndProductCodeConfigDomainService domainService, IEndProductCodeConfigRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportEndProductCodeConfigCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        EndProductCodeConfig model = await _domainService.ImportGenerateAsync(command.Category, command.SpuId, command.DegreesType, command.Sort, cancellationToken);

        if (model.Id == 0)
        {
            await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
        }
    }
}
