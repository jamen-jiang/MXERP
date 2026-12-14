using MXERP.Application.Common.Commands;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.EnterStockOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.EnterStockOrders.Commands;

/// <summary>
/// 从出库批次生成入库单命令(对应 Java GenerateEnterStockOrderFromLeaveStockBatchCommand)
/// </summary>
public sealed class GenerateEnterStockOrderFromLeaveStockBatchCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchId">出库批次Id</param>
    /// <param name="businessType">业务类型</param>
    /// <param name="remark">备注</param>
    /// <param name="skuInfos">项列表</param>
    public GenerateEnterStockOrderFromLeaveStockBatchCommand(long leaveStockBatchId, string businessType, string remark, List<SkuInfoPayload> skuInfos)
    {
        LeaveStockBatchId = leaveStockBatchId;
        BusinessType = businessType;
        Remark = remark;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long LeaveStockBatchId { get; private set; }

    /// <summary>
    /// 业务类型
    /// </summary>
    public string BusinessType { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; private set; }

    /// <summary>
    /// 项列表
    /// </summary>
    public List<SkuInfoPayload> SkuInfos { get; private set; }
}

/// <summary>
/// 从出库批次生成入库单命令处理器
/// </summary>
[TransientService]
public sealed class GenerateEnterStockOrderFromLeaveStockBatchCommandHandler : ICommandHandler<GenerateEnterStockOrderFromLeaveStockBatchCommand, long>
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
    public GenerateEnterStockOrderFromLeaveStockBatchCommandHandler(
        IEnterStockOrderDomainService domainService,
        IEnterStockOrderRepository repository,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(GenerateEnterStockOrderFromLeaveStockBatchCommand command, CancellationToken cancellationToken)
    {
        List<SkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        EnterStockOrder model = await _domainService.GenerateFromLeaveStockBatchAsync(
            command.LeaveStockBatchId,
            command.BusinessType,
            command.Remark,
            skuInfos,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
