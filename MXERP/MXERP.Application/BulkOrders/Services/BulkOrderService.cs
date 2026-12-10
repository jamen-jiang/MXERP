using MXERP.Application.BulkOrders.Commands;
using MXERP.Application.Common.Commands;
using MXERP.Application.BulkOrders.Services.Parsers;
using Snow.Excel;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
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
    private readonly IExcelReader _excelReader;
    private readonly IDiameterRepository _diameterRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ICustomerSpuRepository _customerSpuRepository;
    private readonly ISalesSkuRepository _salesSkuRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly IReadOnlyList<IBulkOrderFormatParser> _formatParsers;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelReader">工作表快照读取器</param>
    /// <param name="diameterRepository">直径仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    /// <param name="salesSkuRepository">销售SKU仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="formatParsers">订单格式解析器集合(按注册顺序试探)</param>
    public BulkOrderService(ICommandBus commandBus, IExcelReader excelReader, IDiameterRepository diameterRepository, ISalesSpuRepository salesSpuRepository, ICustomerSpuRepository customerSpuRepository, ISalesSkuRepository salesSkuRepository, IStoreRepository storeRepository, IReadOnlyList<IBulkOrderFormatParser> formatParsers)
    {
        _commandBus = commandBus;
        _excelReader = excelReader;
        _diameterRepository = diameterRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
        _salesSkuRepository = salesSkuRepository;
        _storeRepository = storeRepository;
        _formatParsers = formatParsers;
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
        List<AddBulkOrderCommand> commands = await AnalysisExcelAsync(productType, fileName, buffer, cancellationToken);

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

            if (!detail.CustomerLensCode.IsNullOrWhiteSpace())
            {
                customerSpu = await _customerSpuRepository.GetByProductTypeAndCodeAsync(productType, detail.CustomerLensCode, cancellationToken)
                    ?? throw new UserFriendlyException("客人产品" + detail.CustomerLensCode + "不存在!");

                salesSpu = await _salesSpuRepository.FindAsync(customerSpu.SalesSpuId, cancellationToken: cancellationToken);
            }
            else if (!detail.SalesLensCode.IsNullOrWhiteSpace())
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
                SpecAttributesPayload specAttributes = new SpecAttributesPayload();
                var otherAttributes = new SortedDictionary<string, object?>(StringComparer.Ordinal);

                if (isEndProduct)
                {
                    specAttributes.Sph = range.Sph;
                    specAttributes.Cyl = range.Cyl;

                    int? size = await FindDiameterSizeAsync(range.Diameter, cancellationToken);
                    otherAttributes["Size"] = size;
                }
                else
                {
                    specAttributes.Diameter = range.Diameter;
                    specAttributes.Base = range.Base;
                    specAttributes.Add = range.Add;
                    specAttributes.EyeType = range.EyeType;
                }

                string signature = SalesSku.CalculateSignature(salesSpu.Code, specAttributes.ToValueObject());
                SalesSku salesSku = await _salesSkuRepository.GetByAttributesSignatureAsync(signature, cancellationToken)
                    ?? throw new UserFriendlyException("销售产品:" + detail.SalesLensCode + "销售Sku:" + SkuAttributeUtils.ToText(specAttributes.ToValueObject()) + "不存在!");

                salesSkus.Add(new BulkOrderItemSalesSkuPayload(salesSku.Id, specAttributes, otherAttributes, range.Qty));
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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单命令列表</returns>
    private async Task<List<AddBulkOrderCommand>> AnalysisExcelAsync(string productType, string filename, byte[] buffer, CancellationToken cancellationToken)
    {
        List<ExcelSheet> sheets = _excelReader.Read(new MemoryStream(buffer)).Sheets;

        if (sheets.Count == 0)
        {
            throw new UserFriendlyException("文件:" + filename + "解析失败,请检查!");
        }

        if (!Enum.TryParse(productType, ignoreCase: true, out ProductTypeEnum type) || !Enum.IsDefined(type))
        {
            throw new UserFriendlyException("产品类型错误: " + productType);
        }

        ExcelSheet first = sheets[0];

        // 解析器按实现类全名字母序注册, 取第一个「产品类型匹配且表头命中」的处理整份文件
        IBulkOrderFormatParser? parser = _formatParsers.FirstOrDefault(candidate => candidate.ProductType == type && candidate.CanParse(first));

        if (parser is null)
        {
            throw new UserFriendlyException("订单格式错误,请检查!");
        }

        return await parser.ParseAsync(sheets, filename, cancellationToken);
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
