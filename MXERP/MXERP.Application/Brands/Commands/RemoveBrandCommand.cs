using MXERP.Domain.Brands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Brands.Commands;

/// <summary>
/// 删除品牌命令(对应 Java 的 RemoveBrandCommand)
/// </summary>
public sealed class RemoveBrandCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">品牌Id</param>
    public RemoveBrandCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 品牌Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除品牌处理器
/// </summary>
[TransientService]
public sealed class RemoveBrandCommandHandler : ICommandHandler<RemoveBrandCommand>
{
    private readonly IBrandRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">品牌仓储</param>
    public RemoveBrandCommandHandler(IBrandRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Brand, "command.Id")]
    public async Task HandleAsync(RemoveBrandCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"品牌{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken: cancellationToken);
    }
}
