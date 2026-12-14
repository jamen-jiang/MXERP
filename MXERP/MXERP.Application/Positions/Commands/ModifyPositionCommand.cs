using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Positions;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Positions.Commands;

/// <summary>
/// 修改仓位命令(对应 Java 的 ModifyPositionCommand)
/// </summary>
/// <remarks>继承 <see cref="AddPositionCommand"/>, 只多一个 Id, 与 Java 的 ModifyPositionCommand extends AddPositionCommand 一致。</remarks>
public sealed class ModifyPositionCommand : AddPositionCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">仓位Id</param>
    /// <param name="category">分类</param>
    /// <param name="code">仓位代码</param>
    /// <param name="name">仓位名称</param>
    /// <param name="shortName">仓位简称</param>
    /// <param name="endProductCode">成品代码</param>
    /// <param name="semiProductCode">半成品代码</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    public ModifyPositionCommand(long id, string? category, string code, string name, string? shortName, string? endProductCode, string? semiProductCode, int? sort, string? remark)
        : base(category, code, name, shortName, endProductCode, semiProductCode, sort, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 仓位Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改仓位处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddPositionCommand"/>, 因此也带返回值, 返回被修改的仓位Id。</remarks>
[TransientService]
public sealed class ModifyPositionCommandHandler : ICommandHandler<ModifyPositionCommand, long>
{
    private readonly IPositionDomainService _domainService;
    private readonly IPositionRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">仓位领域服务</param>
    /// <param name="repository">仓位仓储</param>
    public ModifyPositionCommandHandler(IPositionDomainService domainService, IPositionRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Position, "command.Id")]
    public async Task<long> HandleAsync(ModifyPositionCommand command, CancellationToken cancellationToken)
    {
        Position position = await _domainService.ModifyAsync(command.Id, command.Category, command.Code, command.Name, command.ShortName, command.EndProductCode, command.SemiProductCode, command.Sort, command.Remark, cancellationToken);

        await _repository.UpdateAsync(position, autoSave: true, cancellationToken: cancellationToken);

        return position.Id;
    }
}
