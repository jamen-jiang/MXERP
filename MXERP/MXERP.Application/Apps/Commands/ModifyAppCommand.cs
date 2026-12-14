using MXERP.Domain.Apps;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Apps.Commands;

/// <summary>
/// 修改应用命令(对应 Java 的 ModifyAppCommand extends AddAppCommand)
/// </summary>
public sealed class ModifyAppCommand : AddAppCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">应用Id</param>
    /// <param name="type">类型</param>
    /// <param name="parentId">父Id(可空)</param>
    /// <param name="name">名称(可空)</param>
    /// <param name="path">路径(可空)</param>
    /// <param name="component">组件路径(可空)</param>
    /// <param name="redirect">路由重定向(可空)</param>
    /// <param name="license">许可证(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="meta">路由元数据</param>
    public ModifyAppCommand(long id, string type, long? parentId, string? name, string? path, string? component, string? redirect, string? license, string? remark, MetaPayload meta)
        : base(type, parentId, name, path, component, redirect, license, remark, meta)
    {
        Id = id;
    }

    /// <summary>
    /// 应用Id
    /// </summary>
    public long Id { get; }
}

/// <summary>
/// 修改应用命令处理器
/// </summary>
[TransientService]
public sealed class ModifyAppCommandHandler : ICommandHandler<ModifyAppCommand, long>
{
    private readonly IAppDomainService _domainService;
    private readonly IAppRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">应用领域服务</param>
    /// <param name="repository">应用仓储</param>
    public ModifyAppCommandHandler(IAppDomainService domainService, IAppRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.App, "command.Id")]
    public async Task<long> HandleAsync(ModifyAppCommand command, CancellationToken cancellationToken)
    {
        AppGenerateResult result = await _domainService.ModifyAsync(
            command.Id,
            command.ParentId,
            command.Name,
            command.Path,
            command.Component,
            command.Redirect,
            command.License,
            command.Remark,
            command.Meta.Title,
            command.Meta.I18nKey,
            command.Meta.Icon,
            command.Meta.IsKeepAlive,
            command.Meta.FixedIndexInTab,
            command.Meta.IsMultiTab,
            command.Meta.IsHide,
            command.Meta.Sort,
            cancellationToken);

        await _repository.UpdateAsync(result.App, autoSave: true, cancellationToken: cancellationToken);

        foreach (App child in result.Apps)
        {
            await _repository.UpdateAsync(child, cancellationToken: cancellationToken);
        }

        return result.App.Id;
    }
}
