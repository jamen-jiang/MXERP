using MXERP.Domain.Diameters;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Commands;

/// <summary>
/// 标记默认直径命令(对应 Java 的 MarkDefaultDiameterCommand)
/// </summary>
public sealed class MarkDefaultDiameterCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">直径Id</param>
    public MarkDefaultDiameterCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 直径Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 标记默认直径处理器
/// </summary>
[TransientService]
public sealed class MarkDefaultDiameterCommandHandler : ICommandHandler<MarkDefaultDiameterCommand>
{
    private readonly IDiameterDomainService _domainService;
    private readonly IDiameterRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">直径领域服务</param>
    /// <param name="repository">直径仓储</param>
    public MarkDefaultDiameterCommandHandler(IDiameterDomainService domainService, IDiameterRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Diameter, "command.Id")]
    public async Task HandleAsync(MarkDefaultDiameterCommand command, CancellationToken cancellationToken)
    {
        MXERP.Domain.Diameters.MarkDefaultResult result = await _domainService.MarkDefaultAsync(command.Id, cancellationToken);

        // 1. 保存旧默认(如果有)
        if (result.OldDefault is not null)
        {
            await _repository.UpdateAsync(result.OldDefault, autoSave: false, cancellationToken: cancellationToken);
        }

        // 2. 保存新默认
        await _repository.UpdateAsync(result.NewDefault, autoSave: true, cancellationToken: cancellationToken);
    }
}
