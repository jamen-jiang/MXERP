using MXERP.Domain.RetailOrders;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.RetailOrders.Commands;

/// <summary>
/// 新增散镜订单命令(对应 Java AddRetailOrderCommand)
/// </summary>
public class AddRetailOrderCommand : ICommand<string>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public AddRetailOrderCommand(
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
    {
        StoreId = storeId;
        CustomerGroupId = customerGroupId;
        OutArea = outArea;
        SequenceNumber = sequenceNumber;
        HkNumber = hkNumber;
        CustomerOrderNumber = customerOrderNumber;
        CustomerPONumber = customerPONumber;
        DocumentaryBarCode = documentaryBarCode;
        OutGood = outGood;
        OutGoodTime = outGoodTime;
        Material = material;
        SalesSpuIdR = salesSpuIdR;
        CustomerSpuIdR = customerSpuIdR;
        SpuIdR = spuIdR;
        WarehouseIdR = warehouseIdR;
        SphR = sphR;
        CylR = cylR;
        AddR = addR;
        DiameterR = diameterR;
        AxisR = axisR;
        PdR = pdR;
        PhR = phR;
        BaseR = baseR;
        CenterThicknessR = centerThicknessR;
        KnifeSideR = knifeSideR;
        DecenterR = decenterR;
        PrismR = prismR;
        QtyR = qtyR;
        SalesSpuIdL = salesSpuIdL;
        CustomerSpuIdL = customerSpuIdL;
        SpuIdL = spuIdL;
        WarehouseIdL = warehouseIdL;
        SphL = sphL;
        CylL = cylL;
        AddL = addL;
        DiameterL = diameterL;
        AxisL = axisL;
        PdL = pdL;
        PhL = phL;
        BaseL = baseL;
        CenterThicknessL = centerThicknessL;
        KnifeSideL = knifeSideL;
        DecenterL = decenterL;
        PrismL = prismL;
        QtyL = qtyL;
        Coating = coating;
        TintingColor = tintingColor;
        Mirror = mirror;
        TintingCode = tintingCode;
        TintingName = tintingName;
        Uv = uv;
        Hard = hard;
        Polish = polish;
        Auro = auro;
        Edge = edge;
        SuperHole = superHole;
        Special = special;
        SpecialCode = specialCode;
        ZuanKong = zuanKong;
        Frame = frame;
        Remark = remark;
    }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long StoreId { get; private set; }
    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long CustomerGroupId { get; private set; }
    /// <summary>
    /// 传出区(可空)
    /// </summary>
    public string? OutArea { get; private set; }
    /// <summary>
    /// 流水號(可空)
    /// </summary>
    public string? SequenceNumber { get; private set; }
    /// <summary>
    /// 流水號HK(可空)
    /// </summary>
    public string? HkNumber { get; private set; }
    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; private set; }
    /// <summary>
    /// 客户PO号(可空)
    /// </summary>
    public string? CustomerPONumber { get; private set; }
    /// <summary>
    /// 跟单条码(可空)
    /// </summary>
    public string? DocumentaryBarCode { get; private set; }
    /// <summary>
    /// 擬出貨
    /// </summary>
    public int OutGood { get; private set; }
    /// <summary>
    /// 擬出時段(可空)
    /// </summary>
    public string? OutGoodTime { get; private set; }
    /// <summary>
    /// 玻璃胶片(可空)
    /// </summary>
    public string? Material { get; private set; }
    /// <summary>
    /// 销售产品Id(R)
    /// </summary>
    public long SalesSpuIdR { get; private set; }
    /// <summary>
    /// 客人产品Id(R)(可空)
    /// </summary>
    public long? CustomerSpuIdR { get; private set; }
    /// <summary>
    /// 产品Id(R)
    /// </summary>
    public long SpuIdR { get; private set; }
    /// <summary>
    /// 仓库Id(R)
    /// </summary>
    public long WarehouseIdR { get; private set; }
    /// <summary>
    /// SPH(R)
    /// </summary>
    public int SphR { get; private set; }
    /// <summary>
    /// CYL(R)
    /// </summary>
    public int CylR { get; private set; }
    /// <summary>
    /// ADD(R)(可空)
    /// </summary>
    public int? AddR { get; private set; }
    /// <summary>
    /// 直径(R)(可空)
    /// </summary>
    public int? DiameterR { get; private set; }
    /// <summary>
    /// 轴位(R)(可空)
    /// </summary>
    public int? AxisR { get; private set; }
    /// <summary>
    /// 瞳距(R)(可空)
    /// </summary>
    public double? PdR { get; private set; }
    /// <summary>
    /// 镜高(R)(可空)
    /// </summary>
    public double? PhR { get; private set; }
    /// <summary>
    /// 面弯(R)(可空)
    /// </summary>
    public string? BaseR { get; private set; }
    /// <summary>
    /// 中心厚度(R)(可空)
    /// </summary>
    public double? CenterThicknessR { get; private set; }
    /// <summary>
    /// 刀边(R)(可空)
    /// </summary>
    public bool? KnifeSideR { get; private set; }
    /// <summary>
    /// 移心(R)(可空)
    /// </summary>
    public string? DecenterR { get; private set; }
    /// <summary>
    /// 棱镜(R)(可空)
    /// </summary>
    public string? PrismR { get; private set; }
    /// <summary>
    /// 数量(R)
    /// </summary>
    public double QtyR { get; private set; }
    /// <summary>
    /// 销售产品Id(L)
    /// </summary>
    public long SalesSpuIdL { get; private set; }
    /// <summary>
    /// 客人产品Id(L)(可空)
    /// </summary>
    public long? CustomerSpuIdL { get; private set; }
    /// <summary>
    /// 产品Id(L)
    /// </summary>
    public long SpuIdL { get; private set; }
    /// <summary>
    /// 仓库Id(L)
    /// </summary>
    public long WarehouseIdL { get; private set; }
    /// <summary>
    /// SPH(L)
    /// </summary>
    public int SphL { get; private set; }
    /// <summary>
    /// CYL(L)
    /// </summary>
    public int CylL { get; private set; }
    /// <summary>
    /// ADD(L)(可空)
    /// </summary>
    public int? AddL { get; private set; }
    /// <summary>
    /// 直径(L)(可空)
    /// </summary>
    public int? DiameterL { get; private set; }
    /// <summary>
    /// 轴位(L)(可空)
    /// </summary>
    public int? AxisL { get; private set; }
    /// <summary>
    /// 瞳距(L)(可空)
    /// </summary>
    public double? PdL { get; private set; }
    /// <summary>
    /// 镜高(L)(可空)
    /// </summary>
    public double? PhL { get; private set; }
    /// <summary>
    /// 面弯(L)(可空)
    /// </summary>
    public string? BaseL { get; private set; }
    /// <summary>
    /// 中心厚度(L)(可空)
    /// </summary>
    public double? CenterThicknessL { get; private set; }
    /// <summary>
    /// 刀边(L)(可空)
    /// </summary>
    public bool? KnifeSideL { get; private set; }
    /// <summary>
    /// 移心(L)(可空)
    /// </summary>
    public string? DecenterL { get; private set; }
    /// <summary>
    /// 棱镜(L)(可空)
    /// </summary>
    public string? PrismL { get; private set; }
    /// <summary>
    /// 数量(L)
    /// </summary>
    public double QtyL { get; private set; }
    /// <summary>
    /// 焗色(可空)
    /// </summary>
    public string? Coating { get; private set; }
    /// <summary>
    /// 茶色(可空)
    /// </summary>
    public string? TintingColor { get; private set; }
    /// <summary>
    /// 水银(可空)
    /// </summary>
    public string? Mirror { get; private set; }
    /// <summary>
    /// 染色(可空)
    /// </summary>
    public string? TintingCode { get; private set; }
    /// <summary>
    /// 染色名称(可空)
    /// </summary>
    public string? TintingName { get; private set; }
    /// <summary>
    /// UV(可空)
    /// </summary>
    public bool? Uv { get; private set; }
    /// <summary>
    /// 加硬(可空)
    /// </summary>
    public bool? Hard { get; private set; }
    /// <summary>
    /// 拋光(可空)
    /// </summary>
    public bool? Polish { get; private set; }
    /// <summary>
    /// 彩边(可空)
    /// </summary>
    public string? Auro { get; private set; }
    /// <summary>
    /// 裁型/车边(可空)
    /// </summary>
    public string? Edge { get; private set; }
    /// <summary>
    /// 开坑(可空)
    /// </summary>
    public string? SuperHole { get; private set; }
    /// <summary>
    /// 批花(可空)
    /// </summary>
    public string? Special { get; private set; }
    /// <summary>
    /// 批花代号(可空)
    /// </summary>
    public string? SpecialCode { get; private set; }
    /// <summary>
    /// 钻孔(可空)
    /// </summary>
    public string? ZuanKong { get; private set; }
    /// <summary>
    /// 镜架(可空)
    /// </summary>
    public string? Frame { get; private set; }
    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 新增散镜订单命令处理器
