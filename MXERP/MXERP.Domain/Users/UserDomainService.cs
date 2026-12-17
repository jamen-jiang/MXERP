using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Users;

[ScopedService]
public class UserDomainService
{
    private readonly IUserRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">用户工厂</param>
    /// <param name="repository">仓储</param>
    public UserDomainService(UserFactory factory, IUserRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 修改用户(按Id查询后修改)
    /// </summary>
    /// <param name="id">用户Id</param>
    /// <param name="name">用户名称</param>
    /// <param name="userName">账号</param>
    /// <param name="email">邮箱(可空)</param>
    /// <param name="password">密码</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="postIds">岗位Id列表</param>
    /// <param name="roleIds">角色Id列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回用户</returns>
    public async Task<User> ModifyAsync(long id, string name, string userName, string? email, string password, string? remark, List<long> postIds, List<long>? roleIds, CancellationToken cancellationToken = default)
    {
        User? user = await _repository.FindAsync(id, cancellationToken);
        if (user is null)
        {
            throw new UserFriendlyException("用户不存在!");
        }

        await ModifyAsync(user, name, userName, email, password, remark, postIds, roleIds, cancellationToken);
        return user;
    }

    /// <summary>
    /// 修改用户(使用已有聚合)
    /// </summary>
    /// <param name="user">用户聚合</param>
    /// <param name="name">用户名称</param>
    /// <param name="userName">账号</param>
    /// <param name="email">邮箱(可空)</param>
    /// <param name="password">密码</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="postIds">岗位Id列表</param>
    /// <param name="roleIds">角色Id列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(User user, string name, string userName, string? email, string password, string? remark, List<long> postIds, List<long>? roleIds, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByNameExcludeIdAsync(name, user.Id, cancellationToken))
        {
            throw new UserFriendlyException($"用户名称{name}已存在!");
        }
        if (await _repository.IsExistByUserNameExcludeIdAsync(userName, user.Id, cancellationToken))
        {
            throw new UserFriendlyException($"用户账号{userName}已存在!");
        }
        if (!email.IsNullOrWhiteSpace() && await _repository.IsExistByEmailExcludeIdAsync(email, user.Id, cancellationToken))
        {
            throw new UserFriendlyException($"用户邮箱{email}已存在!");
        }

        user.Modify(name, userName, email, password, remark, postIds, roleIds);
    }
}
