using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.CustomersSpus;

/// <summary>
/// 客人镜种工厂
/// </summary>
[ScopedService]
public class CustomerSpuFactory
{
    private readonly ICustomerSpuRepository _customerSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="customerSpuRepository">客人镜种仓储</param>
    public CustomerSpuFactory(ICustomerSpuRepository customerSpuRepository)
    {
        _customerSpuRepository = customerSpuRepository;
    }

    /// <summary>
    /// 创建客人镜种
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="bagNumber">镜袋编号（可空）</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="brandId">品牌Id</param>
    /// <param name="attachmentIds">附件Id集合（可空）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客人镜种</returns>
    public async Task<CustomerSpu> CreateAsync(string productType, string code, string name, string? bagNumber, long salesSpuId, long brandId, IReadOnlyCollection<long>? attachmentIds, CancellationToken cancellationToken = default)
    {
        if (await _customerSpuRepository.IsExistByProductTypeAndCodeAsync(productType, code, cancellationToken))
        {
            throw new UserFriendlyException($"客人产品{code}已存在!");
        }

        return new CustomerSpu(productType, salesSpuId, brandId, code, name, bagNumber, attachmentIds);
    }
}
