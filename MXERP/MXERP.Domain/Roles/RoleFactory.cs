using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Roles;

[ScopedService]
public class RoleFactory
{
    private readonly IRoleRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓储</param>
    public RoleFactory(IRoleRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建角色
    /// </summary>
    /// <param name="name">名称</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回角色</returns>
    public async Task<Role> CreateAsync(string name, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByNameExcludeIdAsync(name, null, cancellationToken))
        {
            throw new UserFriendlyException($"角色{name}已存在!");
        }

        return new Role(name, remark);
    }
}
