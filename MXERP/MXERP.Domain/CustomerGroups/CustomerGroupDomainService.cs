using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.CustomerGroups;

/// <summary>
/// 客户分组领域服务(参考 BrandDomainService): 负责创建与修改, 不负责保存。
/// <para>保存由调用方(应用服务)统一提交。</para>
/// </summary>
[ScopedService]
public class CustomerGroupDomainService
{
    private readonly CustomerGroupFactory _factory;
    private readonly ICustomerGroupRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">客户分组工厂</param>
    /// <param name="repository">客户分组仓储</param>
    public CustomerGroupDomainService(CustomerGroupFactory factory, ICustomerGroupRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建客户分组(代码重复抛业务异常)
    /// </summary>
    /// <param name="type">类型(可空, 必须是 CustomerGroupTypeEnum)</param>
    /// <param name="code">客户分组代码</param>
    /// <param name="name">客户分组名称</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="payMode">付款方式(可空)</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>新客户分组</returns>
    public async Task<CustomerGroup> CreateAsync(string? type, string code, string name, long currencyId, string? payMode, string? address, string? remark, CancellationToken cancellationToken = default)
    {
        return await _factory.CreateAsync(type, code, name, currencyId, payMode, address, remark, cancellationToken);
    }

    /// <summary>
    /// 修改客户分组(不存在抛业务异常)
    /// </summary>
    /// <param name="id">客户分组Id</param>
    /// <param name="type">类型(可空, 必须是 CustomerGroupTypeEnum)</param>
    /// <param name="code">客户分组代码</param>
    /// <param name="name">客户分组名称</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="payMode">付款方式(可空)</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>已修改的客户分组</returns>
    public async Task<CustomerGroup> ModifyAsync(long id, string? type, string code, string name, long currencyId, string? payMode, string? address, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, id, cancellationToken))
        {
            throw new UserFriendlyException($"客户分组代码{code}已存在!");
        }

        CustomerGroup customerGroup = await _repository.FindAsync(id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException("客户分组不存在");

        customerGroup.Modify(type, code, name, currencyId, payMode, address, remark);
        return customerGroup;
    }
}
