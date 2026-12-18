using MXERP.Domain.Common.Enums;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.CustomerGroups;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.BulkOrders;

/// <summary>
/// 批量订单领域服务, 负责跨聚合编排
/// </summary>
[ScopedService]
public class BulkOrderDomainService
{
    /// <summary>
    /// 客户分组仓储
    /// </summary>
    private readonly ICustomerGroupRepository _customerGroupRepository;
    /// <summary>
    /// 批量订单项仓储
    /// </summary>
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    /// <summary>
    /// 批量订单仓储
    /// </summary>
    private readonly IBulkOrderRepository _bulkOrderRepository;
    /// <summary>
    /// 流水号生成器
    /// </summary>
    private readonly ISerialNumberGenerator _serialNumberGenerator;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="customerGroupRepository">客户分组仓储</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="serialNumberGenerator">流水号生成器</param>
    public BulkOrderDomainService(ICustomerGroupRepository customerGroupRepository, IBulkOrderItemRepository bulkOrderItemRepository, IBulkOrderRepository bulkOrderRepository, ISerialNumberGenerator serialNumberGenerator)
    {
        _customerGroupRepository = customerGroupRepository;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _bulkOrderRepository = bulkOrderRepository;
        _serialNumberGenerator = serialNumberGenerator;
    }

