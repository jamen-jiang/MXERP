using MXERP.Domain.ExternalLeaveStockOrders;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Commands;

/// <summary>
/// 新增外部出库单命令(对应 Java AddExternalLeaveStockOrderCommand)
/// </summary>
public class AddExternalLeaveStockOrderCommand : ICommand
{

    public AddExternalLeaveStockOrderCommand(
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
    {
        ProductType = productType;
        StoreId = storeId;
        CustomerOrderNumber = customerOrderNumber;
        CustomerPONumber = customerPONumber;
        SalesSpuId = salesSpuId;
        SpuId = spuId;
        OrderQty = orderQty;
        Qty = qty;
        SongCangKu = songCangKu;
        FaLiao = faLiao;
        KouZhang = kouZhang;
        SongBaoZhuang = songBaoZhuang;
        Etc = etc;
        DaMai = daMai;
        HuangYou = huangYou;
        DaYinTiaoMa = daYinTiaoMa;
        HuanJingDai = huanJingDai;
        TieBeiTie = tieBeiTie;
        DaBao = daBao;
        ZhuangXiangMingXi = zhuangXiangMingXi;
        ChuHuoJianCha = chuHuoJianCha;
        FengXiang = fengXiang;
        OrderOn = orderOn;
        DeliveryOn = deliveryOn;
        Remark = remark;
    }

    public AddExternalLeaveStockOrderCommand(

    )
    {

    }
    /// <summary>
    /// 构造器
    /// </summary>
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; } = string.Empty;

    /// <summary>
    /// 门店Id
    /// </summary>
    public long StoreId { get; private set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; private set; } = string.Empty;

    /// <summary>
    /// 客户PO号(可空)
    /// </summary>
    public string? CustomerPONumber { get; private set; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; private set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; private set; }

    /// <summary>
    /// 来单数量
    /// </summary>
    public int OrderQty { get; private set; }

    /// <summary>
    /// 出库数量
    /// </summary>
    public int Qty { get; private set; }

    /// <summary>
    /// 送仓库
    /// </summary>
    public bool SongCangKu { get; private set; }

    /// <summary>
    /// 发料
    /// </summary>
    public bool FaLiao { get; private set; }

    /// <summary>
    /// 扣账
    /// </summary>
    public bool KouZhang { get; private set; }

    /// <summary>
    /// 送包装
    /// </summary>
    public bool SongBaoZhuang { get; private set; }

    /// <summary>
    /// ETC
    /// </summary>
    public bool Etc { get; private set; }

    /// <summary>
    /// 打唛
    /// </summary>
    public bool DaMai { get; private set; }

    /// <summary>
    /// 黄油
    /// </summary>
    public bool HuangYou { get; private set; }

    /// <summary>
    /// 打印条码
    /// </summary>
    public bool DaYinTiaoMa { get; private set; }

    /// <summary>
    /// 换镜袋
    /// </summary>
    public bool HuanJingDai { get; private set; }

    /// <summary>
    /// 贴背贴
    /// </summary>
    public bool TieBeiTie { get; private set; }

    /// <summary>
    /// 打包
    /// </summary>
    public bool DaBao { get; private set; }

    /// <summary>
    /// 装箱明细
    /// </summary>
    public bool ZhuangXiangMingXi { get; private set; }

    /// <summary>
    /// 出货检查
    /// </summary>
    public bool ChuHuoJianCha { get; private set; }

    /// <summary>
    /// 封箱
    /// </summary>
    public bool FengXiang { get; private set; }

    /// <summary>
    /// 订单时间
    /// </summary>
    public DateTime OrderOn { get; private set; }

    /// <summary>
    /// 预出货时间(可空)
    /// </summary>
    public DateTime? DeliveryOn { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 新增外部出库单命令处理器
/// </summary>
[TransientService]
public sealed class AddExternalLeaveStockOrderCommandHandler : ICommandHandler<AddExternalLeaveStockOrderCommand>
{
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly ExternalLeaveStockOrderFactory _factory;
    private readonly IExternalLeaveStockOrderRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="factory">外部出库单工厂</param>
    /// <param name="repository">外部出库单仓储</param>
    public AddExternalLeaveStockOrderCommandHandler(
        ISalesSpuRepository salesSpuRepository,
        IStoreRepository storeRepository,
        ExternalLeaveStockOrderFactory factory,
        IExternalLeaveStockOrderRepository repository)
    {
        _salesSpuRepository = salesSpuRepository;
        _storeRepository = storeRepository;
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddExternalLeaveStockOrderCommand command, CancellationToken cancellationToken = default)
    {
        Store store = await _storeRepository.FindAsync(command.StoreId, cancellationToken)
            ?? throw new UserFriendlyException($"门店{command.StoreId}不存在!");

        SalesSpu salesSpu = await _salesSpuRepository.FindAsync(command.SalesSpuId, cancellationToken)
            ?? throw new UserFriendlyException($"销售产品{command.SalesSpuId}不存在!");

        ExternalLeaveStockOrder model = await _factory.CreateAsync(
            command.ProductType,
            store.Id,
            store.CustomerGroupId,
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

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
    }
}
