using System.Globalization;
using System.Text;
using MXERP.Application.Common.Excel;
using MXERP.Application.Common.Reports;
using MXERP.Application.Common.PackingSlips;
using MXERP.Application.PackingSlips.Commands;
using MXERP.Application.PackingSlips.Queries;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.PackingSlips;
using MXERP.Domain.RetailOrders;
using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Services;

/// <summary>
/// 装箱单应用服务: 对应 Java PackingSlipService
/// </summary>
/// <remarks>
/// <para>Java 侧 add / addFromColNumber / importFile 都要先向 JPDB(AS501) 拉原始单再拼装箱单,
/// .NET 侧通过 IPackingSlipOrderSource 端口取数; 端口取不到数据时按 Java 的 "原始单数据为空!" 分支处理。</para>
/// <para>importFile 用双行表头(HeaderRowCount = 2), 按客户单号分组, 每组一次导入。</para>
/// </remarks>
[ScopedService]
public sealed class PackingSlipService
{
    /// <summary>
    /// 表头行数
    /// </summary>
    public const int HeaderRowCount = 2;

    /// <summary>
    /// 首个数据行号
    /// </summary>
    public const int FirstDataRowNumber = 3;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;
    private readonly IPackingSlipOrderSource _orderSource;
    private readonly IPackingSlipQueryService _packingSlipQueryService;
    private readonly IPackingSlipRepository _packingSlipRepository;
    private readonly IRetailOrderRepository _retailOrderRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    public PackingSlipService(
        ICommandBus commandBus,
        IExcelAccessor excelAccessor,
        IPackingSlipOrderSource orderSource,
        IPackingSlipQueryService packingSlipQueryService,
        IPackingSlipRepository packingSlipRepository,
        IRetailOrderRepository retailOrderRepository,
        IStoreRepository storeRepository,
        IFastReportRenderer renderer)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
        _orderSource = orderSource;
        _packingSlipQueryService = packingSlipQueryService;
        _packingSlipRepository = packingSlipRepository;
        _retailOrderRepository = retailOrderRepository;
        _storeRepository = storeRepository;
        _renderer = renderer;
    }

    /// <summary>
    /// 按散镜订单号新增装箱单并返回镜袋贴纸
    /// </summary>
    /// <param name="number">散镜订单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>镜袋贴纸文件</returns>
    public async Task<FileDto> AddAsync(string number, CancellationToken cancellationToken = default)
    {
        RetailOrder? retailOrder = await _retailOrderRepository.GetByNumberAsync(number, cancellationToken);
        string? customerOrderNumber = retailOrder?.CustomerOrderNumber;

        PackingSlipPayload? payload = await _orderSource.GetByOrderNumberAsync(number, customerOrderNumber ?? number, cancellationToken);

        if (payload is null)
        {
            throw new ApiException("原始单数据为空!");
        }

        PackingSlip? model = await _packingSlipRepository.GetByCustomerOrderNumberAsync(payload.CustomerOrderNumber, cancellationToken);

        if (model is null)
        {
            await _commandBus.SendAsync(new AddPackingSlipCommand(payload), cancellationToken);
            model = await _packingSlipRepository.GetByBrandCustomerOrderNumberAsync(customerOrderNumber ?? string.Empty, cancellationToken);
        }

        if (model is null)
        {
            throw new ApiException("装箱单为空!");
        }

        Store? store = await _storeRepository.FindAsync(model.StoreId, cancellationToken: cancellationToken);

        if (store is null)
        {
            throw new ApiException("门店" + model.StoreId + "不存在!");
        }

        PackingSlipDto dto = await _packingSlipQueryService.GetByIdAsync(model.Id, cancellationToken) ?? ToDto(model, store);

        List<As501BillRow> bills = [];
        As501BillRow? right = As501BillRow.Create(dto, rightEye: true);
        if (right is not null)
        {
            bills.Add(right);
        }

        As501BillRow? left = As501BillRow.Create(dto, rightEye: false);
        if (left is not null)
        {
            bills.Add(left);
        }

        using MemoryStream stream = _renderer.Render("As501Bill", bills, "镜袋贴纸模板不存在!", "镜袋贴纸模板加载失败: ");

        string fileName = "镜袋贴纸" + DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) + ".fpx";

        return new FileDto(fileName, stream.ToArray(), "application/octet-stream");
    }

    /// <summary>
    /// 按采集单号新增装箱单
    /// </summary>
    /// <param name="number">采集单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task AddFromColNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        string? customerOrderNumber = await _orderSource.GetCustomerOrderNumberByColNumberAsync(number, cancellationToken);

        PackingSlipPayload? payload = await _orderSource.GetByOrderNumberAsync(number, customerOrderNumber ?? number, cancellationToken);

        if (payload is null)
        {
            throw new ApiException("原始单数据为空!");
        }

        if (await _packingSlipRepository.IsExistCustomerOrderNumberAsync(payload.CustomerOrderNumber, cancellationToken))
        {
            throw new ApiException("装箱单订单号" + number + "已存在!");
        }

        await _commandBus.SendAsync(new AddPackingSlipCommand(payload), cancellationToken);
    }

    /// <summary>
    /// 导入装箱单
    /// </summary>
    /// <param name="stream">导入文件流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<PackingSlipImportFormat> rows = _excelAccessor.ReadExcel<PackingSlipImportFormat>(stream, HeaderRowCount);

        StringBuilder message = new();

        // 与 Java 一致: 按客户单号分组, 同组只导入一次
        foreach (IGrouping<string, PackingSlipImportFormat> group in rows.GroupBy(x => x.CustomerOrderNumber ?? string.Empty))
        {
            string orderNumber = group.Key;

            if (string.IsNullOrWhiteSpace(orderNumber))
            {
                message.Append("客户单号不能为空!\n");
                continue;
            }

            try
            {
                RetailOrder? retailOrder = await _retailOrderRepository.GetByCustomerOrderNumberAsync(orderNumber, cancellationToken);
                string number;

                if (retailOrder is null)
                {
                    string? serialNumber = await _orderSource.GetSerialNumberByCustomerOrderNumberAsync(orderNumber, cancellationToken);
                    number = serialNumber ?? orderNumber;
                }
                else
                {
                    number = retailOrder.Number;
                }

                PackingSlipPayload? payload = await _orderSource.GetByOrderNumberAsync(number, orderNumber, cancellationToken);

                if (payload is null)
                {
                    message.Append("订单" + orderNumber + "原始单数据为空!\n");
                    continue;
                }

                await _commandBus.SendAsync(new ImportPackingSlipCommand(payload), cancellationToken);
                message.Append("装箱单" + orderNumber + "导入成功!\n");
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.Append("装箱单" + orderNumber + "导入失败:" + exception.Message + "\n");
            }
        }

        if (message.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, message.ToString());
        }
    }

    /// <summary>
    /// 领域实体 -> DTO(原始单端口缺失时的兜底, 保证贴纸仍可导出)
    /// </summary>
    private static PackingSlipDto ToDto(PackingSlip model, Store store)
    {
        return new PackingSlipDto
        {
            Id = model.Id,
            QrCode = model.QrCode,
            CartonNo = model.CartonNo,
            OrderNumber = model.OrderNumber,
            CustomerOrderNumber = model.CustomerOrderNumber,
            StoreId = model.StoreId,
            StoreCode = store.Code,
            StoreName = store.Name,
            StoreCityCode = store.CityCode,
            StoreCityName = store.CityName,
            StoreAreaCode = store.AreaCode,
            Orderer = model.Orderer,
            Brand = model.Brand,
            Coating = model.Coating,
            Uv = model.Uv,
            Hard = model.Hard,
            SalesLensCodeR = model.SalesLensCodeR,
            SalesLensNameR = model.SalesLensNameR,
            IsRxR = model.IsRxR,
            DiameterR = model.DiameterR,
            QtyR = model.QtyR,
            SphR = model.SphR,
            CylR = model.CylR,
            SalesLensCodeL = model.SalesLensCodeL,
            SalesLensNameL = model.SalesLensNameL,
            IsRxL = model.IsRxL,
            DiameterL = model.DiameterL,
            QtyL = model.QtyL,
            SphL = model.SphL,
            CylL = model.CylL,
            Remark = model.Remark,
            DeliveredOn = model.DeliveredOn,
        };
    }
}
