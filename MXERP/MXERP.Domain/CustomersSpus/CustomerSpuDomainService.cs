using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

namespace MXERP.Domain.CustomersSpus;

/// <summary>
/// 客人镜种领域服务
/// </summary>
[ScopedService]
public class CustomerSpuDomainService
{
    private readonly CustomerSpuFactory _customerSpuFactory;
    private readonly ICustomerSpuRepository _customerSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="customerSpuFactory">客人镜种工厂</param>
    /// <param name="customerSpuRepository">客人镜种仓储</param>
    public CustomerSpuDomainService(CustomerSpuFactory customerSpuFactory, ICustomerSpuRepository customerSpuRepository)
    {
        _customerSpuFactory = customerSpuFactory;
        _customerSpuRepository = customerSpuRepository;
    }

    /// <summary>
    /// 导入生成（存在则修改，不存在则新建）
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="bagNumber">镜袋编号（可空）</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="brandId">品牌Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客人镜种</returns>
    public async Task<CustomerSpu> ImportGenerateAsync(string productType, string code, string name, string? bagNumber, long salesSpuId, long brandId, CancellationToken cancellationToken = default)
    {
        CustomerSpu? model = await _customerSpuRepository.GetByProductTypeAndCodeAsync(productType, code, cancellationToken);
        if (model == null)
        {
            model = await _customerSpuFactory.CreateAsync(productType, code, name, bagNumber, salesSpuId, brandId, null, cancellationToken);
        }
        else
        {
            model.Modify(name, bagNumber, salesSpuId, brandId);
        }

        return model;
    }
}
