using MXERP.Application.Common.Commands;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.LeaveStockBatches;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Commands;

/// <summary>
/// 从采购批次生成出库批次
/// </summary>
public sealed class GenerateLeaveStockBatchFromPurchaseBatchCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseBatchId">采购批次Id</param>
    /// <param name="remark">备注（可空）</param>
    /// <param name="skuInfos">Sku明细</param>
    public GenerateLeaveStockBatchFromPurchaseBatchCommand(long purchaseBatchId, string? remark, List<SkuInfoPayload> skuInfos)
    {
        PurchaseBatchId = purchaseBatchId;
        Remark = remark;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 采购批次Id
    /// </summary>
    public long PurchaseBatchId { get; private set; }

    /// <summary>
    /// 备注（可空）
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// Sku明细
    /// </summary>
    public List<SkuInfoPayload> SkuInfos { get; private set; }
}

/// <summary>
/// 从采购批次生成出库批次处理器
/// </summary>
[TransientService]
public sealed class GenerateLeaveStockBatchFromPurchaseBatchCommandHandler : ICommandHandler<GenerateLeaveStockBatchFromPurchaseBatchCommand>
{
    private readonly ILeaveStockBatchDomainService _domainService;
    private readonly ILeaveStockBatchRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">出库批次领域服务</param>
    /// <param name="repository">出库批次仓储</param>
    public GenerateLeaveStockBatchFromPurchaseBatchCommandHandler(ILeaveStockBatchDomainService domainService, ILeaveStockBatchRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(GenerateLeaveStockBatchFromPurchaseBatchCommand command, CancellationToken cancellationToken = default)
    {
        if (command.SkuInfos.Count == 0)
        {
            throw new UserFriendlyException("请选择要生成出库批次的产品明细");
        }

        List<SkuInfoData> skuInfos = command.SkuInfos.Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty)).ToList();
        List<LeaveStockBatch> list = await _domainService.GenerateFromPurchaseBatchAsync(command.PurchaseBatchId, command.Remark, skuInfos, cancellationToken);
        foreach (LeaveStockBatch model in list)
        {
            await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        }
    }
}
