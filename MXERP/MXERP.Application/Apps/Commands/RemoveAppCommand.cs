using MXERP.Domain.Apps;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Apps.Commands;

/// <summary>
/// 删除应用命令: 连同所有子孙一起软删(对应 Java 的 RemoveAppCommand)
/// </summary>
public sealed class RemoveAppCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">应用Id</param>
    public RemoveAppCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 应用Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 删除应用命令处理器
/// </summary>
/// <remarks>领域服务已对每个聚合调用 Delete(), 所以这里走 Update 让软删标记落库 ——
/// EfCoreRepository.DeleteAsync(TEntity) 只是 DbSet.Remove, 不会触发领域对象上的 Delete()。</remarks>
[TransientService]
public sealed class RemoveAppCommandHandler : ICommandHandler<RemoveAppCommand>
{
    private readonly IAppDomainService _domainService;
    private readonly IAppRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">应用领域服务</param>
    /// <param name="repository">应用仓储</param>
    public RemoveAppCommandHandler(IAppDomainService domainService, IAppRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.App, "command.Id")]
    public async Task HandleAsync(RemoveAppCommand command, CancellationToken cancellationToken = default)
    {
        List<App> list = await _domainService.RemoveWithChildrenAsync(command.Id, cancellationToken);

        foreach (App item in list)
        {
            await _repository.UpdateAsync(item, cancellationToken: cancellationToken);
        }
    }
}
