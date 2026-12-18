using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 修改散镜订单命令(对应 Java ModifyRetailOrderCommand)
/// </summary>
public sealed class ModifyRetailOrderCommand : AddRetailOrderCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ModifyRetailOrderCommand(
        long id,
        long storeId,
        long customerGroupId,
        string? outArea,
        string? sequenceNumber,
        string? hkNumber,
        string customerOrderNumber,
        string? customerPONumber,
        string? documentaryBarCode,
        int outGood,
        string? outGoodTime,
        string? material,
        long salesSpuIdR,
        long? customerSpuIdR,
        long spuIdR,
        long warehouseIdR,
        int sphR,
        int cylR,
        int? addR,
        int? diameterR,
        int? axisR,
        double? pdR,
        double? phR,
        string? baseR,
        double? centerThicknessR,
        bool? knifeSideR,
        string? decenterR,
        string? prismR,
        double qtyR,
        long salesSpuIdL,
        long? customerSpuIdL,
        long spuIdL,
        long warehouseIdL,
        int sphL,
        int cylL,
        int? addL,
        int? diameterL,
        int? axisL,
        double? pdL,
        double? phL,
        string? baseL,
        double? centerThicknessL,
        bool? knifeSideL,
        string? decenterL,
        string? prismL,
        double qtyL,
        string? coating,
        string? tintingColor,
        string? mirror,
        string? tintingCode,
        string? tintingName,
        bool? uv,
        bool? hard,
        bool? polish,
        string? auro,
        string? edge,
        string? superHole,
        string? special,
        string? specialCode,
        string? zuanKong,
        string? frame,
        string? remark)
        : base(
            storeId,
            customerGroupId,
            outArea,
            sequenceNumber,
            hkNumber,
            customerOrderNumber,
            customerPONumber,
            documentaryBarCode,
            outGood,
            outGoodTime,
            material,
            salesSpuIdR,
            customerSpuIdR,
            spuIdR,
            warehouseIdR,
            sphR,
            cylR,
            addR,
            diameterR,
            axisR,
            pdR,
            phR,
            baseR,
            centerThicknessR,
            knifeSideR,
            decenterR,
            prismR,
            qtyR,
            salesSpuIdL,
            customerSpuIdL,
            spuIdL,
            warehouseIdL,
            sphL,
            cylL,
            addL,
            diameterL,
            axisL,
            pdL,
            phL,
            baseL,
            centerThicknessL,
            knifeSideL,
            decenterL,
            prismL,
            qtyL,
            coating,
            tintingColor,
            mirror,
            tintingCode,
            tintingName,
            uv,
            hard,
            polish,
            auro,
            edge,
            superHole,
            special,
            specialCode,
            zuanKong,
            frame,
            remark)
    {
        Id = id;
    }

    /// <summary>
    /// 散镜订单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改散镜订单命令处理器
/// </summary>
[TransientService]
public sealed class ModifyRetailOrderCommandHandler : ICommandHandler<ModifyRetailOrderCommand, string>
{
    private readonly RetailOrderDomainService _retailOrderDomainService;
    private readonly IRetailOrderRepository _retailOrderRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    public ModifyRetailOrderCommandHandler(
        RetailOrderDomainService retailOrderDomainService,
        IRetailOrderRepository retailOrderRepository)
    {
        _retailOrderDomainService = retailOrderDomainService;
        _retailOrderRepository = retailOrderRepository;
    }

    /// <summary>
    /// 处理修改散镜订单命令
    /// </summary>
    [DistributedLock(EntityConst.RetailOrder, "command.Id")]
    public async Task<string> HandleAsync(ModifyRetailOrderCommand command, CancellationToken cancellationToken = default)
    {
        RetailOrderData data = AddRetailOrderCommandHandler.ToData(command.Id, command);
        RetailOrder model = await _retailOrderDomainService.ModifyAsync(data, cancellationToken);
        await _retailOrderRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Number;
    }
}
