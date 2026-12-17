using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.ExternalLeaveStockOrders;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Commands;

/// <summary>
/// 修改外部出库单命令(对应 Java ModifyExternalLeaveStockOrderCommand, 继承新增命令)
/// </summary>
public sealed class ModifyExternalLeaveStockOrderCommand : AddExternalLeaveStockOrderCommand
{

    public ModifyExternalLeaveStockOrderCommand(
        long id,
        string productType,
        long storeId,
        string customerOrderNumber,
        string? customerPONumber,
        long salesSpuId,
        long spuId,
        int orderQty,
        int qty,
        bool songCangKu,
        bool faLiao,
        bool kouZhang,
        bool songBaoZhuang,
        bool etc,
        bool daMai,
        bool huangYou,
        bool daYinTiaoMa,
        bool huanJingDai,
        bool tieBeiTie,
        bool daBao,
        bool zhuangXiangMingXi,
        bool chuHuoJianCha,
        bool fengXiang,
        DateTime orderOn,
        DateTime? deliveryOn,
        string? remark
    )
        : base(productType, storeId, customerOrderNumber, customerPONumber, salesSpuId, spuId, orderQty, qty, songCangKu, faLiao, kouZhang, songBaoZhuang, etc, daMai, huangYou, daYinTiaoMa, huanJingDai, tieBeiTie, daBao, zhuangXiangMingXi, chuHuoJianCha, fengXiang, orderOn, deliveryOn, remark)
    {
        Id = id;
    }
    /// <summary>
    /// 外部出库单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改外部出库单命令处理器
/// </summary>
[TransientService]
public sealed class ModifyExternalLeaveStockOrderCommandHandler : ICommandHandler<ModifyExternalLeaveStockOrderCommand>
{
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ExternalLeaveStockOrderDomainService _domainService;
    private readonly IExternalLeaveStockOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="domainService">外部出库单领域服务</param>
    /// <param name="repository">外部出库单仓储</param>
    public ModifyExternalLeaveStockOrderCommandHandler(
        ISalesSpuRepository salesSpuRepository,
        ExternalLeaveStockOrderDomainService domainService,
        IExternalLeaveStockOrderRepository repository)
    {
        _salesSpuRepository = salesSpuRepository;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.ExternalLeaveStockOrder, "command.Id")]
    public async Task HandleAsync(ModifyExternalLeaveStockOrderCommand command, CancellationToken cancellationToken = default)
    {
        SalesSpu salesSpu = await _salesSpuRepository.FindAsync(command.SalesSpuId, cancellationToken)
            ?? throw new UserFriendlyException($"销售产品{command.SalesSpuId}不存在!");

        ExternalLeaveStockOrder model = await _domainService.ModifyAsync(
            command.Id,
            command.CustomerOrderNumber,
            command.CustomerPONumber,
            salesSpu.Id,
            salesSpu.Code,
            command.SpuId,
            command.OrderQty,
            command.Qty,
            command.SongCangKu,
            command.FaLiao,
            command.KouZhang,
            command.SongBaoZhuang,
            command.Etc,
            command.DaMai,
            command.HuangYou,
            command.DaYinTiaoMa,
            command.HuanJingDai,
            command.TieBeiTie,
            command.DaBao,
            command.ZhuangXiangMingXi,
            command.ChuHuoJianCha,
            command.FengXiang,
            command.OrderOn,
            command.DeliveryOn,
            command.Remark,
            cancellationToken);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
