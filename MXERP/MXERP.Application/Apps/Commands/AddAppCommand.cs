using MXERP.Domain.Apps;
using Snow.Messaging;

namespace MXERP.Application.Apps.Commands;

/// <summary>
/// 添加应用命令: 返回新应用Id(对应 Java 的 AddAppCommand)
/// </summary>
/// <remarks>不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyAppCommand extends AddAppCommand。</remarks>
public class AddAppCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">类型</param>
    /// <param name="parentId">父Id(可空)</param>
    /// <param name="name">名称(可空)</param>
    /// <param name="path">路径(可空)</param>
    /// <param name="component">组件路径(可空)</param>
    /// <param name="redirect">路由重定向(可空)</param>
    /// <param name="license">许可证(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="meta">路由元数据</param>
    public AddAppCommand(string type, long? parentId, string? name, string? path, string? component, string? redirect, string? license, string? remark, MetaPayload meta)
    {
        Type = type;
        ParentId = parentId;
        Name = name;
        Path = path;
        Component = component;
        Redirect = redirect;
        License = license;
        Remark = remark;
        Meta = meta;
    }

    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// 父Id(可空)
    /// </summary>
    public long? ParentId { get; private set; }

    /// <summary>
    /// 名称(可空)
    /// </summary>
    public string? Name { get; private set; }

    /// <summary>
    /// 路径(可空)
    /// </summary>
    public string? Path { get; private set; }

    /// <summary>
    /// 组件路径(可空)
    /// </summary>
    public string? Component { get; private set; }

    /// <summary>
    /// 路由重定向(可空)
    /// </summary>
    public string? Redirect { get; private set; }

    /// <summary>
    /// 许可证(可空)
    /// </summary>
    public string? License { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 路由元数据
    /// </summary>
    public MetaPayload Meta { get; private set; }
}

/// <summary>
/// 添加应用命令处理器
/// </summary>
public sealed class AddAppCommandHandler : ICommandHandler<AddAppCommand, long>
{
    private readonly IAppDomainService _domainService;
    private readonly IAppRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">应用领域服务</param>
    /// <param name="repository">应用仓储</param>
    public AddAppCommandHandler(IAppDomainService domainService, IAppRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddAppCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(command.Meta);

        // 领域服务内部算 level 并重排子孙
        AppGenerateResult result = await _domainService.CreateAsync(
            command.Type,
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

        await _repository.InsertAsync(result.App, autoSave: true, cancellationToken: cancellationToken);

        foreach (App child in result.Apps)
        {
            await _repository.InsertAsync(child, cancellationToken: cancellationToken);
        }

        return result.App.Id;
    }
}
