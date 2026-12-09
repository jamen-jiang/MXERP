using MXERP.Application.BulkOrders.Commands;
using MXERP.Application.BulkOrders.Services.Parsers;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.Utils;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Diameters;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Services;

/// <summary>
/// 批量订单应用服务(对应 Java BulkOrderService)
/// </summary>
[ScopedService]
public sealed class BulkOrderService
{
    private readonly ICommandBus _commandBus;
    private readonly ClosedXmlExcelSheetReader _excelSheetReader;
    private readonly IDiameterRepository _diameterRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ICustomerSpuRepository _customerSpuRepository;
    private readonly ISalesSkuRepository _salesSkuRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly DefaultEndProductParser _defaultEndProductParser;
    private readonly SmdFormat1Parser _smdFormat1Parser;
    private readonly SmdFormat2Parser _smdFormat2Parser;
    private readonly DefaultSemiProductParser _defaultSemiProductParser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelSheetReader">工作表快照读取器</param>
    /// <param name="diameterRepository">直径仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    /// <param name="salesSkuRepository">销售SKU仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="defaultEndProductParser">成品默认格式解析器</param>
    /// <param name="smdFormat1Parser">SMD格式1解析器</param>
    /// <param name="smdFormat2Parser">SMD格式2解析器</param>
    /// <param name="defaultSemiProductParser">半成品默认格式解析器</param>
    public BulkOrderService(ICommandBus commandBus, ClosedXmlExcelSheetReader excelSheetReader, IDiameterRepository diameterRepository, ISalesSpuRepository salesSpuRepository, ICustomerSpuRepository customerSpuRepository, ISalesSkuRepository salesSkuRepository, IStoreRepository storeRepository, DefaultEndProductParser defaultEndProductParser, SmdFormat1Parser smdFormat1Parser, SmdFormat2Parser smdFormat2Parser, DefaultSemiProductParser defaultSemiProductParser)
    {
        _commandBus = commandBus;
        _excelSheetReader = excelSheetReader;
        _diameterRepository = diameterRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
        _salesSkuRepository = salesSkuRepository;
        _storeRepository = storeRepository;
        _defaultEndProductParser = defaultEndProductParser;
        _smdFormat1Parser = smdFormat1Parser;
        _smdFormat2Parser = smdFormat2Parser;
        _defaultSemiProductParser = defaultSemiProductParser;
    }

    /// <summary>
    /// 从 Excel 导入外部批量订单: 解析后逐条发命令
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="fileName">文件名</param>
    /// <param name="buffer">Excel 字节内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportFromExcelAsync(string productType, string fileName, byte[] buffer, CancellationToken cancellationToken = default)
    {
        List<AddBulkOrderCommand> commands = AnalysisExcel(productType, fileName, buffer);

        foreach (AddBulkOrderCommand command in commands)
        {
            await _commandBus.SendAsync(command, cancellationToken);
        }
    }

