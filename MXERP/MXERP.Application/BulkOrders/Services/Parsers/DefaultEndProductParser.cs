using MXERP.Application.BulkOrders.Commands;
using MXERP.Application.Common.Commands;
using Snow.Excel;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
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
/// <para>实现 <see cref="IBulkOrderFormatParser"/>: 表头特征为 Lens Type + Customer PO + Inner Order No。</para>
/// </summary>
[ScopedService]
public sealed class DefaultEndProductParser : IBulkOrderFormatParser
{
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

    /// <inheritdoc />
    public ProductTypeEnum ProductType => ProductTypeEnum.EndProduct;

    /// <summary>
    /// 默认格式(成品): Lens Type + Customer PO + Inner Order No
    /// </summary>
    /// <param name="firstSheet">第一个可见工作表快照</param>
    /// <returns>匹配返回 true</returns>
    public bool CanParse(ExcelSheet firstSheet)
    {
        return Contains(firstSheet.Cell(1, 1).GetString().Trim(), "Lens Type")
            && Contains(firstSheet.Cell(1, 11).GetString().Trim(), "Customer PO")
            && Contains(firstSheet.Cell(2, 11).GetString().Trim(), "Inner Order No");
    }

    /// <summary>
    /// 解析: 每个可见 sheet 产出一条明细, 最后合成一条订单
    /// </summary>
    /// <param name="sheets">所有可见工作表快照</param>
    /// <param name="filename">原始文件名(用于错误信息)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>单条订单命令的列表</returns>
    public async Task<List<AddBulkOrderCommand>> ParseAsync(List<ExcelSheet> sheets, string filename, CancellationToken cancellationToken = default)
    {
        List<Diameter> diameters = await _diameterRepository.GetListAsync(cancellationToken: cancellationToken);
        ExcelSheet first = sheets[0];

        // 订单主信息只取第一个可见 sheet
        string customerCode = first.Cell(3, 3).GetString().Trim();
        if (customerCode.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("文件" + filename + "工作表" + first.Name + ":Customer不允许为空!");
        }

        string innerOrderNo = first.Cell(2, 13).GetString().Trim();
        if (innerOrderNo.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("文件" + filename + "工作表" + first.Name + ":Inner Order No不允许为空!");
        }

        Store? store = await _storeRepository.GetByCodeAsync(customerCode, cancellationToken);
        if (store is null)
        {
            throw new UserFriendlyException("门店" + customerCode + "不存在!");
        }

        var items = new List<BulkOrderItemPayload>();
        foreach (ExcelSheet sheet in sheets)
        {
            try
            {
                items.Add(await ParseSheetAsync(sheet, store.CompanyId, diameters, cancellationToken));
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
        string orderRef = first.Cell(3, 13).GetString().Trim();
        string customerPONumber = first.Cell(1, 13).GetString().Trim();
        string remarkCell = first.Cell(8, 3).GetString().Trim();
        string remark = remarkCell.Length == 0 ? first.Cell(8, 2).GetString().Trim() : remarkCell;

        // 交付日期: 日期单元格直接取值, 文本单元格按 ISO / yyyy-MM-dd 解析, 都拿不到就用"今天 + 7 天"
        DateTime? deliveryOn = first.Cell(5, 3).ToDateTime() ?? DateTime.Now.AddDays(7);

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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>明细 payload</returns>
    private async Task<BulkOrderItemPayload> ParseSheetAsync(ExcelSheet sheet, long companyId, List<Diameter> diameters, CancellationToken cancellationToken)
    {
        string salesSpuCode = sheet.Cell(2, 18).GetString().Trim();
        if (salesSpuCode.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("Sales Code不允许为空!");
        }

        string packetInfo = sheet.Cell(4, 12).GetString().Trim();
        string detailRemarkCell = sheet.Cell(7, 3).GetString().Trim();
        string detailRemark = detailRemarkCell.Length == 0 ? sheet.Cell(7, 2).GetString().Trim() : detailRemarkCell;

        SalesSpu? salesSpu = await _salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(nameof(ProductTypeEnum.EndProduct), companyId, salesSpuCode, cancellationToken);
        if (salesSpu is null)
        {
            throw new UserFriendlyException("销售产品" + salesSpuCode + "不存在!");
        }

        var skus = new List<BulkOrderItemSalesSkuPayload>();
        int cylRow = 10;
        int sphColumn = 1;

        for (int c = 2; c <= sheet.LastColumnNumber; c++)
        {
            if (sheet.Cell(cylRow, c).GetString().Trim().Contains("TOTAL", StringComparison.OrdinalIgnoreCase))
            {
                c += 2;
                if (sheet.Cell(cylRow, c).GetString().Trim().Length == 0)
                {
                    break;
                }

                sphColumn = c;
                continue;
            }

            for (int r = 11; r <= sheet.LastRowNumber; r++)
            {
                ExcelCell sphCell = sheet.Cell(r, sphColumn);
                string sphStr = sphCell.GetString().Trim();

                if (sphColumn == 1 && sphStr.Contains("PLANO", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (sphStr.Contains("TOTAL", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                string cylStr = sheet.Cell(cylRow, c).GetString().Trim();
                double qty = sheet.Cell(r, c).ToDouble();

                if (qty != Math.Truncate(qty))
                {
                    throw new UserFriendlyException("SPH:" + sphStr + ",CYL:" + cylStr + "数量只能是整数!");
                }

                // SPH / CYL 以"度"为单位 ×100 存整数; PLANO 视为 0
                int sph = sphStr.Contains("PLANO", StringComparison.OrdinalIgnoreCase) ? 0 : RoundHundredths(sphCell.ToDouble());
                int cyl = RoundHundredths(sheet.Cell(cylRow, c).ToDouble());

                if (qty <= 0)
                {
                    continue;
                }

                // 关键属性: SPH / CYL
                SpecAttributesPayload skuAttrs = new SpecAttributesPayload
                {
                    Sph = sph,
                    Cyl = cyl,
                };

                // 填充色 → 镜片尺寸 → 非关键属性 Size
                string? colorHex = sheet.Cell(r, c).Style.BackgroundColor;
                Diameter? diameter = diameters.FirstOrDefault(x => string.Equals(x.Color, colorHex, StringComparison.Ordinal));

                var otherAttrs = new SortedDictionary<string, object?>(StringComparer.Ordinal);
                otherAttrs["Size"] = diameter?.Size;

                string signature = SalesSku.CalculateSignature(salesSpu.Code, skuAttrs.ToValueObject());
                SalesSku? salesSku = await _salesSkuRepository.GetByAttributesSignatureAsync(signature, cancellationToken);
                if (salesSku is null)
                {
                    throw new UserFriendlyException("销售Sku " + SkuAttributeUtils.ToText(skuAttrs.ToValueObject()) + "不存在");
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
    /// 度数 ×100 后取整(等价 Java Math.round: floor(x + 0.5))
    /// </summary>
    /// <param name="value">度数</param>
    /// <returns>整数度数</returns>
    private static int RoundHundredths(double value)
    {
        return (int)Math.Floor((value * 100d) + 0.5d);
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