    /// <summary>
    /// 创建批量订单
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="storeId">门店Id</param>
    /// <param name="customerGroupId">客户分组Id</param>
    /// <param name="customerOrderNumber">客户单号</param>
    /// <param name="customerPONumber">客户PO号(可空)</param>
    /// <param name="orderRef">公司订单编号(可空)</param>
    /// <param name="customerSerialNumber">客户流水号(可空)</param>
    /// <param name="transportWay">运输方式(可空)</param>
    /// <param name="deliveryOn">预出货时间(可空)</param>
    /// <param name="qty">数量</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单</returns>
    public async Task<BulkOrder> CreateAsync(string productType, long storeId, long customerGroupId, string customerOrderNumber, string? customerPONumber, string? orderRef, string? customerSerialNumber, string? transportWay, DateTime? deliveryOn, double qty, string? remark, CancellationToken cancellationToken = default)
    {
        if (qty <= 0)
        {
            throw new UserFriendlyException("数量不能小于等于0!");
        }

        bool isExist = await _bulkOrderRepository.IsExistByCustomerOrderNumberAndCustomerPONumberAndProductTypeExcludeIdAsync(customerOrderNumber, customerPONumber, productType, null, cancellationToken);
        if (isExist)
        {
            string message = "客户单号" + customerOrderNumber;
            if (!customerPONumber.IsNullOrWhiteSpace())
            {
                message = message + "客户PO号" + customerPONumber;
            }

            throw new UserFriendlyException($"{message}已存在!");
        }

        await ValidateAsync(productType, customerGroupId, customerPONumber, null, cancellationToken);

        var model = new BulkOrder(productType, storeId, customerGroupId, customerOrderNumber, customerPONumber, orderRef, customerSerialNumber, transportWay, deliveryOn, qty, remark);
        string number = await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken);
        model.AssignNumber(number);
        return model;
    }

    /// <summary>
    /// 修改批量订单(按Id查询后修改)
    /// </summary>
    /// <param name="id">批量订单Id</param>
    /// <param name="customerOrderNumber">客户单号</param>
    /// <param name="customerPONumber">客户PO号(可空)</param>
    /// <param name="orderRef">公司订单编号(可空)</param>
    /// <param name="customerSerialNumber">客户流水号(可空)</param>
    /// <param name="transportWay">运输方式(可空)</param>
    /// <param name="deliveryOn">预出货时间(可空)</param>
    /// <param name="qty">数量</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单</returns>
    public async Task<BulkOrder> ModifyAsync(long id, string customerOrderNumber, string? customerPONumber, string? orderRef, string? customerSerialNumber, string? transportWay, DateTime? deliveryOn, double qty, string? remark, CancellationToken cancellationToken = default)
    {
        if (qty <= 0)
        {
            throw new UserFriendlyException("数量不能小于等于0!");
        }

        BulkOrder? bulkOrder = await _bulkOrderRepository.FindAsync(id, cancellationToken);
        if (bulkOrder is null)
        {
            throw new UserFriendlyException("批量订单不存在!");
        }

        await ModifyAsync(bulkOrder, customerOrderNumber, customerPONumber, orderRef, customerSerialNumber, transportWay, deliveryOn, qty, remark, cancellationToken);
        return bulkOrder;
    }

    /// <summary>
    /// 修改批量订单(使用已有聚合, 避免重复查询)
    /// </summary>
    /// <param name="bulkOrder">批量订单</param>
    /// <param name="customerOrderNumber">客户单号</param>
    /// <param name="customerPONumber">客户PO号(可空)</param>
    /// <param name="orderRef">公司订单编号(可空)</param>
    /// <param name="customerSerialNumber">客户流水号(可空)</param>
    /// <param name="transportWay">运输方式(可空)</param>
    /// <param name="deliveryOn">预出货时间(可空)</param>
    /// <param name="qty">数量</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task ModifyAsync(BulkOrder bulkOrder, string customerOrderNumber, string? customerPONumber, string? orderRef, string? customerSerialNumber, string? transportWay, DateTime? deliveryOn, double qty, string? remark, CancellationToken cancellationToken = default)
    {
        bool isExist = await _bulkOrderRepository.IsExistByCustomerOrderNumberAndCustomerPONumberAndProductTypeExcludeIdAsync(customerOrderNumber, customerPONumber, bulkOrder.ProductType, bulkOrder.Id, cancellationToken);
        if (isExist)
        {
            string message = "客户单号" + customerOrderNumber;
            if (!customerPONumber.IsNullOrWhiteSpace())
            {
                message = message + "客户PO号" + customerPONumber;
            }

            throw new UserFriendlyException($"{message}已存在!");
        }

        await ValidateAsync(bulkOrder.ProductType, bulkOrder.CustomerGroupId, customerPONumber, bulkOrder.Id, cancellationToken);

        bulkOrder.Modify(customerOrderNumber, customerPONumber, orderRef, customerSerialNumber, transportWay, deliveryOn, qty, remark);
    }

    /// <summary>
    /// 取消
    /// </summary>
    /// <param name="id">批量订单Id</param>
    /// <param name="userId">用户Id</param>
    /// <param name="name">用户名称</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单</returns>
    public async Task<BulkOrder> CancelAsync(long id, long userId, string name, string? remark, CancellationToken cancellationToken = default)
    {
        BulkOrder? model = await _bulkOrderRepository.FindAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("批量订单不存在!");
        }

        List<BulkOrderItem> bulkOrderItems = await _bulkOrderItemRepository.GetListByBulkOrderIdAsync(id, cancellationToken);
        bool hasConfirmed = bulkOrderItems.Any(x => x.IsConfirm);
        if (hasConfirmed)
        {
            throw new UserFriendlyException("批量订单已有确认的批量订单项,不允许取消!");
        }

        model.Cancel(userId, name, remark);
        return model;
    }

    /// <summary>
    /// 跨聚合校验: 客户分组存在 / SMD 客户分组下客户PO号 + 产品类型唯一
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="customerGroupId">客户分组Id</param>
    /// <param name="customerPONumber">客户PO号(可空)</param>
    /// <param name="id">排除的主键Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    private async Task ValidateAsync(string productType, long customerGroupId, string? customerPONumber, long? id, CancellationToken cancellationToken = default)
    {
        CustomerGroup? customerGroup = await _customerGroupRepository.FindAsync(customerGroupId, cancellationToken);
        if (customerGroup is null)
        {
            throw new UserFriendlyException($"客户分组{customerGroupId}不存在!");
        }

        if (!string.Equals(customerGroup.Code, "SMD", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (customerPONumber.IsNullOrWhiteSpace())
        {
            return;
        }

        bool isExist = await _bulkOrderRepository.IsExistByCustomerPONumberAndProductTypeExcludeIdAsync(customerPONumber, productType, id, cancellationToken);
        if (isExist)
        {
            throw new UserFriendlyException($"客户PO号{customerPONumber}已存在!");
        }
    }
}
