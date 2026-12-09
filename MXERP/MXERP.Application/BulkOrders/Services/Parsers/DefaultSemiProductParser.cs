using System.Globalization;
using MXERP.Application.BulkOrders.Commands;
using MXERP.Common.Excel;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.Utils;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Application.BulkOrders.Services.Parsers;

/// <summary>
/// 默认格式解析器(半成品)。
/// <para>特征: 第 1 行 Customer / 第 2 行 Order # / 第 3 行 Order ref。只处理第一个可见 sheet。从第 10 行起逐行读 RL/R/L 数量, 按 salesSpuCode 分组, 每个 SPU 生成一条明细。</para>
/// <para>仓储方法为异步, 解析入口沿用 Java 侧同步签名, 内部用 Await 阻塞等待。</para>
/// </summary>
[ScopedService]
public sealed class DefaultSemiProductParser
{
    /// <summary>
    /// ISO 日期时间候选格式(依次尝试)
    /// </summary>
    private static readonly string[] IsoDateTimeFormats =
    [
        "yyyy-MM-dd'T'HH:mm:ss",
        "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF",
        "yyyy-MM-dd'T'HH:mm",
    ];

    private readonly IStoreRepository _storeRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ISalesSkuRepository _salesSkuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="salesSkuRepository">销售SKU仓储</param>
    public DefaultSemiProductParser(IStoreRepository storeRepository, ISalesSpuRepository salesSpuRepository, ISalesSkuRepository salesSkuRepository)
    {
        _storeRepository = storeRepository;
        _salesSpuRepository = salesSpuRepository;
        _salesSkuRepository = salesSkuRepository;
    }

    /// <summary>
    /// 解析: 只处理第一个可见 sheet
    /// </summary>
    /// <param name="sheets">所有可见工作表快照</param>
    /// <param name="filename">原始文件名(用于错误信息)</param>
    /// <returns>单条订单命令的列表</returns>
    public List<AddBulkOrderCommand> Parse(List<ExcelSheet> sheets, string filename)
    {
        ExcelSheet sheet = sheets[0];
        try
        {
            return [ParseSheet(sheet)];
        }
        catch (BusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException("文件" + filename + "工作表" + sheet.Name + ":" + ex.Message);
        }
    }

