using MXERP.Domain.Common.Enums;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;

namespace MXERP.Domain.LeaveStockBatches;

/// <summary>
/// 出库批次工厂
/// </summary>
[ScopedService]
public class LeaveStockBatchFactory
{
    private readonly ISerialNumberGenerator _serialNumberGenerator;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="serialNumberGenerator">流水号生成器</param>
    public LeaveStockBatchFactory(ISerialNumberGenerator serialNumberGenerator)
    {
        _serialNumberGenerator = serialNumberGenerator;
    }

    /// <summary>
    /// 创建出库批次（门店场景）
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="leaveStockPlanId">出库计划Id（可空）</param>
    /// <param name="purchaseBatchId">采购批次Id（可空）</param>
    /// <param name="purchaseBatchNumber">采购批次号（可空）</param>
    /// <param name="storeId">门店Id</param>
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
    /// <returns>出库批次</returns>
    public async Task<LeaveStockBatch> CreateAsync(string productType, long? leaveStockPlanId, long? purchaseBatchId, string? purchaseBatchNumber, long storeId, long? customerGroupId, string relationType, long relationId, long? relationItemId, string relationNumber, string? relationCustomerOrderNumber, string? relationCustomerPONumber, string? relationOrderRef, string? remark, CancellationToken cancellationToken = default)
    {
        var model = new LeaveStockBatch(productType, leaveStockPlanId, purchaseBatchId, purchaseBatchNumber, storeId, customerGroupId, relationType, relationId, relationItemId, relationNumber, relationCustomerOrderNumber, relationCustomerPONumber, relationOrderRef, remark);
        string number = await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken);
        model.AssignNumber(number);
        return model;
    }

    /// <summary>
    /// 创建出库批次（部门场景）
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="leaveStockPlanId">出库计划Id（可空）</param>
    /// <param name="purchaseBatchId">采购批次Id（可空）</param>
    /// <param name="purchaseBatchNumber">采购批次号（可空）</param>
    /// <param name="departmentId">申购部门Id</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="relationNumber">关联号</param>
    /// <param name="remark">备注（可空）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次</returns>
    public async Task<LeaveStockBatch> CreateAsync(string productType, long? leaveStockPlanId, long? purchaseBatchId, string? purchaseBatchNumber, long departmentId, long? companyId, string relationType, long relationId, string relationNumber, string? remark, CancellationToken cancellationToken = default)
    {
        var model = new LeaveStockBatch(productType, leaveStockPlanId, purchaseBatchId, purchaseBatchNumber, departmentId, companyId, relationType, relationId, relationNumber, remark);
        string number = await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken);
        model.AssignNumber(number);
        return model;
    }
}
