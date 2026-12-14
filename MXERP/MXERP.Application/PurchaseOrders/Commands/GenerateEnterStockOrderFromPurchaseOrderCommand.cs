using MXERP.Domain.Common.Dtos;
using MXERP.Domain.EnterStockOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;
using MXERP.Application.Common.Commands;

namespace MXERP.Application.PurchaseOrders.Commands;

/// <summary>
/// 从采购单生成入库单命令: 对应 Java 侧 GenerateEnterStockOrderFromPurchaseOrderCommand
/// </summary>
public sealed class GenerateEnterStockOrderFromPurchaseOrderCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseOrderId">采购单Id</param>
    /// <param name="skuInfos">产品项列表</param>
    public GenerateEnterStockOrderFromPurchaseOrderCommand(long purchaseOrderId, List<UniqueSkuInfoPayload> skuInfos)
    {
        PurchaseOrderId = purchaseOrderId;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 采购单Id
    /// </summary>
    public long PurchaseOrderId { get; private set; }

    /// <summary>
    /// 产品项列表
    /// </summary>
    public List<UniqueSkuInfoPayload> SkuInfos { get; private set; }
}

/// <summary>
/// 从采购单生成入库单命令处理器
/// </summary>
[TransientService]
public sealed class GenerateEnterStockOrderFromPurchaseOrderCommandHandler : ICommandHandler<GenerateEnterStockOrderFromPurchaseOrderCommand, long>
{
    private readonly IEnterStockOrderDomainService _domainService;
    private readonly IEnterStockOrderRepository _repository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">入库单领域服务</param>
    /// <param name="repository">入库单仓储</param>
    /// <param name="currentUser">当前用户</param>
    public GenerateEnterStockOrderFromPurchaseOrderCommandHandler(
        IEnterStockOrderDomainService domainService,
        IEnterStockOrderRepository repository,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(GenerateEnterStockOrderFromPurchaseOrderCommand command, CancellationToken cancellationToken = default)
    {
        List<UniqueSkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new UniqueSkuInfoData(x.Id, x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        EnterStockOrder model = await _domainService.GenerateFromPurchaseOrderAsync(
            command.PurchaseOrderId,
            skuInfos,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