    /// <summary>
    /// 解析单个 sheet 为一条订单
    /// </summary>
    /// <param name="sheet">工作表快照</param>
    /// <returns>订单命令</returns>
    private AddBulkOrderCommand ParseSheet(ExcelSheet sheet)
    {
        string remark = (sheet.GetCell(7, 2)?.Value ?? string.Empty);

        // ===== 逐行扫描范围行 =====
        var rangeItems = new List<RangeItem>();
        for (int r = 10; r <= sheet.LastRowNumber; r++)
        {
            // cell(r,1) 含 "total" → 结束扫描
            if ((sheet.GetCell(r, 1)?.Value ?? string.Empty).Contains("total", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            string salesSpuCode = (sheet.GetCell(r, 3)?.Value ?? string.Empty);
            if (string.IsNullOrWhiteSpace(salesSpuCode))
            {
                continue;
            }

            int rlQty = ToInt((sheet.GetCell(r, 12)?.Value ?? string.Empty));
            int rQty = ToInt((sheet.GetCell(r, 13)?.Value ?? string.Empty));
            int lQty = ToInt((sheet.GetCell(r, 14)?.Value ?? string.Empty));
            if (rlQty <= 0 && rQty <= 0 && lQty <= 0)
            {
                continue;
            }

            rangeItems.Add(new RangeItem(
                salesSpuCode,
                (sheet.GetCell(r, 5)?.Value ?? string.Empty), // customerOrderCode
                (sheet.GetCell(r, 7)?.Value ?? string.Empty), // packetInfo
                ToInt((sheet.GetCell(r, 9)?.Value ?? string.Empty)), // diameter
                ToInt((sheet.GetCell(r, 10)?.Value ?? string.Empty)), // base
                ToInt((sheet.GetCell(r, 11)?.Value ?? string.Empty)), // add
                rlQty,
                rQty,
                lQty,
                r));
        }

        // ===== 表头信息 =====
        string customerCode = (sheet.GetCell(1, 2)?.Value ?? string.Empty);
        if (string.IsNullOrWhiteSpace(customerCode))
        {
            throw new UserFriendlyException("Customer不允许为空!");
        }

        string innerOrderNumber = (sheet.GetCell(2, 2)?.Value ?? string.Empty);
        if (string.IsNullOrWhiteSpace(innerOrderNumber))
        {
            throw new UserFriendlyException("Order #不允许为空!");
        }

        // ===== 客户 → store =====
        Store? store = Await(_storeRepository.GetByCodeAsync(customerCode));
        if (store is null)
        {
            throw new UserFriendlyException("门店" + customerCode + "不存在!");
        }

        long storeId = store.Id;
        long companyId = store.CompanyId;

        // ===== 按 salesSpuCode 分组(保持出现顺序) =====
        var items = new List<BulkOrderItemPayload>();
        foreach (IGrouping<string, RangeItem> group in rangeItems.GroupBy(x => x.SalesSpuCode))
        {
            string salesSpuCode = group.Key;
            List<RangeItem> list = group.ToList();
            string packetInfo = group.First().PacketInfo;

            // salesSpuCode → salesSpu → 默认分配(spuId / warehouseId)
            SalesSpu? salesSpu = Await(_salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(nameof(ProductTypeEnum.SemiProduct), companyId, salesSpuCode));
            if (salesSpu is null)
            {
                throw new UserFriendlyException("销售产品" + salesSpuCode + "不存在!");
            }

            // ===== 逐行展开 RL / R / L 三种 SKU =====
            var skus = new List<BulkOrderItemSalesSkuPayload>();
            foreach (RangeItem item in list)
            {
                if (item.RlQty > 0)
                {
                    skus.Add(BuildSku(salesSpu.Id, item, nameof(EyeTypeEnum.RL), item.RlQty));
                }

                if (item.RQty > 0)
                {
                    skus.Add(BuildSku(salesSpu.Id, item, nameof(EyeTypeEnum.R), item.RQty));
                }

                if (item.LQty > 0)
                {
                    skus.Add(BuildSku(salesSpu.Id, item, nameof(EyeTypeEnum.L), item.LQty));
                }
            }

            items.Add(new BulkOrderItemPayload(
                salesSpu.Id,
                salesSpuCode,
                null, // customerSpuId
                null, // customerSpuCode
                packetInfo,
                remark,
                skus,
                null,
                null)); // attachments
        }

        // ===== 订单头信息 =====
        string customerOrderNumber = customerCode + "-" + innerOrderNumber;
        string customerPONumber = (sheet.GetCell(4, 2)?.Value ?? string.Empty);
        string orderRef = (sheet.GetCell(3, 2)?.Value ?? string.Empty);

        DateTime? deliveryOn = ParseDateTime((sheet.GetCell(6, 2)?.Value ?? string.Empty)) ?? DateTime.Now.AddDays(7);

        return new AddBulkOrderCommand(
            nameof(ProductTypeEnum.SemiProduct),
            storeId,
            companyId,
            customerOrderNumber,
            customerPONumber,
            orderRef,
            null, // customerSerialNumber
            null, // transportWay
            deliveryOn,
            remark,
            items);
    }

    /// <summary>
    /// 按眼睛类型构造一个 SKU 载荷
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="item">范围行</param>
    /// <param name="eyeType">眼睛类型编码</param>
    /// <param name="qty">数量</param>
    /// <returns>SKU 载荷</returns>
    private BulkOrderItemSalesSkuPayload BuildSku(long salesSpuId, RangeItem item, string eyeType, int qty)
    {
        var skuAttrs = new SortedDictionary<string, object?>(StringComparer.Ordinal);
        skuAttrs["Diameter"] = item.Diameter;
        skuAttrs["Base"] = item.Base;
        skuAttrs["Add"] = item.Add;
        skuAttrs["EyeType"] = eyeType;

        var otherAttrs = new SortedDictionary<string, object?>(StringComparer.Ordinal);
        otherAttrs["CustomerOrderCode"] = item.CustomerOrderCode;

        string signature = SalesSku.CalculateSignature(salesSpuId, skuAttrs);
        SalesSku? salesSku = Await(_salesSkuRepository.GetByAttributesSignatureAsync(signature));
        if (salesSku is null)
        {
            throw new UserFriendlyException("销售Sku " + SkuAttributeUtils.ToText(skuAttrs) + "不存在");
        }

        return new BulkOrderItemSalesSkuPayload(salesSku.Id, skuAttrs, otherAttrs, qty);
    }

    /// <summary>
    /// 解析日期文本: 先按 ISO LocalDateTime, 再退化到 ISO LocalDate(取当天 0 点)
    /// </summary>
    /// <param name="s">日期文本</param>
    /// <returns>解析结果; 空或无法识别返回 null</returns>
    private static DateTime? ParseDateTime(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            return null;
        }

        if (DateTime.TryParseExact(s, IsoDateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime))
        {
            return dateTime;
        }

        if (DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }

        return null;
    }

    /// <summary>
    /// 文本转 int, 失败返回 0
    /// </summary>
    /// <param name="s">文本</param>
    /// <returns>数值</returns>
    private static int ToInt(string s)
    {
        return int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value) ? value : 0;
    }

    /// <summary>
    /// 同步等待异步任务(解析入口保持同步签名)
    /// </summary>
    /// <typeparam name="T">结果类型</typeparam>
    /// <param name="task">任务</param>
    /// <returns>任务结果</returns>
    private static T Await<T>(Task<T> task)
    {
        return task.GetAwaiter().GetResult();
    }

    /// <summary>
    /// 范围行: 原始 Excel 一行的读取结果
    /// </summary>
    /// <param name="SalesSpuCode">销售 SPU 编码</param>
    /// <param name="CustomerOrderCode">客户订单号</param>
    /// <param name="PacketInfo">包装信息</param>
    /// <param name="Diameter">直径(×100 的整数)</param>
    /// <param name="Base">基弧(×100 的整数)</param>
    /// <param name="Add">加光(×100 的整数)</param>
    /// <param name="RlQty">RL 数量</param>
    /// <param name="RQty">R 数量</param>
    /// <param name="LQty">L 数量</param>
    /// <param name="Row">原始行号(1-based, 用于调试)</param>
    private sealed record RangeItem(string SalesSpuCode, string CustomerOrderCode, string PacketInfo, int Diameter, int Base, int Add, int RlQty, int RQty, int LQty, int Row);
}
