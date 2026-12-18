using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.CustomerGroups;

/// <summary>
/// 客户分组工厂: 负责创建前的代码唯一性校验
/// </summary>
[ScopedService]
public class CustomerGroupFactory
{
    private readonly ICustomerGroupRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">客户分组仓储</param>
    public CustomerGroupFactory(ICustomerGroupRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建一个新客户分组, 代码重复抛业务异常
    /// </summary>
    /// <param name="code">客户分组代码</param>
    /// <param name="name">客户分组名称</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>新客户分组</returns>
    public async Task<CustomerGroup> CreateAsync(string code, string name, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, null, cancellationToken))
        {
            throw new UserFriendlyException($"客户分组代码{code}已存在!");
        }

        return new CustomerGroup(code, name, remark);
    }
}
