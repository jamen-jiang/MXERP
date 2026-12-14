using MXERP.Domain.EndProductCodeConfigs;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductCodeConfigs.Commands;

/// <summary>
/// 添加成品代码配置命令: 返回新配置Id(对应 Java 的 AddEndProductCodeConfigCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyEndProductCodeConfigCommand extends AddEndProductCodeConfigCommand。
/// </remarks>
public class AddEndProductCodeConfigCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="category">分类(Total / Inactive)</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="degreesType">度数类型(+/- 正散 / -/- 负散)</param>
    /// <param name="sort">排序(可空)</param>
    public AddEndProductCodeConfigCommand(string category, long spuId, string degreesType, int? sort)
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
/// 添加成品代码配置处理器
/// </summary>
[TransientService]
public sealed class AddEndProductCodeConfigCommandHandler : ICommandHandler<AddEndProductCodeConfigCommand, long>
{
    private readonly IEndProductCodeConfigFactory _factory;
    private readonly IEndProductCodeConfigRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">成品代码配置工厂</param>
    /// <param name="repository">成品代码配置仓储</param>
    public AddEndProductCodeConfigCommandHandler(IEndProductCodeConfigFactory factory, IEndProductCodeConfigRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddEndProductCodeConfigCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        EndProductCodeConfig model = await _factory.CreateAsync(command.Category, command.SpuId, command.DegreesType, command.Sort, cancellationToken);
        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);

        return model.Id;
    }
}
