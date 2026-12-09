using System.Globalization;
using MXERP.Application.BulkOrders.Commands;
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

namespace MXERP.Application.BulkOrders.Services.Parsers;

/// <summary>
/// SMD 格式 1 解析器(成品)。
/// <para>特征: 第 1 行含"訂單號", 第 2 行含"鏡種", 第 3 行含"訂單日期"。每个可见 sheet 生成一条独立订单。SPH/CYL 已是整数, 不再 ×100。镜片尺寸取默认直径。</para>
/// <para>仓储方法为异步, 解析入口沿用 Java 侧同步签名, 内部用 Await 阻塞等待。</para>
/// </summary>
[ScopedService]
public sealed class SmdFormat1Parser
{
    private readonly IDiameterRepository _diameterRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ISalesSkuRepository _salesSkuRepository;
    private readonly ICustomerSpuRepository _customerSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="diameterRepository">直径仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="salesSkuRepository">销售SKU仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    public SmdFormat1Parser(IDiameterRepository diameterRepository, IStoreRepository storeRepository, ISalesSpuRepository salesSpuRepository, ISalesSkuRepository salesSkuRepository, ICustomerSpuRepository customerSpuRepository)
    {
        _diameterRepository = diameterRepository;
        _storeRepository = storeRepository;
        _salesSpuRepository = salesSpuRepository;
        _salesSkuRepository = salesSkuRepository;
        _customerSpuRepository = customerSpuRepository;
    }

    /// <summary>
    /// 解析: 每个可见 sheet 生成一条独立订单
    /// </summary>
    /// <param name="sheets">所有可见工作表快照</param>
    /// <param name="filename">原始文件名(用于错误信息)</param>
    /// <returns>订单命令列表</returns>
    public List<AddBulkOrderCommand> Parse(List<ExcelSheet> sheets, string filename)
    {
        List<Diameter> diameters = Await(_diameterRepository.GetListAsync(cancellationToken: CancellationToken.None));
        Diameter? defaultDiameter = diameters.FirstOrDefault(x => x.IsDefault);

        var orders = new List<AddBulkOrderCommand>();
        foreach (ExcelSheet sheet in sheets)
        {
            try
            {
                orders.Add(ParseSheet(sheet, defaultDiameter));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("文件名" + filename + "工作表" + sheet.Name + ":" + ex.Message);
            }
        }

        return orders;
    }

