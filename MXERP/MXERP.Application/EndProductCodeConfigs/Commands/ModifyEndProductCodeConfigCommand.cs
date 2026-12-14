using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EndProductCodeConfigs;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductCodeConfigs.Commands;

/// <summary>
/// 修改成品代码配置命令(对应 Java 的 ModifyEndProductCodeConfigCommand)
/// </summary>
/// <remarks>继承 <see cref="AddEndProductCodeConfigCommand"/>, 只多一个 Id, 与 Java 的 ModifyEndProductCodeConfigCommand extends AddEndProductCodeConfigCommand 一致。</remarks>
public sealed class ModifyEndProductCodeConfigCommand : AddEndProductCodeConfigCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">配置Id</param>
    /// <param name="category">分类(Total / Inactive)</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="degreesType">度数类型(+/- 正散 / -/- 负散)</param>
    /// <param name="sort">排序(可空)</param>
    public ModifyEndProductCodeConfigCommand(long id, string category, long spuId, string degreesType, int? sort)
        : base(category, spuId, degreesType, sort)
    {
        Id = id;
    }

    /// <summary>
    /// 配置Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改成品代码配置处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddEndProductCodeConfigCommand"/>, 因此也带返回值, 返回被修改的配置Id。</remarks>
[TransientService]
public sealed class ModifyEndProductCodeConfigCommandHandler : ICommandHandler<ModifyEndProductCodeConfigCommand, long>
{
    private readonly IEndProductCodeConfigDomainService _domainService;
    private readonly IEndProductCodeConfigRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">成品代码配置领域服务</param>
    /// <param name="repository">成品代码配置仓储</param>
    public ModifyEndProductCodeConfigCommandHandler(IEndProductCodeConfigDomainService domainService, IEndProductCodeConfigRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.EndProductCodeConfig, "command.Id")]
    public async Task<long> HandleAsync(ModifyEndProductCodeConfigCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        EndProductCodeConfig model = await _domainService.ModifyAsync(command.Id, command.Category, command.SpuId, command.DegreesType, command.Sort, cancellationToken);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);

        return model.Id;
    }
}
