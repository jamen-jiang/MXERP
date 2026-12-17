using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EndProductCodeConfigs;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EndProductCodeConfigs.Commands;

/// <summary>
/// 删除成品代码配置命令(对应 Java 的 RemoveEndProductCodeConfigCommand)
/// </summary>
public sealed class RemoveEndProductCodeConfigCommand : ICommand
{
    /// <summary>
    /// 构造器(供查询串绑定使用)
    /// </summary>
    public RemoveEndProductCodeConfigCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">配置Id</param>
    public RemoveEndProductCodeConfigCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 配置Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除成品代码配置处理器
/// </summary>
/// <remarks>
/// Java 侧是 model.delete() 逻辑删除, 这里同样只标记 IsDeleted 后 Update, 不做物理删除。
/// </remarks>
[TransientService]
public sealed class RemoveEndProductCodeConfigCommandHandler : ICommandHandler<RemoveEndProductCodeConfigCommand>
{
    private readonly IEndProductCodeConfigRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">成品代码配置仓储</param>
    public RemoveEndProductCodeConfigCommandHandler(IEndProductCodeConfigRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.EndProductCodeConfig, "command.Id")]
    public async Task HandleAsync(RemoveEndProductCodeConfigCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        EndProductCodeConfig model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"成品代码配置{command.Id}不存在!");

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
