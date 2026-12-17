using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Users;

[ScopedService]
public class UserFactory
{
    private readonly IUserRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓储</param>
    public UserFactory(IUserRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建用户
    /// </summary>
    /// <param name="name">用户名称</param>
    /// <param name="userName">账号</param>
    /// <param name="email">邮箱(可空)</param>
    /// <param name="password">密码</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="postIds">岗位Id列表</param>
    /// <param name="roleIds">角色Id列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回用户</returns>
    public async Task<User> CreateAsync(string name, string userName, string? email, string password, string? remark, List<long> postIds, List<long>? roleIds, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByNameExcludeIdAsync(name, null, cancellationToken))
        {
            throw new UserFriendlyException($"用户名称{name}已存在!");
        }
        if (await _repository.IsExistByUserNameExcludeIdAsync(userName, null, cancellationToken))
        {
            throw new UserFriendlyException($"用户账号{userName}已存在!");
        }
        if (!email.IsNullOrWhiteSpace() && await _repository.IsExistByEmailExcludeIdAsync(email, null, cancellationToken))
        {
            throw new UserFriendlyException($"用户邮箱{email}已存在!");
        }

        return new User(name, userName, email, password, remark, postIds, roleIds);
    }
}
