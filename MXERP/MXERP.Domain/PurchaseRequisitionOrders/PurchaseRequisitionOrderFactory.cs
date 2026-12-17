using System.Threading;
using System.Threading.Tasks;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;

namespace MXERP.Domain.PurchaseRequisitionOrders;

/// <summary>
/// 申购单工厂
/// </summary>
[ScopedService]
public class PurchaseRequisitionOrderFactory
{
    private readonly ISerialNumberGenerator _serialNumberGenerator;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="serialNumberGenerator">流水号生成器</param>
    public PurchaseRequisitionOrderFactory(ISerialNumberGenerator serialNumberGenerator)
    {
        _serialNumberGenerator = serialNumberGenerator;
    }

    /// <summary>
    /// 创建申购单
    /// </summary>
    /// <param name="departmentId">部门Id</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="remark">备注（可空）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>申购单聚合</returns>
    public async Task<PurchaseRequisitionOrder> CreateAsync(long departmentId, long companyId, string? remark, CancellationToken cancellationToken = default)
    {
        var model = new PurchaseRequisitionOrder(departmentId, companyId, remark);

        string number = await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken);
        model.AssignNumber(number);

        return model;
    }
}