    /// <summary>
    /// 解析单个 sheet 为一条订单
    /// </summary>
    /// <param name="sheet">工作表快照</param>
    /// <param name="defaultDiameter">默认镜片尺寸</param>
    /// <returns>订单命令</returns>
    private AddBulkOrderCommand ParseSheet(ExcelSheet sheet, Diameter? defaultDiameter)
    {
        // ===== 表头信息(key:value 格式) =====
        string customerCode = AfterColon((sheet.GetCell(5, 1)?.Value ?? string.Empty));
        if (string.IsNullOrWhiteSpace(customerCode))
        {
            throw new UserFriendlyException("客戶代碼不允许为空!");
        }

        string customerOrderNumber = AfterColon((sheet.GetCell(4, 1)?.Value ?? string.Empty));
        string customerPONumber = AfterColon((sheet.GetCell(1, 1)?.Value ?? string.Empty));
        string customerSerialNumber = AfterColon((sheet.GetCell(6, 1)?.Value ?? string.Empty));

        // ===== SPU 编码: unicode 优先级高于 cell(2,1) =====
        string unicode = (sheet.GetCell(9, 1)?.Value ?? string.Empty);
        string salesSpuCode;
        string? customerSpuCode = null;
        if (!string.IsNullOrWhiteSpace(unicode))
        {
            salesSpuCode = AfterColon(unicode);
            customerSpuCode = AfterColon((sheet.GetCell(2, 1)?.Value ?? string.Empty));
        }
        else
        {
            salesSpuCode = AfterColon((sheet.GetCell(2, 1)?.Value ?? string.Empty));
        }

        string remark = (sheet.GetCell(8, 1)?.Value ?? string.Empty);

        // ===== 客户 → store =====
        Store? store = Await(_storeRepository.GetByCodeAsync(customerCode));
        if (store is null)
        {
            throw new UserFriendlyException("门店" + customerCode + "不存在!");
        }

        long storeId = store.Id;
        long companyId = store.CompanyId;

        // ===== SPU 解析 =====
        SalesSpu? salesSpu = Await(_salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(nameof(ProductTypeEnum.EndProduct), companyId, salesSpuCode));
        if (salesSpu is null)
        {
            throw new UserFriendlyException("销售产品" + salesSpuCode + "不存在!");
        }

        CustomerSpu? customerSpu = null;
        if (!string.IsNullOrWhiteSpace(customerSpuCode))
        {
            customerSpu = Await(_customerSpuRepository.GetByProductTypeAndCodeAsync(nameof(ProductTypeEnum.EndProduct), customerSpuCode));
        }

        // ===== 遍历交叉表 =====
        var skus = new List<BulkOrderItemSalesSkuPayload>();
        int cylRow = 10;
        int sphColumn = 1;

        for (int c = 2; c <= sheet.LastColumnNumber; c++)
        {
            // 列方向碰到"合計"结束
            if ((sheet.GetCell(cylRow, c)?.Value ?? string.Empty).Contains("合計", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            for (int r = 11; r <= sheet.LastRowNumber; r++)
            {
                // 行方向碰到"合計"结束
                if ((sheet.GetCell(r, sphColumn)?.Value ?? string.Empty).Contains("合計", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                string sphStr = (sheet.GetCell(r, sphColumn)?.Value ?? string.Empty);
                string cylStr = (sheet.GetCell(cylRow, c)?.Value ?? string.Empty);
                string qtyStr = (sheet.GetCell(r, c)?.Value ?? string.Empty);

                if (qtyStr.Contains('.'))
                {
                    throw new UserFriendlyException("SPH:" + sphStr + ",CYL:" + cylStr + "数量只能是整数!");
                }

                // SMD 格式 SPH/CYL 已是整数(单位: 度 ×100)
                int sph = ToInt(sphStr);
                int cyl = ToInt(cylStr);
                double qty = ToDouble(qtyStr);

                if (qty <= 0)
                {
                    continue;
                }

                var skuAttrs = new SortedDictionary<string, object?>(StringComparer.Ordinal);
                skuAttrs["SPH"] = sph;
                skuAttrs["CYL"] = cyl;

                var otherAttrs = new SortedDictionary<string, object?>(StringComparer.Ordinal);
                otherAttrs["Size"] = defaultDiameter?.Size;

                // salesSkuId = 通过签名查
                string signature = SalesSku.CalculateSignature(salesSpu.Id, skuAttrs);
                SalesSku? salesSku = Await(_salesSkuRepository.GetByAttributesSignatureAsync(signature));
                if (salesSku is null)
                {
                    throw new UserFriendlyException("销售Sku " + SkuAttributeUtils.ToText(skuAttrs) + "不存在");
                }

                skus.Add(new BulkOrderItemSalesSkuPayload(salesSku.Id, skuAttrs, otherAttrs, qty));
            }
        }

        // ===== 组装明细 =====
        BulkOrderItemPayload item = new(
            salesSpu.Id,
            salesSpuCode,
            customerSpu?.Id, // customerSpuId
            customerSpuCode,
            null, // packetInfo
            remark,
            skus,
            null,
            null); // attachments

        // ===== 组装订单 =====
        return new AddBulkOrderCommand(
            nameof(ProductTypeEnum.EndProduct),
            storeId,
            companyId,
            customerOrderNumber,
            customerPONumber,
            null, // orderRef
            customerSerialNumber,
            null, // transportWay
            DateTime.Now.AddDays(7),
            remark,
            [item]);
    }

    /// <summary>
    /// 取冒号后的部分; 无冒号返回 ""
    /// </summary>
    /// <param name="s">原始文本, 形如 "key:value"</param>
    /// <returns>冒号后的值(已 trim); 空返回 ""</returns>
    private static string AfterColon(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            return string.Empty;
        }

        int index = s.IndexOf(':');
        return index < 0 ? string.Empty : s[(index + 1)..].Trim();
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
    /// 文本转 double, 失败返回 0
    /// </summary>
    /// <param name="s">文本</param>
    /// <returns>数值</returns>
    private static double ToDouble(string s)
    {
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? value : 0d;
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
