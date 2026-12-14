using MXERP.Application.Common.Commands;
using MXERP.Domain.PurchaseBatches;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 由申购单生成采购批次命令(对应 Java GeneratePurchaseBatchFromPurchaseRequisitionOrderCommand)
/// </summary>
public sealed class GeneratePurchaseBatchFromPurchaseRequisitionOrderCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseRequisitionOrderId">申购单Id</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="skuInfos">产品列表</param>
    public GeneratePurchaseBatchFromPurchaseRequisitionOrderCommand(
        long purchaseRequisitionOrderId,
        long companyId,
        List<SkuInfoPayload> skuInfos)
    {
        PurchaseRequisitionOrderId = purchaseRequisitionOrderId;
        CompanyId = companyId;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long PurchaseRequisitionOrderId { get; private set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; private set; }

    /// <summary>
    /// 产品列表
    /// </summary>
    public List<SkuInfoPayload> SkuInfos { get; private set; }
}

/// <summary>
/// 由申购单生成采购批次命令处理器
/// </summary>
/// <remarks>
/// Java 侧未判空直接 save, 这里对 null 返回 0 表示未生成批次(采购计划为空时领域服务返回 null)。
/// </remarks>
[TransientService]
public sealed class GeneratePurchaseBatchFromPurchaseRequisitionOrderCommandHandler
    : ICommandHandler<GeneratePurchaseBatchFromPurchaseRequisitionOrderCommand, long>
{
    private readonly IPurchaseBatchDomainService _domainService;
    private readonly IPurchaseBatchRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">采购批次领域服务</param>
    /// <param name="repository">采购批次仓储</param>
    public GeneratePurchaseBatchFromPurchaseRequisitionOrderCommandHandler(
        IPurchaseBatchDomainService domainService,
        IPurchaseBatchRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(GeneratePurchaseBatchFromPurchaseRequisitionOrderCommand command, CancellationToken cancellationToken)
    {
        PurchaseBatch? model = await _domainService.GenerateFromCheckPurchaseRequisitionOrderAsync(command.PurchaseRequisitionOrderId, cancellationToken);

        if (model is null)
        {
            throw new UserFriendlyException($"申购单:{command.PurchaseRequisitionOrderId}没有可生成的采购计划!");
        }

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
