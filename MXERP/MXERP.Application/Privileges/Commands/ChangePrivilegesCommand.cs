using Microsoft.Extensions.Options;
using MXERP.Application.Config;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Privileges;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Privileges.Commands;

/// <summary>
/// 变更权限命令(对应 Java 的 ChangePrivilegesCommand)
/// </summary>
public sealed class ChangePrivilegesCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="master">主体</param>
    /// <param name="id">权限Id(即主体值)</param>
    /// <param name="appIds">应用Id列表</param>
    /// <param name="resourceIds">资源Id列表</param>
    public ChangePrivilegesCommand(string master, long id, List<long>? appIds, List<long>? resourceIds)
    {
        Master = master;
        Id = id;
        AppIds = appIds;
        ResourceIds = resourceIds;
    }

    /// <summary>
    /// 主体
    /// </summary>
    public string Master { get; private set; }

    /// <summary>
    /// 权限Id(即主体值)
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 应用Id列表(可空)
    /// </summary>
    public List<long>? AppIds { get; private set; }

    /// <summary>
    /// 资源Id列表(可空)
    /// </summary>
    public List<long>? ResourceIds { get; private set; }
}

/// <summary>
/// 变更权限处理器
/// </summary>
/// <remarks>
/// 对应 Java 的 ChangePrivilegesCommandHandler: 先软删除该主体下所有旧权限, 再按 appIds / resourceIds 重建。
/// Java 侧删除时用 MasterEnum.name()(大写) 去匹配存进去的 code(首字母大写), 实际删不到旧数据;
/// 这里统一用枚举名称匹配, 与 <see cref="Privilege"/> 存储的值一致。
/// </remarks>
[TransientService]
public sealed class ChangePrivilegesCommandHandler : ICommandHandler<ChangePrivilegesCommand>
{
    private readonly IPrivilegeRepository _privilegeRepository;
    private readonly MXERPOptions _options;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="privilegeRepository">权限仓储</param>
    /// <param name="options">业务配置</param>
    public ChangePrivilegesCommandHandler(IPrivilegeRepository privilegeRepository, IOptions<MXERPOptions> options)
    {
        _privilegeRepository = privilegeRepository;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ChangePrivilegesCommand command, CancellationToken cancellationToken)
    {
        // 1. 超级管理员不允许设置权限
        if (command.Id == _options.AdminRoleId)
        {
            throw new UserFriendlyException("超级管理员不需设置权限!");
        }

        // 2. 解析主体类型, 无效直接返回
        MasterEnum? master = ParseMaster(command.Master);
        if (master is null)
        {
            return;
        }

        string masterName = master.Value.ToString();

        // 3. 软删除该主体下所有旧权限
        List<Privilege> privileges = await _privilegeRepository.GetListByMasterAsync(masterName, command.Id, cancellationToken);
        foreach (Privilege item in privileges)
        {
            item.Delete();
            await _privilegeRepository.UpdateAsync(item, autoSave: true, cancellationToken);
        }

        // 4. 按 appIds 重建应用权限
        if (command.AppIds is not null)
        {
            foreach (long appId in command.AppIds)
            {
                var model = new Privilege(masterName, command.Id, nameof(AccessEnum.App), appId);
                await _privilegeRepository.InsertAsync(model, autoSave: true, cancellationToken);
            }
        }

        // 5. 按 resourceIds 重建资源权限
        if (command.ResourceIds is not null)
        {
            foreach (long resourceId in command.ResourceIds)
            {
                var model = new Privilege(masterName, command.Id, nameof(AccessEnum.Resource), resourceId);
                await _privilegeRepository.InsertAsync(model, autoSave: true, cancellationToken);
            }
        }
    }

    /// <summary>
    /// 解析权限对象, 非法值返回 null(与 Java 的 EnumUtils.fromCode 一致)
    /// </summary>
    /// <param name="master">权限对象</param>
    /// <returns>枚举值或 null</returns>
    private static MasterEnum? ParseMaster(string? master)
    {
        string? trimmed = master?.Trim();
        if (trimmed.IsNullOrWhiteSpace())
        {
            return null;
        }

        foreach (MasterEnum item in Enum.GetValues<MasterEnum>())
        {
            if (string.Equals(item.ToString(), trimmed, StringComparison.OrdinalIgnoreCase))
            {
                return item;
            }
        }

        return null;
    }
}
