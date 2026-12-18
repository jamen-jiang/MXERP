using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.PurchasePlans;

/// <summary>
/// 采购计划工厂
/// </summary>
[ScopedService]
public class PurchasePlanFactory
{
    /// <summary>
    /// 采购计划仓储
    /// </summary>
    private readonly IPurchasePlanRepository _purchasePlanRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchasePlanRepository">采购计划仓储</param>
    public PurchasePlanFactory(IPurchasePlanRepository purchasePlanRepository)
    {
        _purchasePlanRepository = purchasePlanRepository;
    }

    /// <summary>
    /// 生成采购计划（门店场景）
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="storeId">门店Id</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="customerGroupId">客户组Id</param>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="relationItemId">关联项Id（可空）</param>
    /// <param name="relationNumber">关联号</param>
    /// <param name="relationCustomerOrderNumber">业务单客户单号（可空）</param>
    /// <param name="relationCustomerPONumber">业务单客户PO号（可空）</param>
    /// <param name="relationOrderRef">业务单公司订单编号（可空）</param>
    /// <param name="remark">备注（可空）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购计划</returns>
    public async Task<PurchasePlan> CreateAsync(string productType, long storeId, long? companyId, long? customerGroupId, string relationType, long relationId, long? relationItemId, string relationNumber, string? relationCustomerOrderNumber, string? relationCustomerPONumber, string? relationOrderRef, string? remark, CancellationToken cancellationToken = default)
    {
        bool isExist = await _purchasePlanRepository.IsExistByRelationAsync(relationType, relationId, relationItemId, cancellationToken);
        if (isExist)
        {
            throw new UserFriendlyException("采购计划已存在!");
        }

        return new PurchasePlan(productType, storeId, companyId, customerGroupId, relationType, relationId, relationItemId, relationNumber, relationCustomerOrderNumber, relationCustomerPONumber, relationOrderRef, remark);
    }

    /// <summary>
    /// 生成采购计划（部门场景）
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="customerGroupId">客户组Id</param>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="relationNumber">关联号</param>
    /// <param name="remark">备注（可空）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购计划</returns>
    public async Task<PurchasePlan> CreateAsync(string productType, long departmentId, long? companyId, long? customerGroupId, string relationType, long relationId, string relationNumber, string? remark, CancellationToken cancellationToken = default)
    {
        bool isExist = await _purchasePlanRepository.IsExistByRelationAsync(relationType, relationId, null, cancellationToken);
        if (isExist)
        {
            throw new UserFriendlyException("采购计划已存在!");
        }

        return new PurchasePlan(productType, departmentId, companyId, customerGroupId, relationType, relationId, relationNumber, remark);
    }
}