/// </summary>
[TransientService]
public sealed class AddRetailOrderCommandHandler : ICommandHandler<AddRetailOrderCommand, string>
{
    private readonly RetailOrderDomainService _retailOrderDomainService;
    private readonly IRetailOrderRepository _retailOrderRepository;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    public AddRetailOrderCommandHandler(
        RetailOrderDomainService retailOrderDomainService,
        IRetailOrderRepository retailOrderRepository,
        ICurrentUser currentUser)
    {
        _retailOrderDomainService = retailOrderDomainService;
        _retailOrderRepository = retailOrderRepository;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 处理新增散镜订单命令
    /// </summary>
    public async Task<string> HandleAsync(AddRetailOrderCommand command, CancellationToken cancellationToken = default)
    {
        RetailOrderData data = ToData(null, command);
        RetailOrder model = await _retailOrderDomainService.CreateAsync(data, _currentUser.GetId(), _currentUser.UserName ?? string.Empty, cancellationToken);
        await _retailOrderRepository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Number;
    }

    /// <summary>
    /// 命令 -> 领域数据
    /// </summary>
    /// <param name="id">散镜订单Id(新增为 null)</param>
    /// <param name="command">命令</param>
    /// <returns>领域数据</returns>
    internal static RetailOrderData ToData(long? id, AddRetailOrderCommand command)
    {
        return new RetailOrderData(
            id,
            command.StoreId,
            command.CustomerGroupId,
            command.OutArea,
            command.SequenceNumber,
            command.HkNumber,
            command.CustomerOrderNumber,
            command.CustomerPONumber,
            command.DocumentaryBarCode,
            command.OutGood,
            command.OutGoodTime,
            command.Material,
            command.SalesSpuIdR,
            command.CustomerSpuIdR,
            command.SpuIdR,
            command.WarehouseIdR,
            command.SphR,
            command.CylR,
            command.AddR,
            command.DiameterR,
            command.AxisR,
            command.PdR,
            command.PhR,
            command.BaseR,
            command.CenterThicknessR,
            command.KnifeSideR,
            command.DecenterR,
            command.PrismR,
            command.QtyR,
            command.SalesSpuIdL,
            command.CustomerSpuIdL,
            command.SpuIdL,
            command.WarehouseIdL,
            command.SphL,
            command.CylL,
            command.AddL,
            command.DiameterL,
            command.AxisL,
            command.PdL,
            command.PhL,
            command.BaseL,
            command.CenterThicknessL,
            command.KnifeSideL,
            command.DecenterL,
            command.PrismL,
            command.QtyL,
            command.Coating,
            command.TintingColor,
            command.Mirror,
            command.TintingCode,
            command.TintingName,
            command.Uv,
            command.Hard,
            command.Polish,
            command.Auro,
            command.Edge,
            command.SuperHole,
            command.Special,
            command.SpecialCode,
            command.ZuanKong,
            command.Frame,
            command.Remark);
    }
}
