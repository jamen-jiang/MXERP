using System.Globalization;
using MXERP.Application.BulkOrders.Commands;
using MXERP.Common.Excel;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.Utils;
using MXERP.Domain.Diameters;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Application.BulkOrders.Services.Parsers;

/// <summary>
/// 默认格式解析器(成品)。
/// <para>特征: 第一行 Lens Type / Customer PO, 第二行 Inner Order No。支持多 sheet: 每个可见 sheet 生成一条订单明细, 最后合成一条订单。SPH 为行、CYL 为列, 单元格填充色映射到镜片尺寸。</para>
/// <para>仓储方法为异步, 解析入口沿用 Java 侧同步签名, 内部用 Await 阻塞等待。</para>
/// </summary>
[ScopedService]
public sealed class DefaultEndProductParser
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

    private readonly IDiameterRepository _diameterRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ISalesSkuRepository _salesSkuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="diameterRepository">直径仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="salesSkuRepository">销售SKU仓储</param>
    public DefaultEndProductParser(IDiameterRepository diameterRepository, IStoreRepository storeRepository, ISalesSpuRepository salesSpuRepository, ISalesSkuRepository salesSkuRepository)
    {
        _diameterRepository = diameterRepository;
        _storeRepository = storeRepository;
        _salesSpuRepository = salesSpuRepository;
        _salesSkuRepository = salesSkuRepository;
    }

    /// <summary>
    /// 解析: 每个可见 sheet 产出一条明细, 最后合成一条订单
    /// </summary>
    /// <param name="sheets">所有可见工作表快照</param>
    /// <param name="filename">原始文件名(用于错误信息)</param>
    /// <returns>单条订单命令的列表</returns>
    public List<AddBulkOrderCommand> Parse(List<ExcelSheet> sheets, string filename)
    {
        List<Diameter> diameters = Await(_diameterRepository.GetListAsync(cancellationToken: CancellationToken.None));
        ExcelSheet first = sheets[0];

        // 订单主信息只取第一个可见 sheet
        string customerCode = (first.GetCell(3, 3)?.Value ?? string.Empty);
        if (string.IsNullOrWhiteSpace(customerCode))
        {
            throw new UserFriendlyException("文件" + filename + "工作表" + first.Name + ":Customer不允许为空!");
        }

        string innerOrderNo = (first.GetCell(2, 13)?.Value ?? string.Empty);
        if (string.IsNullOrWhiteSpace(innerOrderNo))
        {
            throw new UserFriendlyException("文件" + filename + "工作表" + first.Name + ":Inner Order No不允许为空!");
        }

        Store? store = Await(_storeRepository.GetByCodeAsync(customerCode));
        if (store is null)
        {
            throw new UserFriendlyException("门店" + customerCode + "不存在!");
        }

        var items = new List<BulkOrderItemPayload>();
        foreach (ExcelSheet sheet in sheets)
        {
            try
            {
                items.Add(ParseSheet(sheet, store.CompanyId, diameters));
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

        // customerCode → storeId / companyId
        long storeId = store.Id;
        long companyId = store.CompanyId;

        string customerOrderNumber = customerCode + "-" + innerOrderNo;
        string orderRef = (first.GetCell(3, 13)?.Value ?? string.Empty);
        string customerPONumber = (first.GetCell(1, 13)?.Value ?? string.Empty);
        string remark = string.IsNullOrWhiteSpace((first.GetCell(8, 3)?.Value ?? string.Empty)) ? (first.GetCell(8, 2)?.Value ?? string.Empty) : (first.GetCell(8, 3)?.Value ?? string.Empty);

        // 交付日期: ISO 优先, 退化到 yyyy-MM-dd, 再退化到"今天 + 7 天"
        DateTime? deliveryOn = ParseDateTime((first.GetCell(5, 3)?.Value ?? string.Empty)) ?? DateTime.Now.AddDays(7);

        return
        [
            new AddBulkOrderCommand(
                nameof(ProductTypeEnum.EndProduct),
                storeId,
                companyId,
                customerOrderNumber,
                customerPONumber,
                orderRef,
                null, // customerSerialNumber
                null, // transportWay
                deliveryOn,
                remark,
                items)
        ];
    }

    /// <summary>
    /// 解析单个 sheet 为一条订单明细
    /// </summary>
    /// <param name="sheet">工作表快照</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="diameters">镜片尺寸字典(用于按颜色匹配)</param>
    /// <returns>明细 payload</returns>
    private BulkOrderItemPayload ParseSheet(ExcelSheet sheet, long companyId, List<Diameter> diameters)
    {
        string salesSpuCode = (sheet.GetCell(2, 18)?.Value ?? string.Empty);
        if (string.IsNullOrWhiteSpace(salesSpuCode))
        {
            throw new UserFriendlyException("Sales Code不允许为空!");
        }

        string packetInfo = (sheet.GetCell(4, 12)?.Value ?? string.Empty);
        string detailRemark = string.IsNullOrWhiteSpace((sheet.GetCell(7, 3)?.Value ?? string.Empty)) ? (sheet.GetCell(7, 2)?.Value ?? string.Empty) : (sheet.GetCell(7, 3)?.Value ?? string.Empty);

        SalesSpu? salesSpu = Await(_salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(nameof(ProductTypeEnum.EndProduct), companyId, salesSpuCode));
        if (salesSpu is null)
        {
            throw new UserFriendlyException("销售产品" + salesSpuCode + "不存在!");
        }

        var skus = new List<BulkOrderItemSalesSkuPayload>();
        int cylRow = 10;
        int sphColumn = 1;

        for (int c = 2; c <= sheet.LastColumnNumber; c++)
        {
            if ((sheet.GetCell(cylRow, c)?.Value ?? string.Empty).Contains("TOTAL", StringComparison.OrdinalIgnoreCase))
            {
                c += 2;
                if ((sheet.GetCell(cylRow, c)?.Value ?? string.Empty).Length == 0)
                {
                    break;
                }

                sphColumn = c;
                continue;
            }

            for (int r = 11; r <= sheet.LastRowNumber; r++)
            {
                string sphStr = (sheet.GetCell(r, sphColumn)?.Value ?? string.Empty);

                if (sphColumn == 1 && sphStr.Contains("PLANO", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (sphStr.Contains("TOTAL", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                string cylStr = (sheet.GetCell(cylRow, c)?.Value ?? string.Empty);
                string qtyStr = (sheet.GetCell(r, c)?.Value ?? string.Empty);

                if (qtyStr.Contains('.'))
                {
                    throw new UserFriendlyException("SPH:" + sphStr + ",CYL:" + cylStr + "数量只能是整数!");
                }

                // SPH / CYL 以"度"为单位 ×100 存整数; PLANO 视为 0
                int sph = sphStr.Contains("PLANO", StringComparison.OrdinalIgnoreCase) ? 0 : RoundHundredths(ToDouble(sphStr));
                int cyl = RoundHundredths(ToDouble(cylStr));
                double qty = ToDouble(qtyStr);

                if (qty <= 0)
                {
                    continue;
                }

                // 关键属性: SPH / CYL
                var skuAttrs = new SortedDictionary<string, object?>(StringComparer.Ordinal);
                skuAttrs["SPH"] = sph;
                skuAttrs["CYL"] = cyl;

                // 填充色 → 镜片尺寸 → 非关键属性 Size
                string? colorHex = sheet.GetCell(r, c)?.Color;
                Diameter? diameter = diameters.FirstOrDefault(x => string.Equals(x.Color, colorHex, StringComparison.Ordinal));

                var otherAttrs = new SortedDictionary<string, object?>(StringComparer.Ordinal);
                otherAttrs["Size"] = diameter?.Size;

                string signature = SalesSku.CalculateSignature(salesSpu.Id, skuAttrs);
                SalesSku? salesSku = Await(_salesSkuRepository.GetByAttributesSignatureAsync(signature));
                if (salesSku is null)
                {
                    throw new UserFriendlyException("销售Sku " + SkuAttributeUtils.ToText(skuAttrs) + "不存在");
                }

                skus.Add(new BulkOrderItemSalesSkuPayload(salesSku.Id, skuAttrs, otherAttrs, qty));
            }
        }

        return new BulkOrderItemPayload(
            salesSpu.Id,
            salesSpuCode,
            null, // customerSpuId
            null, // customerSpuCode
            packetInfo,
            detailRemark,
            skus,
            null,
            new Dictionary<string, byte[]>(sheet.Pictures));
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
    /// 文本转 double, 失败返回 0
    /// </summary>
    /// <param name="s">文本</param>
    /// <returns>数值</returns>
    private static double ToDouble(string s)
    {
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? value : 0d;
    }

    /// <summary>
    /// 度数 ×100 后取整(等价 Java Math.round: floor(x + 0.5))
    /// </summary>
    /// <param name="value">度数</param>
    /// <returns>整数度数</returns>
    private static int RoundHundredths(double value)
    {
        return (int)Math.Floor((value * 100d) + 0.5d);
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
}
