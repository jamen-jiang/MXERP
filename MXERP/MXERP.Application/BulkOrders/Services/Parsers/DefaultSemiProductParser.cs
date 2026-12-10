using MXERP.Application.BulkOrders.Commands;
using MXERP.Application.Common.Commands;
using Snow.Excel;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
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
/// <para>实现 <see cref="IBulkOrderFormatParser"/>: 表头特征为 Customer + Order # + Order ref。</para>
/// </summary>
[ScopedService]
public sealed class DefaultSemiProductParser : IBulkOrderFormatParser
{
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

    /// <inheritdoc />
    public ProductTypeEnum ProductType => ProductTypeEnum.SemiProduct;

    /// <summary>
    /// 默认格式(半成品): Customer + Order # + Order ref
    /// </summary>
    /// <param name="firstSheet">第一个可见工作表快照</param>
    /// <returns>匹配返回 true</returns>
    public bool CanParse(ExcelSheet firstSheet)
    {
        return Contains(firstSheet.Cell(1, 1).GetString().Trim(), "Customer")
            && Contains(firstSheet.Cell(2, 1).GetString().Trim(), "Order #")
            && Contains(firstSheet.Cell(3, 1).GetString().Trim(), "Order ref");
    }

    /// <summary>
    /// 解析: 只处理第一个可见 sheet
    /// </summary>
    /// <param name="sheets">所有可见工作表快照</param>
    /// <param name="filename">原始文件名(用于错误信息)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>单条订单命令的列表</returns>
    public async Task<List<AddBulkOrderCommand>> ParseAsync(List<ExcelSheet> sheets, string filename, CancellationToken cancellationToken = default)
    {
        ExcelSheet sheet = sheets[0];
        try
        {
            return [await ParseSheetAsync(sheet, cancellationToken)];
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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订单命令</returns>
    private async Task<AddBulkOrderCommand> ParseSheetAsync(ExcelSheet sheet, CancellationToken cancellationToken)
    {
        string remark = sheet.Cell(7, 2).GetString().Trim();

        // ===== 逐行扫描范围行 =====
        var rangeItems = new List<RangeItem>();
        for (int r = 10; r <= sheet.LastRowNumber; r++)
        {
            // cell(r,1) 含 "total" → 结束扫描
            if (sheet.Cell(r, 1).GetString().Trim().Contains("total", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            string salesSpuCode = sheet.Cell(r, 3).GetString().Trim();
            if (salesSpuCode.IsNullOrWhiteSpace())
            {
                continue;
            }

            int rlQty = sheet.Cell(r, 12).ToInt();
            int rQty = sheet.Cell(r, 13).ToInt();
            int lQty = sheet.Cell(r, 14).ToInt();
            if (rlQty <= 0 && rQty <= 0 && lQty <= 0)
            {
                continue;
            }

            rangeItems.Add(new RangeItem(
                salesSpuCode,
                sheet.Cell(r, 5).GetString().Trim(), // customerOrderCode
                sheet.Cell(r, 7).GetString().Trim(), // packetInfo
                sheet.Cell(r, 9).ToInt(), // diameter
                sheet.Cell(r, 10).ToInt(), // base
                sheet.Cell(r, 11).ToInt(), // add
                rlQty,
                rQty,
                lQty,
                r));
        }

        // ===== 表头信息 =====
        string customerCode = sheet.Cell(1, 2).GetString().Trim();
        if (customerCode.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("Customer不允许为空!");
        }

        string innerOrderNumber = sheet.Cell(2, 2).GetString().Trim();
        if (innerOrderNumber.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("Order #不允许为空!");
        }

        // ===== 客户 → store =====
        Store? store = await _storeRepository.GetByCodeAsync(customerCode, cancellationToken);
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
            SalesSpu? salesSpu = await _salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(nameof(ProductTypeEnum.SemiProduct), companyId, salesSpuCode, cancellationToken);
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
                    skus.Add(await BuildSkuAsync(salesSpu.Code, item, nameof(EyeTypeEnum.RL), item.RlQty, cancellationToken));
                }

                if (item.RQty > 0)
                {
                    skus.Add(await BuildSkuAsync(salesSpu.Code, item, nameof(EyeTypeEnum.R), item.RQty, cancellationToken));
                }

                if (item.LQty > 0)
                {
                    skus.Add(await BuildSkuAsync(salesSpu.Code, item, nameof(EyeTypeEnum.L), item.LQty, cancellationToken));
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
        string customerPONumber = sheet.Cell(4, 2).GetString().Trim();
        string orderRef = sheet.Cell(3, 2).GetString().Trim();

        DateTime? deliveryOn = sheet.Cell(6, 2).ToDateTime() ?? DateTime.Now.AddDays(7);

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
    /// <param name="salesSpuCode">销售产品代码</param>
    /// <param name="item">范围行</param>
    /// <param name="eyeType">眼睛类型编码</param>
    /// <param name="qty">数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU 载荷</returns>
    private async Task<BulkOrderItemSalesSkuPayload> BuildSkuAsync(string salesSpuCode, RangeItem item, string eyeType, int qty, CancellationToken cancellationToken)
    {
        SpecAttributesPayload skuAttrs = new SpecAttributesPayload
        {
            Diameter = item.Diameter,
            Base = item.Base,
            Add = item.Add,
            EyeType = eyeType,
        };

        var otherAttrs = new SortedDictionary<string, object?>(StringComparer.Ordinal);
        otherAttrs["CustomerOrderCode"] = item.CustomerOrderCode;

        string signature = SalesSku.CalculateSignature(salesSpuCode, skuAttrs.ToValueObject());
        SalesSku? salesSku = await _salesSkuRepository.GetByAttributesSignatureAsync(signature, cancellationToken);
        if (salesSku is null)
        {
            throw new UserFriendlyException("销售Sku " + SkuAttributeUtils.ToText(skuAttrs.ToValueObject()) + "不存在");
        }

        return new BulkOrderItemSalesSkuPayload(salesSku.Id, skuAttrs, otherAttrs, qty);
    }

    /// <summary>
    /// 忽略大小写包含
    /// </summary>
    /// <param name="source">源文本</param>
    /// <param name="target">目标文本</param>
    /// <returns>包含返回 true</returns>
    private static bool Contains(string source, string target)
    {
        return source.Contains(target, StringComparison.OrdinalIgnoreCase);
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
