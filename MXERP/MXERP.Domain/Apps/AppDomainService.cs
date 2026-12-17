using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Apps;

[ScopedService]
public class AppDomainService
{
    private readonly IAppRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">应用仓储</param>
    public AppDomainService(IAppRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建应用(含层级编排)
    /// </summary>
    /// <param name="type">类型</param>
    /// <param name="parentId">父Id(可空)</param>
    /// <param name="name">名称(可空)</param>
    /// <param name="path">路径(可空)</param>
    /// <param name="component">组件路径(可空)</param>
    /// <param name="redirect">路由重定向(可空)</param>
    /// <param name="license">许可证(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="title">模块标题</param>
    /// <param name="i18nKey">国际化Key(可空)</param>
    /// <param name="icon">图标(可空)</param>
    /// <param name="isKeepAlive">是否缓存</param>
    /// <param name="fixedIndexInTab">固定页签序号(可空)</param>
    /// <param name="isMultiTab">是否多页签</param>
    /// <param name="isHide">是否隐藏</param>
    /// <param name="sort">排序(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>生成结果(应用 + 子应用列表)</returns>
    public async Task<AppGenerateResult> CreateAsync(string type, long? parentId, string? name, string? path, string? component, string? redirect, string? license, string? remark, string title, string? i18nKey, string? icon, bool isKeepAlive, int? fixedIndexInTab, bool isMultiTab, bool isHide, int? sort, CancellationToken cancellationToken = default)
    {
        var app = new App(type, parentId, await GetLevelAsync(parentId, cancellationToken), name, path, component, redirect, license, remark, title, i18nKey, icon, isKeepAlive, fixedIndexInTab, isMultiTab, isHide, sort);
        var apps = new List<App>();
        await SetChildrenLevelAsync(app, apps, cancellationToken);
        return new AppGenerateResult(app, apps);
    }

    /// <summary>
    /// 修改应用(含层级编排)
    /// </summary>
    /// <param name="id">应用Id</param>
    /// <param name="parentId">父Id(可空)</param>
    /// <param name="name">名称(可空)</param>
    /// <param name="path">路径(可空)</param>
    /// <param name="component">组件路径(可空)</param>
    /// <param name="redirect">路由重定向(可空)</param>
    /// <param name="license">许可证(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="title">模块标题</param>
    /// <param name="i18nKey">国际化Key(可空)</param>
    /// <param name="icon">图标(可空)</param>
    /// <param name="isKeepAlive">是否缓存</param>
    /// <param name="fixedIndexInTab">固定页签序号(可空)</param>
    /// <param name="isMultiTab">是否多页签</param>
    /// <param name="isHide">是否隐藏</param>
    /// <param name="sort">排序(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>生成结果(应用 + 子应用列表)</returns>
    public async Task<AppGenerateResult> ModifyAsync(long id, long? parentId, string? name, string? path, string? component, string? redirect, string? license, string? remark, string title, string? i18nKey, string? icon, bool isKeepAlive, int? fixedIndexInTab, bool isMultiTab, bool isHide, int? sort, CancellationToken cancellationToken = default)
    {
        App? app = await _repository.FindAsync(id, cancellationToken);
        if (app is null)
        {
            throw new UserFriendlyException("应用不存在!");
        }

        app.Modify(parentId, await GetLevelAsync(parentId, cancellationToken), name, path, component, redirect, license, remark, title, i18nKey, icon, isKeepAlive, fixedIndexInTab, isMultiTab, isHide, sort);
        var apps = new List<App>();
        await SetChildrenLevelAsync(app, apps, cancellationToken);
        return new AppGenerateResult(app, apps);
    }

    /// <summary>
    /// 删除自身及所有子孙应用
    /// </summary>
    /// <param name="id">应用Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>已标记删除的聚合列表</returns>
    public async Task<List<App>> RemoveWithChildrenAsync(long id, CancellationToken cancellationToken = default)
    {
        List<App> list = await _repository.GetWithChildrenAsync(id, cancellationToken);
        foreach (App item in list)
        {
            item.Delete();
        }

        return list;
    }

    /// <summary>
    /// 获取层级字符串(无父节点返回 null)
    /// </summary>
    /// <param name="parentId">父Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>层级字符串(如 "1,3,5"), 无父节点返回 null</returns>
    private async Task<string?> GetLevelAsync(long? parentId, CancellationToken cancellationToken)
    {
        if (parentId is null)
        {
            return null;
        }

        App? parent = await _repository.FindAsync(parentId.Value, cancellationToken);
        if (parent is null)
        {
            throw new UserFriendlyException($"父应用不存在: {parentId}");
        }

        if (parent.Level.IsNullOrWhiteSpace())
        {
            return parent.Id.ToString();
        }

        return parent.Level + "," + parent.Id;
    }

    /// <summary>
    /// 递归设置子应用层级
    /// </summary>
    /// <param name="app">应用</param>
    /// <param name="list">子应用收集列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task SetChildrenLevelAsync(App app, List<App> list, CancellationToken cancellationToken)
    {
        if (app.Id == 0)
        {
            return;
        }

        List<App> children = await _repository.GetByParentIdAsync(app.Id, cancellationToken);
        if (children.Count == 0)
        {
            return;
        }

        foreach (App child in children)
        {
            if (app.Level.IsNullOrWhiteSpace())
            {
                child.ChangeLevel(app.Id.ToString());
            }
            else
            {
                child.ChangeLevel(app.Level + "," + app.Id);
            }

            await SetChildrenLevelAsync(child, list, cancellationToken);
            list.Add(child);
        }
    }
}