    /// <summary>
    /// 添加外部批量订单(结构化请求)
    /// </summary>
    /// <param name="request">外部批量订单请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单号</returns>
    public async Task<string> AddExternalBulkOrderAsync(ExternalBulkOrderRequest request, CancellationToken cancellationToken = default)
    {
        Store store = await _storeRepository.GetByCodeAsync(request.CustomerCode, cancellationToken)
            ?? throw new UserFriendlyException("门店:" + request.CustomerCode + "不存在!");

        string productType = request.ProductType ?? nameof(ProductTypeEnum.EndProduct);
        bool isEndProduct = productType == nameof(ProductTypeEnum.EndProduct);

        var bulkOrderItems = new List<BulkOrderItemPayload>();

        foreach (ExternalBulkOrderDetailRequest detail in request.BulkOrderDetails)
        {
            SalesSpu? salesSpu = null;
            CustomerSpu? customerSpu = null;

            if (!string.IsNullOrWhiteSpace(detail.CustomerLensCode))
            {
                customerSpu = await _customerSpuRepository.GetByProductTypeAndCodeAsync(productType, detail.CustomerLensCode, cancellationToken)
                    ?? throw new UserFriendlyException("客人产品" + detail.CustomerLensCode + "不存在!");

                salesSpu = await _salesSpuRepository.FindAsync(customerSpu.SalesSpuId, cancellationToken: cancellationToken);
            }
            else if (!string.IsNullOrWhiteSpace(detail.SalesLensCode))
            {
                salesSpu = await _salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(productType, store.CompanyId, detail.SalesLensCode, cancellationToken)
                    ?? throw new UserFriendlyException("销售产品" + detail.SalesLensCode + "不存在!");
            }
            else
            {
                throw new UserFriendlyException("销售产品和客人产品不允许都为空!");
            }

            if (salesSpu is null)
            {
                throw new UserFriendlyException("销售产品不存在!");
            }

            var salesSkus = new List<BulkOrderItemSalesSkuPayload>();

            foreach (ExternalProductDetailRequest range in detail.ProductDetails)
            {
                var skuAttributes = new SortedDictionary<string, object?>(StringComparer.Ordinal);
                var otherAttributes = new SortedDictionary<string, object?>(StringComparer.Ordinal);

                if (isEndProduct)
                {
                    skuAttributes["SPH"] = range.Sph;
                    skuAttributes["CYL"] = range.Cyl;

                    int? size = await FindDiameterSizeAsync(range.Diameter, cancellationToken);
                    otherAttributes["Size"] = size;
                }
                else
                {
                    skuAttributes["Diameter"] = range.Diameter;
                    skuAttributes["Base"] = range.Base;
                    skuAttributes["Add"] = range.Add;
                    skuAttributes["EyeType"] = range.EyeType;
                }

                string signature = SalesSku.CalculateSignature(salesSpu.Id, skuAttributes);
                SalesSku salesSku = await _salesSkuRepository.GetByAttributesSignatureAsync(signature, cancellationToken)
                    ?? throw new UserFriendlyException("销售产品:" + detail.SalesLensCode + "销售Sku:" + SkuAttributeUtils.ToText(skuAttributes) + "不存在!");

                salesSkus.Add(new BulkOrderItemSalesSkuPayload(salesSku.Id, skuAttributes, otherAttributes, range.Qty));
            }

            bulkOrderItems.Add(new BulkOrderItemPayload(
                salesSpu.Id,
                salesSpu.Code,
                customerSpu?.Id,
                customerSpu?.Code,
                detail.PacketInfo,
                detail.Remark,
                salesSkus,
                null,
                null));
        }

        var command = new AddBulkOrderCommand(
            productType,
            store.Id,
            store.CompanyId,
            request.CustomerOrderNumber,
            request.CustomerOrderPONumber,
            request.OrderRef,
            request.CustomerSerialNumber,
            request.TransportWay,
            request.DeliveryOn,
            request.Remark,
            bulkOrderItems);

        return await _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// 解析订单 Excel, 按表头特征路由到对应解析器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="filename">文件名</param>
    /// <param name="buffer">Excel 字节内容</param>
    /// <returns>批量订单命令列表</returns>
    private List<AddBulkOrderCommand> AnalysisExcel(string productType, string filename, byte[] buffer)
    {
        List<ExcelSheet> sheets = _excelSheetReader.Read(buffer);

        if (sheets.Count == 0)
        {
            throw new UserFriendlyException("文件:" + filename + "解析失败,请检查!");
        }

        ExcelSheet first = sheets[0];

        if (!Enum.TryParse(productType, ignoreCase: true, out ProductTypeEnum type) || !Enum.IsDefined(type))
        {
            throw new UserFriendlyException("产品类型错误: " + productType);
        }

        return type switch
        {
            ProductTypeEnum.EndProduct => ParseEndProduct(sheets, first, filename),
            ProductTypeEnum.SemiProduct => ParseSemiProduct(sheets, first, filename),
            _ => throw new UserFriendlyException("暂不支持的订单产品类型: " + type),
        };
    }

    /// <summary>
    /// 成品: 4 种格式, 按表头特征路由
    /// </summary>
    /// <param name="sheets">工作表快照列表</param>
    /// <param name="first">第一个工作表</param>
    /// <param name="filename">文件名</param>
    /// <returns>批量订单命令列表</returns>
    private List<AddBulkOrderCommand> ParseEndProduct(List<ExcelSheet> sheets, ExcelSheet first, string filename)
    {
        if (MatchesDefaultEndProduct(first))
        {
            return _defaultEndProductParser.Parse(sheets, filename);
        }

        if (MatchesSmdFormat1(first))
        {
            return _smdFormat1Parser.Parse(sheets, filename);
        }

        if (MatchesSmdFormat2(first))
        {
            return _smdFormat2Parser.Parse(sheets, filename);
        }

        throw new UserFriendlyException("订单格式错误,请检查!");
    }

    /// <summary>
    /// 半成品: 1 种格式
    /// </summary>
    /// <param name="sheets">工作表快照列表</param>
    /// <param name="first">第一个工作表</param>
    /// <param name="filename">文件名</param>
    /// <returns>批量订单命令列表</returns>
    private List<AddBulkOrderCommand> ParseSemiProduct(List<ExcelSheet> sheets, ExcelSheet first, string filename)
    {
        if (MatchesDefaultSemiProduct(first))
        {
            return _defaultSemiProductParser.Parse(sheets, filename);
        }

        throw new UserFriendlyException("订单格式错误,请检查!");
    }

    /// <summary>
    /// 默认格式(成品): Lens Type + Customer PO + Inner Order No
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <returns>匹配返回 true</returns>
    private static bool MatchesDefaultEndProduct(ExcelSheet sheet)
    {
        return Contains((sheet.GetCell(1, 1)?.Value ?? string.Empty), "Lens Type")
            && Contains((sheet.GetCell(1, 11)?.Value ?? string.Empty), "Customer PO")
            && Contains((sheet.GetCell(2, 11)?.Value ?? string.Empty), "Inner Order No");
    }

    /// <summary>
    /// SMD 格式 1: 訂單號 + 鏡種 + 訂單日期
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <returns>匹配返回 true</returns>
    private static bool MatchesSmdFormat1(ExcelSheet sheet)
    {
        return Contains((sheet.GetCell(1, 1)?.Value ?? string.Empty), "訂單號")
            && Contains((sheet.GetCell(2, 1)?.Value ?? string.Empty), "鏡種")
            && Contains((sheet.GetCell(3, 1)?.Value ?? string.Empty), "訂單日期");
    }

    /// <summary>
    /// SMD 格式 2: 採購訂單 + 訂單號 + 部門
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <returns>匹配返回 true</returns>
    private static bool MatchesSmdFormat2(ExcelSheet sheet)
    {
        return Contains((sheet.GetCell(1, 1)?.Value ?? string.Empty), "採購訂單")
            && Contains((sheet.GetCell(2, 1)?.Value ?? string.Empty), "訂單號")
            && Contains((sheet.GetCell(3, 1)?.Value ?? string.Empty), "部門");
    }

    /// <summary>
    /// 默认格式(半成品): Customer + Order # + Order ref
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <returns>匹配返回 true</returns>
    private static bool MatchesDefaultSemiProduct(ExcelSheet sheet)
    {
        return Contains((sheet.GetCell(1, 1)?.Value ?? string.Empty), "Customer")
            && Contains((sheet.GetCell(2, 1)?.Value ?? string.Empty), "Order #")
            && Contains((sheet.GetCell(3, 1)?.Value ?? string.Empty), "Order ref");
    }

    /// <summary>
    /// 忽略大小写包含
    /// </summary>
    /// <param name="source">源文本</param>
    /// <param name="value">目标文本</param>
    /// <returns>包含返回 true</returns>
    private static bool Contains(string source, string value)
    {
        return source.Contains(value, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 按直径 Size 查找, 找不到时兜底取默认直径
    /// </summary>
    /// <param name="size">直径 Size(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>直径 Size</returns>
    private async Task<int?> FindDiameterSizeAsync(int? size, CancellationToken cancellationToken)
    {
        Diameter? matched = size is null ? null : await _diameterRepository.GetBySizeAsync(size.Value, cancellationToken);

        if (matched is not null)
        {
            return matched.Size;
        }

        Diameter? fallback = await _diameterRepository.GetDefaultAsync(cancellationToken);

        return fallback?.Size;
    }
}
