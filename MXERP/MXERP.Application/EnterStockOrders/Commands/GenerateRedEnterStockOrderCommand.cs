using MXERP.Application.Common.Commands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.EnterStockOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.EnterStockOrders.Commands;

/// <summary>
/// 生成红冲入库单命令(对应 Java GenerateRedEnterStockOrderCommand)
/// </summary>
public sealed class GenerateRedEnterStockOrderCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="enterStockOrderId">原入库单Id</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="skuInfos">项列表</param>
    public GenerateRedEnterStockOrderCommand(long enterStockOrderId, string? remark, List<SkuInfoPayload> skuInfos)
    {
        EnterStockOrderId = enterStockOrderId;
        Remark = remark;
        SkuInfos = skuInfos ?? [];
    }

    /// <summary>
    /// 原入库单Id
    /// </summary>
    public long EnterStockOrderId { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 项列表
    /// </summary>
    public List<SkuInfoPayload> SkuInfos { get; private set; }
}

/// <summary>
/// 生成红冲入库单命令处理器
/// </summary>
[TransientService]
public sealed class GenerateRedEnterStockOrderCommandHandler : ICommandHandler<GenerateRedEnterStockOrderCommand, long>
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
    public GenerateRedEnterStockOrderCommandHandler(
        IEnterStockOrderDomainService domainService,
        IEnterStockOrderRepository repository,
        ICurrentUser currentUser)
    {
        _domainService = domainService;
        _repository = repository;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.EnterStockOrder, "command.EnterStockOrderId")]
    public async Task<long> HandleAsync(GenerateRedEnterStockOrderCommand command, CancellationToken cancellationToken)
    {
        List<SkuInfoData> skuInfos = command.SkuInfos
            .Select(x => new SkuInfoData(x.SkuId, x.WarehouseId, x.Qty))
            .ToList();

        EnterStockOrder model = await _domainService.GenerateAsync(
            command.EnterStockOrderId,
            command.Remark,
            skuInfos,
            _currentUser.GetId(),
            _currentUser.UserName ?? string.Empty,
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Id;
    }
}
