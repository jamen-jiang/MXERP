using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using MXERP.Application.Common.Integration.Jpdb;
using MXERP.Application.RetailOrders.Commands;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.SalesSpuOtherAssignItems;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Stores;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Application.Dtos;
using Snow.Exceptions;

namespace MXERP.Application.RetailOrders.Services;

/// <summary>
/// 散镜订单应用服务(对应 Java 的 RetailOrderService): Excel 导入 + 外部系统下单
/// <para>与 Java 一致: AS500 客户要用 IJpdbClient 回查 AS501 原始单, 取原始单的 StoreNo 换门店。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class RetailOrderService
{
    /// <summary>
    /// 成品产品类型代码
    /// </summary>
    private const string EndProduct = nameof(ProductTypeEnum.EndProduct);

    /// <summary>
    /// AS501 客户代码: 需要回调 JPDB 换门店
    /// </summary>
    private const string As501CustomerCode = "AS500";

    /// <summary>
    /// PH 匹配: RH=xx LH=xx
    /// </summary>
    private static readonly Regex PhPattern1 = new(@"RH=([\d.]+)\s*LH=([\d.]+)", RegexOptions.Compiled);

    /// <summary>
    /// PH 匹配: H=xx/xx
    /// </summary>
    private static readonly Regex PhPattern2 = new(@"H=([\d.]+)/([\d.]+)", RegexOptions.Compiled);

    /// <summary>
    /// PH 匹配: H=xx
    /// </summary>
    private static readonly Regex PhPattern3 = new(@"H=([\d.]+)", RegexOptions.Compiled);

    /// <summary>
    /// PD 匹配: PD=xx/xx
    /// </summary>
    private static readonly Regex PdPattern1 = new(@"PD=([\d.]+)/([\d.]+)", RegexOptions.Compiled);

    /// <summary>
    /// PD 匹配: PD=xx
    /// </summary>
    private static readonly Regex PdPattern2 = new(@"PD=([\d.]+)", RegexOptions.Compiled);

    /// <summary>
    /// 右眼直径匹配
    /// </summary>
    private static readonly Regex DiameterRPattern = new(@"[（(]R⊕(.*?)[）)]", RegexOptions.Compiled);

    /// <summary>
    /// 左眼直径匹配
    /// </summary>
    private static readonly Regex DiameterLPattern = new(@"[（(]L⊕(.*?)[）)]", RegexOptions.Compiled);

    /// <summary>
    /// PO 号方括号内容匹配
    /// </summary>
    private static readonly Regex PoNumberPattern = new(@"\[(.*?)\]", RegexOptions.Compiled);

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;
    private readonly IStoreRepository _storeRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ICustomerSpuRepository _customerSpuRepository;
    private readonly ISalesSpuOtherAssignItemRepository _salesSpuOtherAssignItemRepository;
    private readonly IJpdbClient _jpdbClient;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写访问器</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    /// <param name="salesSpuOtherAssignItemRepository">销售产品其他分配项仓储</param>
    /// <param name="jpdbClient">JPDB(AS501) 客户端</param>
    public RetailOrderService(
        ICommandBus commandBus,
        IExcelAccessor excelAccessor,
        IStoreRepository storeRepository,
        ISalesSpuRepository salesSpuRepository,
        ICustomerSpuRepository customerSpuRepository,
        ISalesSpuOtherAssignItemRepository salesSpuOtherAssignItemRepository,
        IJpdbClient jpdbClient)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
        _storeRepository = storeRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
        _salesSpuOtherAssignItemRepository = salesSpuOtherAssignItemRepository;
        _jpdbClient = jpdbClient;
    }

    /// <summary>
    /// 导入散镜订单: 支持 SMD(SEQUENCE_NUM/ORDER_NO 表头) 与 YJJDK(流水號/傳出區 表头) 两种格式
    /// <para>与 Java 一致: 逐行执行, 成功与失败都记进汇总消息, 最后以提示型异常带回前端。</para>
    /// </summary>
    /// <param name="fileName">上传文件名(只用于消息)</param>
    /// <param name="stream">Excel 内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<List<OperationResultDto>> ImportAsync(string? fileName, Stream? stream, CancellationToken cancellationToken = default)
    {
        if (stream is null)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        List<Dictionary<string, object?>> rows;
        try
        {
            rows = _excelAccessor.ReadRawExcel(stream);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException("文件读取失败: " + fileName);
        }

        if (rows.Count == 0)
        {
            throw new UserFriendlyException("不支持此文件导入!");
        }

        bool isSmd = HasColumn(rows[0], "SEQUENCE_NUM") && HasColumn(rows[0], "ORDER_NO");
        bool isYjjdk = HasColumn(rows[0], "流水號") && HasColumn(rows[0], "傳出區");
        if (!isSmd && !isYjjdk)
        {
            throw new UserFriendlyException("不支持此文件导入!");
        }

        List<OperationResultDto> results = [];
        int rowNumber = 1;
        foreach (Dictionary<string, object?> row in rows)
        {
            rowNumber++;
            try
            {
                if (isSmd)
                {
                    await ImportSmdRowAsync(row, cancellationToken);
                }
                else
                {
                    await ImportYjjdkRowAsync(row, cancellationToken);
                }

                results.Add(OperationResultDto.Success("文件 " + fileName + " 第" + rowNumber + "行:导入成功!"));
            }
            catch (Exception exception)
            {
                results.Add(OperationResultDto.Failure("文件 " + fileName + " 第" + rowNumber + "行:" + exception.Message));
            }
        }

        return results;
    }

    /// <summary>
    /// 添加外部散镜订单(对应 Java addExternalRetailOrder)
    /// </summary>
    /// <param name="request">外部散镜订单请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>散镜订单号</returns>
    public async Task<string> AddExternalRetailOrderAsync(ExternalRetailOrderRequest request, CancellationToken cancellationToken = default)
    {
        string customerCode = string.IsNullOrWhiteSpace(request.CUSTOMER_CODE)
            ? GetCustomerCode(request.ORDER_NO, request.SEQUENCE_NUM)
            : request.CUSTOMER_CODE;
        string customerOrderNumber = GetCustomerOrderNumber(request.ORDER_NO);
        string customerPONumber = GetCustomerPONumber(request.SEQUENCE_NUM);
        double?[]? pds = ParsePD(request.PD);
        pds ??= GetPDs(request.REMARK ?? string.Empty);
        double?[] phs = GetPHs(request.REMARK ?? string.Empty);

        Store store = await RequireStoreAsync(customerCode, customerOrderNumber, cancellationToken);
        ItemIds idsR = await ResolveItemIdsAsync(
            store.CompanyId,
            string.IsNullOrWhiteSpace(request.RLENS_TYPE) ? request.LLENS_TYPE : request.RLENS_TYPE,
            request.COATING,
            request.RHKO_UNICODE,
            cancellationToken);
        ItemIds idsL = await ResolveItemIdsAsync(
            store.CompanyId,
            string.IsNullOrWhiteSpace(request.LLENS_TYPE) ? request.RLENS_TYPE : request.LLENS_TYPE,
            request.COATING,
            request.LHKO_UNICODE,
            cancellationToken);

        AddRetailOrderCommand command = new(
            store.Id,
            store.CompanyId,
            request.OUTAREA,
            null,
            request.HK_NUMBER,
            customerOrderNumber,
            customerPONumber,
            request.BarCode,
            request.OUT_GOOD,
            request.OUT_GOODTIME,
            request.LENS_MATERIAL,
            idsR.SalesSpuId,
            idsR.CustomerSpuId,
            idsR.SpuId,
            idsR.WarehouseId,
            request.RSPH,
            request.RCYL,
            request.RADDS,
            request.RLENS_SIZE,
            request.RAXIS,
            pds[0],
            phs[0],
            request.RBASE,
            request.RCP,
            request.RKNIFE_SIDER,
            request.RDECENTER,
            request.RPRISM,
            request.RQTY,
            idsL.SalesSpuId,
            idsL.CustomerSpuId,
            idsL.SpuId,
            idsL.WarehouseId,
            request.LSPH,
            request.LCYL,
            request.LADDS,
            request.LLENS_SIZE,
            request.LAXIS,
            pds[1],
            phs[1],
            request.LBASE,
            request.LCP,
            request.LKNIFE_SIDER,
            request.LDECENTER,
            request.LPRISM,
            request.LQTY,
            request.COATING,
            null,
            request.MIR,
            request.TINT_CODE,
            request.TINT_CONTENT,
            request.UV,
            request.HARD,
            ToPolishFlag(request.POLISH),
            request.AURO,
            request.EDGE,
            request.SUPER,
            request.SPECIAL,
            request.SPECIAL_CODE,
            null,
            request.FRAME_CODE,
            request.REMARK);

        return await _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// 添加 YJJDK 外部散镜订单(对应 Java addYjjdkExternalRetailOrder)
    /// </summary>
    /// <param name="request">YJJDK 散镜订单请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>散镜订单号</returns>
    public async Task<string> AddYjjdkExternalRetailOrderAsync(RetailOrderYjjdkFormat request, CancellationToken cancellationToken = default)
    {
        string customerCode = request.客戶代號;
        string customerOrderNumber = GetCustomerOrderNumber(request.客戶單號);
        string remark = request.特別注明 ?? string.Empty;
        string? customerPONumber = GetPONumber(remark);
        double?[] pds = GetPDs(remark);
        double?[] phs = GetPHs(remark);
        int?[] diameters = GetDiameters(remark);

        Store store = await RequireStoreAsync(customerCode, customerOrderNumber, cancellationToken);
        ItemIds idsR = await ResolveItemIdsAsync(
            store.CompanyId,
            string.IsNullOrWhiteSpace(request.鏡種類R) ? request.鏡種類L : request.鏡種類R,
            request.焗色,
            request.客人鏡種R,
            cancellationToken);
        ItemIds idsL = await ResolveItemIdsAsync(
            store.CompanyId,
            string.IsNullOrWhiteSpace(request.鏡種類L) ? request.鏡種類R : request.鏡種類L,
            request.焗色,
            request.客人鏡種L,
            cancellationToken);

        AddRetailOrderCommand command = new(
            store.Id,
            store.CompanyId,
            request.傳出區,
            request.流水號,
            request.流水號HK,
            customerOrderNumber,
            customerPONumber,
            request.跟單條碼,
            ToIntegerOrNull(request.擬出貨) ?? 0,
            request.擬出時段,
            request.玻璃膠片,
            idsR.SalesSpuId,
            idsR.CustomerSpuId,
            idsR.SpuId,
            idsR.WarehouseId,
            request.SPHR ?? 0,
            request.CYLR ?? 0,
            request.ADDR,
            diameters[0],
            request.AXISR,
            pds[0],
            phs[0],
            request.面灣R,
            ToDoubleOrNull(request.中心R),
            ToBooleanOrNull(request.刀邊R),
            request.移中心R,
            request.稜鏡度R,
            request.片數R ?? 0,
            idsL.SalesSpuId,
            idsL.CustomerSpuId,
            idsL.SpuId,
            idsL.WarehouseId,
            request.SPHL ?? 0,
            request.CYLL ?? 0,
            request.ADDL,
            diameters[1],
            request.AXISL,
            pds[1],
            phs[1],
            request.面灣L,
            ToDoubleOrNull(request.中心L),
            ToBooleanOrNull(request.刀邊L),
            request.移中心L,
            request.稜鏡度L,
            request.片數L ?? 0,
            request.焗色,
            request.茶色,
            request.水銀,
            request.染色代號,
            request.染色名稱,
            request.UV,
            request.加硬,
            request.拋光,
            request.彩邊,
            request.車邊代號,
            request.開坑代號,
            request.批花代號,
            request.批花代號,
            null,
            request.FRAME_CODE,
            request.特別注明);

        return await _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// SMD 格式单行导入
    /// </summary>
    /// <param name="row">行数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task ImportSmdRowAsync(IReadOnlyDictionary<string, object?> row, CancellationToken cancellationToken)
    {
        string orderNumber = Requirement(row, "ORDER_NO");
        string sequenceNumber = Requirement(row, "SEQUENCE_NUM");
        string customerCode = GetCustomerCode(orderNumber, sequenceNumber);
        string customerOrderNumber = GetCustomerOrderNumber(orderNumber);
        string customerPONumber = GetCustomerPONumber(sequenceNumber);
        double?[]? pds = ParsePD(ToText(row, "PD"));

        Store store = await RequireStoreAsync(customerCode, customerOrderNumber, cancellationToken);
        ItemIds idsR = await ResolveItemIdsAsync(
            store.CompanyId,
            ToText(row, "RLENS_TYPE"),
            ToText(row, "COATING"),
            ToText(row, "RHKO_UNICODE"),
            cancellationToken);
        ItemIds idsL = await ResolveItemIdsAsync(
            store.CompanyId,
            ToText(row, "LLENS_TYPE"),
            ToText(row, "COATING"),
            ToText(row, "LHKO_UNICODE"),
            cancellationToken);

        AddRetailOrderCommand command = new(
            store.Id,
            store.CompanyId,
            null,
            null,
            null,
            customerOrderNumber,
            customerPONumber,
            ToText(row, "BarCode"),
            ToIntegerOrNull(ToText(row, "OUT_GOOD")) ?? 0,
            ToText(row, "OUT_GOODTIME"),
            ToText(row, "LENS_MATERIAL"),
            idsR.SalesSpuId,
            idsR.CustomerSpuId,
            idsR.SpuId,
            idsR.WarehouseId,
            ToIntegerOrNull(ToText(row, "RSPH")) ?? 0,
            ToIntegerOrNull(ToText(row, "RCYL")) ?? 0,
            ToIntegerOrNull(ToText(row, "RADDS")),
            ToIntegerOrNull(ToText(row, "RLENS_SIZE")),
            ToIntegerOrNull(ToText(row, "RAXIS")),
            pds?[0],
            null,
            ToText(row, "RBASE"),
            ToDoubleOrNull(ToText(row, "RCP")),
            ToBooleanOrNull(row, "RKNIFE_SIDER"),
            ToText(row, "RDECENTER"),
            ToText(row, "RPRISM"),
            ToIntegerOrNull(ToText(row, "RQTY")) ?? 0,
            idsL.SalesSpuId,
            idsL.CustomerSpuId,
            idsL.SpuId,
            idsL.WarehouseId,
            ToIntegerOrNull(ToText(row, "LSPH")) ?? 0,
            ToIntegerOrNull(ToText(row, "LCYL")) ?? 0,
            ToIntegerOrNull(ToText(row, "LADDS")),
            ToIntegerOrNull(ToText(row, "LLENS_SIZE")),
            ToIntegerOrNull(ToText(row, "LAXIS")),
            pds is null || pds.Length <= 1 ? null : pds[1],
            null,
            ToText(row, "LBASE"),
            ToDoubleOrNull(ToText(row, "LCP")),
            ToBooleanOrNull(row, "LKNIFE_SIDER"),
            ToText(row, "LDECENTER"),
            ToText(row, "LPRISM"),
            ToIntegerOrNull(ToText(row, "LQTY")) ?? 0,
            ToText(row, "COATING"),
            null,
            ToText(row, "MIR"),
            ToText(row, "TINT_CODE"),
            ToText(row, "TINT_CONTENT"),
            ToBooleanOrNull(row, "UV"),
            ToBooleanOrNull(row, "HARD"),
            ToBooleanOrNull(row, "POLISH"),
            ToText(row, "AURO"),
            ToText(row, "EDGE"),
            ToText(row, "SUPER"),
            ToText(row, "SPECIAL"),
            ToText(row, "SPECIAL_CODE"),
            null,
            ToText(row, "FRAME_CODE"),
            ToText(row, "REMARK"));

        await _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// YJJDK 格式单行导入
    /// </summary>
    /// <param name="row">行数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task ImportYjjdkRowAsync(IReadOnlyDictionary<string, object?> row, CancellationToken cancellationToken)
    {
        string customerCode = Requirement(row, "客戶代號");
        string customerOrderNumber = GetCustomerOrderNumber(Requirement(row, "客戶單號"));
        string customerPONumber = GetCustomerPONumber(Requirement(row, "客戶單號"));
        double?[]? pds = ParsePD(ToText(row, "PD"));

        Store store = await RequireStoreAsync(customerCode, customerOrderNumber, cancellationToken);
        ItemIds idsR = await ResolveItemIdsAsync(
            store.CompanyId,
            ToText(row, "鏡種類R"),
            ToText(row, "焗色"),
            null,
            cancellationToken);
        ItemIds idsL = await ResolveItemIdsAsync(
            store.CompanyId,
            ToText(row, "鏡種類L"),
            ToText(row, "焗色"),
            null,
            cancellationToken);

        AddRetailOrderCommand command = new(
            store.Id,
            store.CompanyId,
            ToText(row, "傳出區"),
            ToText(row, "流水號"),
            ToText(row, "流水號HK"),
            customerOrderNumber,
            customerPONumber,
            ToText(row, "跟單條碼"),
            ToIntegerOrNull(ToText(row, "擬出貨")) ?? 0,
            ToText(row, "擬出時段"),
            ToText(row, "玻璃膠片"),
            idsR.SalesSpuId,
            idsR.CustomerSpuId,
            idsR.SpuId,
            idsR.WarehouseId,
            ToIntegerOrNull(ToText(row, "SPHR")) ?? 0,
            ToIntegerOrNull(ToText(row, "CYLR")) ?? 0,
            ToIntegerOrNull(ToText(row, "ADDR")),
            null,
            ToIntegerOrNull(ToText(row, "AXISR")),
            pds?[0],
            null,
            ToText(row, "面灣R"),
            ToDoubleOrNull(ToText(row, "中心R")),
            ToBooleanOrNull(row, "刀邊R"),
            ToText(row, "移中心R"),
            ToText(row, "稜鏡度R"),
            ToIntegerOrNull(ToText(row, "片數R")) ?? 0,
            idsL.SalesSpuId,
            idsL.CustomerSpuId,
            idsL.SpuId,
            idsL.WarehouseId,
            ToIntegerOrNull(ToText(row, "SPHL")) ?? 0,
            ToIntegerOrNull(ToText(row, "CYLL")) ?? 0,
            ToIntegerOrNull(ToText(row, "ADDL")),
            null,
            ToIntegerOrNull(ToText(row, "AXISL")),
            pds is null || pds.Length <= 1 ? null : pds[1],
            null,
            ToText(row, "面灣L"),
            ToDoubleOrNull(ToText(row, "中心L")),
            ToBooleanOrNull(row, "刀邊L"),
            ToText(row, "移中心L"),
            ToText(row, "稜鏡度L"),
            ToIntegerOrNull(ToText(row, "片數L")) ?? 0,
            ToText(row, "焗色"),
            ToText(row, "茶色"),
            ToText(row, "水銀"),
            ToText(row, "染色代號"),
            ToText(row, "染色名稱"),
            ToBooleanOrNull(row, "UV"),
            ToBooleanOrNull(row, "加硬"),
            ToBooleanOrNull(row, "拋光"),
            ToText(row, "彩邊"),
            ToText(row, "車邊代號"),
            ToText(row, "開坑代號"),
            ToText(row, "批花代號"),
            ToText(row, "批花代號"),
            null,
            ToText(row, "FRAME_CODE"),
            ToText(row, "特別注明"));

        await _commandBus.SendAsync(command, cancellationToken);
    }

    /// <summary>
    /// 按客户代码取门店; AS500 需要回调 JPDB 换门店, .NET 无该客户端, 按取不到数据处理
    /// </summary>
    /// <param name="customerCode">客户代码</param>
    /// <param name="customerOrderNumber">客户单号(AS500 回调 JPDB 时使用)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>门店</returns>
    private async Task<Store> RequireStoreAsync(
        string? customerCode,
        string? customerOrderNumber,
        CancellationToken cancellationToken)
    {
        string storeCode = customerCode ?? string.Empty;
        if (string.Equals(storeCode, As501CustomerCode, StringComparison.OrdinalIgnoreCase))
        {
            ApiDto<As501OrderResult>? response = await _jpdbClient.GetAs501OrderAsync(customerOrderNumber ?? string.Empty, cancellationToken);
            As501OrderResult? as501Order = response?.Data;
            if (as501Order is null)
            {
                throw new UserFriendlyException("原始单数据为空!");
            }

            storeCode = as501Order.StoreNo ?? string.Empty;
        }

        Store? store = await _storeRepository.GetByCodeAsync(storeCode, cancellationToken);
        if (store is null)
        {
            throw new UserFriendlyException("门店" + storeCode + "不存在!");
        }

        return store;
    }

    /// <summary>
    /// 按销售产品代码/客人产品代码解析订单项需要的 4 个 Id
    /// </summary>
    /// <param name="companyId">公司Id</param>
    /// <param name="salesSpuCode">销售产品代码</param>
    /// <param name="coating">焗色(可空)</param>
    /// <param name="customerSpuCode">客人产品代码(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订单项 Id 组</returns>
    private async Task<ItemIds> ResolveItemIdsAsync(
        long companyId,
        string? salesSpuCode,
        string? coating,
        string? customerSpuCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(salesSpuCode))
        {
            throw new UserFriendlyException("镜种不允许为空!");
        }

        SalesSpu? salesSpu = await _salesSpuRepository.GetByProductTypeAndCompanyIdAndCodeAsync(EndProduct, companyId, salesSpuCode, cancellationToken);
        if (salesSpu is null)
        {
            throw new UserFriendlyException("销售产品" + salesSpuCode + "不存在!");
        }

        long spuId;
        long warehouseId;
        SalesSpuOtherAssignItem? otherAssignItem = null;
        if (!string.IsNullOrWhiteSpace(coating))
        {
            otherAssignItem = await _salesSpuOtherAssignItemRepository.GetBySalesSpuIdAndCoatingAsync(salesSpu.Id, coating, cancellationToken);
        }

        if (otherAssignItem is null)
        {
            SalesSpuAssignItem assignItem = salesSpu.GetDefaultAssignItem();
            spuId = assignItem.SpuId;
            warehouseId = assignItem.WarehouseId;
        }
        else
        {
            spuId = otherAssignItem.SpuId;
            warehouseId = otherAssignItem.WarehouseId;
        }

        long? customerSpuId = null;
        if (!string.IsNullOrWhiteSpace(customerSpuCode))
        {
            CustomerSpu? customerSpu = await _customerSpuRepository.GetByProductTypeAndCodeAsync(EndProduct, customerSpuCode, cancellationToken);
            if (customerSpu is null)
            {
                throw new UserFriendlyException("客人产品" + customerSpuCode + "不存在!");
            }

            customerSpuId = customerSpu.Id;
        }

        return new ItemIds(salesSpu.Id, customerSpuId, spuId, warehouseId);
    }

    /// <summary>
    /// 订单项 4 个 Id 的包装
    /// </summary>
    /// <param name="SalesSpuId">销售产品Id</param>
    /// <param name="CustomerSpuId">客人产品Id(可空)</param>
    /// <param name="SpuId">产品Id</param>
    /// <param name="WarehouseId">仓库Id</param>
    private sealed record ItemIds(long SalesSpuId, long? CustomerSpuId, long SpuId, long WarehouseId);

    /// <summary>
    /// 从订单号 + PO 号推断客户代码
    /// </summary>
    /// <param name="customerOrderNumber">客户订单号</param>
    /// <param name="customerPONumber">客户PO号</param>
    /// <returns>客户代码</returns>
    private static string GetCustomerCode(string? customerOrderNumber, string? customerPONumber)
    {
        string orderNumber = customerOrderNumber ?? string.Empty;
        string poNumber = customerPONumber ?? string.Empty;
        if (orderNumber.Length < 5)
        {
            throw new UserFriendlyException("客户单号格式不正确!");
        }

        string customerCode = orderNumber[..5];
        bool webOrder = ContainsIgnoreCase(poNumber, "CNXSSD")
            || ContainsIgnoreCase(poNumber, "GCXSSD")
            || ContainsIgnoreCase(orderNumber, "HK_WEB");
        if (webOrder && orderNumber.Length >= 11)
        {
            customerCode = orderNumber.Substring(6, 5);
        }
        else if (string.Equals(orderNumber[..2], "HK", StringComparison.OrdinalIgnoreCase)
            && orderNumber.Length >= 11
            && !string.Equals(orderNumber.Substring(5, 1), "-", StringComparison.Ordinal))
        {
            customerCode = orderNumber.Substring(6, 5);
        }

        return customerCode;
    }

    /// <summary>
    /// 从 PO 号中提取客户 PO 号
    /// </summary>
    /// <param name="customerPONumber">原始PO号</param>
    /// <returns>客户PO号</returns>
    private static string GetCustomerPONumber(string? customerPONumber)
    {
        string value = customerPONumber ?? string.Empty;
        if (value.Contains('-', StringComparison.Ordinal))
        {
            string[] parts = value.Split('-');
            if (parts.Length > 1 && parts[1].Length >= 12)
            {
                string head = parts[1].Split('_')[0];
                return head.Length >= 12 ? head[^12..] : head;
            }
        }

        return value;
    }

    /// <summary>
    /// 从订单号中提取客户订单号
    /// </summary>
    /// <param name="customerOrderNumber">原始订单号</param>
    /// <returns>客户订单号</returns>
    private static string GetCustomerOrderNumber(string? customerOrderNumber)
    {
        string value = customerOrderNumber ?? string.Empty;
        if (ContainsIgnoreCase(value, "HK_WEB"))
        {
            return ReplaceIgnoreCase(value, "HK_WEB", string.Empty);
        }

        if (value.Length >= 11
            && string.Equals(value[..2], "HK", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(value.Substring(5, 1), "-", StringComparison.Ordinal))
        {
            return value[6..];
        }

        return value;
    }

    /// <summary>
    /// 解析 PH 字符串
    /// </summary>
    /// <param name="input">输入文本</param>
    /// <returns>长度 2 的数组: [右眼, 左眼]</returns>
    private static double?[] GetPHs(string input)
    {
        double?[] phs = new double?[2];
        Match match1 = PhPattern1.Match(input);
        Match match2 = PhPattern2.Match(input);
        Match match3 = PhPattern3.Match(input);
        if (match1.Success)
        {
            phs[0] = ToDoubleOrNull(match1.Groups[1].Value);
            phs[1] = ToDoubleOrNull(match1.Groups[2].Value);
        }
        else if (match2.Success)
        {
            phs[0] = ToDoubleOrNull(match2.Groups[1].Value);
            phs[1] = ToDoubleOrNull(match2.Groups[2].Value);
        }
        else if (match3.Success)
        {
            double? single = ToDoubleOrNull(match3.Groups[1].Value);
            phs[0] = single;
            phs[1] = single;
        }

        return phs;
    }

    /// <summary>
    /// 解析 PD 字符串(如 1.5/2.0 或 1.5)
    /// </summary>
    /// <param name="pdStr">PD 字符串</param>
    /// <returns>长度 2 的数组; 空输入返回 null</returns>
    private static double?[]? ParsePD(string? pdStr)
    {
        if (string.IsNullOrWhiteSpace(pdStr))
        {
            return null;
        }

        if (!pdStr.Contains('/', StringComparison.Ordinal))
        {
            double? value = ToDoubleOrNull(pdStr);
            return [value, value];
        }

        // 保留尾部空段: PD=60/ 这种写法切完仍按两段处理
        string[] parts = pdStr.Split('/');
        double?[] result = new double?[2];
        for (int index = 0; index < 2; index++)
        {
            string part = index < parts.Length ? parts[index] : string.Empty;
            if (string.IsNullOrWhiteSpace(part))
            {
                result[index] = null;
                continue;
            }

            int equalIndex = part.IndexOf('=', StringComparison.Ordinal);
            if (equalIndex >= 0)
            {
                part = part[(equalIndex + 1)..];
            }

            result[index] = ToDoubleOrNull(part);
        }

        return result;
    }

    /// <summary>
    /// 从文本中提取 PD 值
    /// </summary>
    /// <param name="input">输入文本</param>
    /// <returns>长度 2 的数组</returns>
    private static double?[] GetPDs(string input)
    {
        double?[] pds = new double?[2];
        Match match1 = PdPattern1.Match(input);
        Match match2 = PdPattern2.Match(input);
        if (match1.Success)
        {
            pds[0] = ToDoubleOrNull(match1.Groups[1].Value);
            pds[1] = ToDoubleOrNull(match1.Groups[2].Value);
        }
        else if (match2.Success)
        {
            double? single = ToDoubleOrNull(match2.Groups[1].Value);
            pds[0] = single;
            pds[1] = single;
        }

        return pds;
    }

    /// <summary>
    /// 从文本中提取左右眼直径
    /// </summary>
    /// <param name="input">输入文本</param>
    /// <returns>长度 2 的数组</returns>
    private static int?[] GetDiameters(string input)
    {
        int?[] diameters = new int?[2];
        Match right = DiameterRPattern.Match(input);
        Match left = DiameterLPattern.Match(input);
        if (right.Success)
        {
            diameters[0] = ToIntegerOrNull(right.Groups[1].Value);
        }

        if (left.Success)
        {
            diameters[1] = ToIntegerOrNull(left.Groups[1].Value);
        }

        return diameters;
    }

    /// <summary>
    /// 从备注中提取第一个方括号内容作为 PO 号
    /// </summary>
    /// <param name="input">输入文本</param>
    /// <returns>第一个方括号内容; 没有返回 null</returns>
    private static string? GetPONumber(string input)
    {
        foreach (Match match in PoNumberPattern.Matches(input))
        {
            string value = match.Groups[1].Value;
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return null;
    }

    /// <summary>
    /// 外部接口的 POLISH 转抛光标记: 有值且不是 false 即视为抛光
    /// </summary>
    /// <param name="value">外部传入的原始值</param>
    /// <returns>抛光标记</returns>
    private static bool ToPolishFlag(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return !string.Equals(value.Trim(), "false", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 字符串转整数, 失败返回 null
    /// </summary>
    /// <param name="value">待转字符串</param>
    /// <returns>整数或 null</returns>
    private static int? ToIntegerOrNull(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int result) ? result : null;
    }

    /// <summary>
    /// 字符串转浮点, 失败返回 null
    /// </summary>
    /// <param name="value">待转字符串</param>
    /// <returns>浮点或 null</returns>
    private static double? ToDoubleOrNull(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return double.TryParse(value.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double result) ? result : null;
    }

    /// <summary>
    /// 判断行里是否有指定列(列名忽略大小写)
    /// </summary>
    /// <param name="row">行数据</param>
    /// <param name="column">列名</param>
    /// <returns>存在返回 true</returns>
    private static bool HasColumn(IReadOnlyDictionary<string, object?> row, string column)
    {
        return row.Keys.Any(key => string.Equals(key, column, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// 按列名取原始值(列名忽略大小写)
    /// </summary>
    /// <param name="row">行数据</param>
    /// <param name="column">列名</param>
    /// <returns>原始值</returns>
    private static object? Cell(IReadOnlyDictionary<string, object?> row, string column)
    {
        if (row.TryGetValue(column, out object? exact))
        {
            return exact;
        }

        foreach (KeyValuePair<string, object?> pair in row)
        {
            if (string.Equals(pair.Key, column, StringComparison.OrdinalIgnoreCase))
            {
                return pair.Value;
            }
        }

        return null;
    }

    /// <summary>
    /// 按列名取文本
    /// </summary>
    /// <param name="row">行数据</param>
    /// <param name="column">列名</param>
    /// <returns>文本; 空单元格返回 null</returns>
    private static string? ToText(IReadOnlyDictionary<string, object?> row, string column)
    {
        object? value = Cell(row, column);
        if (value is null)
        {
            return null;
        }

        string text = value switch
        {
            string str => str,
            DateTime dateTime => dateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty,
        };

        text = text.Trim();
        return text.Length == 0 ? null : text;
    }

    /// <summary>
    /// 按列名取必填文本
    /// </summary>
    /// <param name="row">行数据</param>
    /// <param name="column">列名</param>
    /// <returns>文本</returns>
    private static string Requirement(IReadOnlyDictionary<string, object?> row, string column)
    {
        return ToText(row, column) ?? string.Empty;
    }

    /// <summary>
    /// 按列名取布尔值
    /// </summary>
    /// <param name="row">行数据</param>
    /// <param name="column">列名</param>
    /// <returns>布尔或 null</returns>
    private static bool? ToBooleanOrNull(IReadOnlyDictionary<string, object?> row, string column)
    {
        return ToBooleanOrNull(Cell(row, column));
    }

    /// <summary>
    /// 外部接口字段值转布尔
    /// </summary>
    /// <param name="value">原始值</param>
    /// <returns>布尔或 null</returns>
    private static bool? ToBooleanOrNull(object? value)
    {
        if (value is null)
        {
            return null;
        }

        if (value is bool flag)
        {
            return flag;
        }

        string text = (value.ToString() ?? string.Empty).Trim();
        if (text.Length == 0)
        {
            return null;
        }

        if (bool.TryParse(text, out bool parsed))
        {
            return parsed;
        }

        return text switch
        {
            "1" => true,
            "0" => false,
            "是" => true,
            "否" => false,
            _ => null,
        };
    }

    /// <summary>
    /// 忽略大小写判断包含
    /// </summary>
    /// <param name="source">原文本</param>
    /// <param name="value">查找文本</param>
    /// <returns>包含返回 true</returns>
    private static bool ContainsIgnoreCase(string source, string value)
    {
        return source.Contains(value, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 忽略大小写替换
    /// </summary>
    /// <param name="source">原文本</param>
    /// <param name="oldValue">旧文本</param>
    /// <param name="newValue">新文本</param>
    /// <returns>替换结果</returns>
    private static string ReplaceIgnoreCase(string source, string oldValue, string newValue)
    {
        int index = source.IndexOf(oldValue, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
        {
            return source;
        }

        return string.Concat(source.AsSpan(0, index), newValue, source.AsSpan(index + oldValue.Length));
    }
}
