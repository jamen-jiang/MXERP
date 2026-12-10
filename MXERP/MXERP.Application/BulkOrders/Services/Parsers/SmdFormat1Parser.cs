using MXERP.Application.BulkOrders.Commands;
using MXERP.Application.Common.Commands;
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

namespace MXERP.Application.BulkOrders.Services.Parsers;

/// <summary>
/// SMD 格式 1 解析器(成品)。
/// <para>特征: 第 1 行含"訂單號", 第 2 行含"鏡種", 第 3 行含"訂單日期"。每个可见 sheet 生成一条独立订单。SPH/CYL 已是整数, 不再 ×100。镜片尺寸取默认直径。</para>
/// <para>实现 <see cref="IBulkOrderFormatParser"/>: 表头特征为 訂單號 + 鏡種 + 訂單日期。</para>
/// </summary>
[ScopedService]
public sealed class SmdFormat1Parser : IBulkOrderFormatParser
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

    /// <inheritdoc />
    public ProductTypeEnum ProductType => ProductTypeEnum.EndProduct;

    /// <summary>
    /// SMD 格式 1: 訂單號 + 鏡種 + 訂單日期
    /// </summary>
    /// <param name="firstSheet">第一个可见工作表快照</param>
    /// <returns>匹配返回 true</returns>
    public bool CanParse(ExcelSheet firstSheet)
    {
        return Contains(firstSheet.Cell(1, 1).GetString().Trim(), "訂單號")
            && Contains(firstSheet.Cell(2, 1).GetString().Trim(), "鏡種")
            && Contains(firstSheet.Cell(3, 1).GetString().Trim(), "訂單日期");
    }

    /// <summary>
    /// 解析: 每个可见 sheet 生成一条独立订单
    /// </summary>
    /// <param name="sheets">所有可见工作表快照</param>
    /// <param name="filename">原始文件名(用于错误信息)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订单命令列表</returns>
    public async Task<List<AddBulkOrderCommand>> ParseAsync(List<ExcelSheet> sheets, string filename, CancellationToken cancellationToken = default)
    {
        List<Diameter> diameters = await _diameterRepository.GetListAsync(cancellationToken: cancellationToken);
        Diameter? defaultDiameter = diameters.FirstOrDefault(x => x.IsDefault);

        var orders = new List<AddBulkOrderCommand>();
        foreach (ExcelSheet sheet in sheets)
        {
            try
            {
                orders.Add(await ParseSheetAsync(sheet, defaultDiameter, cancellationToken));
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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订单命令</returns>
    private async Task<AddBulkOrderCommand> ParseSheetAsync(ExcelSheet sheet, Diameter? defaultDiameter, CancellationToken cancellationToken)
    {
        // ===== 表头信息(key:value 格式) =====
        string customerCode = AfterColon(sheet.Cell(5, 1).GetString().Trim());
        if (customerCode.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("客戶代碼不允许为空!");
        }

        string customerOrderNumber = AfterColon(sheet.Cell(4, 1).GetString().Trim());
        string customerPONumber = AfterColon(sheet.Cell(1, 1).GetString().Trim());
        string customerSerialNumber = AfterColon(sheet.Cell(6, 1).GetString().Trim());

        // ===== SPU 编码: unicode 优先级高于 cell(2,1) =====
        string unicode = sheet.Cell(9, 1).GetString().Trim();
        string spuCell = AfterColon(sheet.Cell(2, 1).GetString().Trim());
        string salesSpuCode;
        string? customerSpuCode = null;
        if (!unicode.IsNullOrWhiteSpace())
        {
            salesSpuCode = AfterColon(unicode);
            customerSpuCode = spuCell;
        }
        else
        {
            salesSpuCode = spuCell;
        }

        string remark = sheet.Cell(8, 1).GetString().Trim();

        // ===== 客户 → store =====
        Store? store = await _storeRepository.GetByCodeAsync(customerCode, cancellationToken);
        if (store is null)
        {
            throw new UserFriendlyException("门店" + customerCode + "不存在!");
        }

        long storeId = store.Id;
        long companyId = store.CompanyId;

        // ===== SPU 解析 =====
        SalesSpu? salesSpu = await _salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(nameof(ProductTypeEnum.EndProduct), companyId, salesSpuCode, cancellationToken);
        if (salesSpu is null)
        {
            throw new UserFriendlyException("销售产品" + salesSpuCode + "不存在!");
        }

        CustomerSpu? customerSpu = null;
        if (!customerSpuCode.IsNullOrWhiteSpace())
        {
            customerSpu = await _customerSpuRepository.GetByProductTypeAndCodeAsync(nameof(ProductTypeEnum.EndProduct), customerSpuCode, cancellationToken);
        }

        // ===== 遍历交叉表 =====
        var skus = new List<BulkOrderItemSalesSkuPayload>();
        int cylRow = 10;
        int sphColumn = 1;

        for (int c = 2; c <= sheet.LastColumnNumber; c++)
        {
            // 每列只取一次表头格, 供"合計"判断与 CYL 取值复用
            ExcelCell cylCell = sheet.Cell(cylRow, c);
            string cylStr = cylCell.GetString().Trim();

            // 列方向碰到"合計"结束
            if (cylStr.Contains("合計", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            for (int r = 11; r <= sheet.LastRowNumber; r++)
            {
                // 每行只取一次 SPH 格, 供"合計"判断与 SPH 取值复用
                ExcelCell sphCell = sheet.Cell(r, sphColumn);
                string sphStr = sphCell.GetString().Trim();

                // 行方向碰到"合計"结束
                if (sphStr.Contains("合計", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                double qty = sheet.Cell(r, c).ToDouble();

                if (qty != Math.Truncate(qty))
                {
                    throw new UserFriendlyException("SPH:" + sphStr + ",CYL:" + cylStr + "数量只能是整数!");
                }

                // SMD 格式 SPH/CYL 已是整数(单位: 度 ×100)
                int sph = sphCell.ToInt();
                int cyl = cylCell.ToInt();

                if (qty <= 0)
                {
                    continue;
                }

                SpecAttributesPayload skuAttrs = new SpecAttributesPayload
                {
                    Sph = sph,
                    Cyl = cyl,
                };

                var otherAttrs = new SortedDictionary<string, object?>(StringComparer.Ordinal);
                otherAttrs["Size"] = defaultDiameter?.Size;

                // salesSkuId = 通过签名查
                string signature = SalesSku.CalculateSignature(salesSpu.Code, skuAttrs.ToValueObject());
                SalesSku? salesSku = await _salesSkuRepository.GetByAttributesSignatureAsync(signature, cancellationToken);
                if (salesSku is null)
                {
                    throw new UserFriendlyException("销售Sku " + SkuAttributeUtils.ToText(skuAttrs.ToValueObject()) + "不存在");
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
        if (s.IsNullOrWhiteSpace())
        {
            return string.Empty;
        }

        int index = s.IndexOf(':');
        return index < 0 ? string.Empty : s[(index + 1)..].Trim();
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
}
