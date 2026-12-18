using Snow.DependencyInjection;
using System.Data;
using System.Text.RegularExpressions;
using MXERP.Application.Common.Excel;
using MXERP.Application.Abstractions.Excel;
using Snow.Http;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单 Yjjdk 格式: 对齐 Java 侧 ExportRetailOrderYjjdkQueryHandler
/// <para>旧系统用 List&lt;YjjdkResponse&gt; + DataTable2MicrosoftExcel 输出 .xls(ACE.OLEDB),
/// 这里保留同一套列模型与列类型规则, 由 <see cref="IXlsWriter"/> 走 OleDb + ACE.OLEDB 写 BIFF8 .xls。</para>
/// </summary>
public sealed partial class ExportRetailOrderYjjdkQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">散镜订单Id列表</param>
    public ExportRetailOrderYjjdkQuery(List<long>? ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 散镜订单Id列表
    /// </summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出散镜订单 Yjjdk 格式处理器
/// </summary>
[TransientService]
public sealed partial class ExportRetailOrderYjjdkQueryHandler
    : IQueryHandler<ExportRetailOrderYjjdkQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string As500CompanyCode = "AS500";
    private const string SheetName = "出貨明細";

    private readonly IRetailOrderQueryService _queryService;
    private readonly IXlsWriter _xlsWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    /// <param name="xlsWriter">DataTable Excel 导出器</param>
    public ExportRetailOrderYjjdkQueryHandler(
        IRetailOrderQueryService queryService,
        IXlsWriter xlsWriter
    )
    {
        _queryService = queryService;
        _xlsWriter = xlsWriter;
    }

    /// <inheritdoc />
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public async Task<FileDto> HandleAsync(
        ExportRetailOrderYjjdkQuery query,
        CancellationToken cancellationToken
    )
    {
        try
        {
            List<RetailOrderDto> list = await _queryService.GetListByIdsAsync(
                query.Ids,
                cancellationToken
            );

            var yjjdks = new List<YjjdkResponse>(list.Count);
            foreach (RetailOrderDto model in list)
            {
                yjjdks.Add(ToYjjdk(model));
            }

            DataTable table = yjjdks.ToDataTable(SheetName);
            string fileName =
                SheetName
                + DateTime.Now.ToString(FileTimeFormat)
                + ".xls";

            return new FileDto(
                fileName,
                _xlsWriter.Write(table),
                MimeTypes.GetByFileName(fileName)
            );
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"{SheetName}生成失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 散镜订单转 Yjjdk 行
    /// </summary>
    private static YjjdkResponse ToYjjdk(RetailOrderDto model)
    {
        bool isAs500 = string.Equals(
            model.CustomerGroupCode,
            As500CompanyCode,
            StringComparison.OrdinalIgnoreCase
        );
        string customerCode = isAs500 ? model.CustomerGroupCode : model.StoreCode;
        string customerName = isAs500 ? model.CustomerGroupName : model.StoreName;
        string number = model.Number.Length > 12 ? model.Number[^12..] : model.Number;
        string barCode = ResolveDocumentaryBarCode(model.DocumentaryBarCode, number);

        return new YjjdkResponse
        {
            流水號 = number,
            傳出區 = model.OutArea.IsNullOrWhiteSpace() ? "AS" : model.OutArea,
            流水號HK = model.HkNumber.IsNullOrWhiteSpace() ? model.StoreCode : model.HkNumber,
            擬出貨 = model.OutGood.ToString(),
            擬出時段 = model.OutGoodTime.IsNullOrWhiteSpace() ? "AM" : model.OutGoodTime,
            客戶單號 = model.CustomerOrderNumber,
            PD = BuildPd(model.PdR, model.PdL),
            鏡種類R = model.SalesSpuCodeR,
            附加內容R = string.Empty,
            SPHR = model.SphR,
            CYLR = model.CylR,
            AXISR = model.AxisR ?? 0,
            ADDR = model.AddR ?? 0,
            片數R = model.QtyR,
            鏡種類L = model.SalesSpuCodeL,
            附加內容L = string.Empty,
            SPHL = model.SphL,
            CYLL = model.CylL,
            AXISL = model.AxisL ?? 0,
            ADDL = model.AddL ?? 0,
            片數L = model.QtyL,
            焗色 = model.Coating,
            茶色 = model.TintingColor,
            水銀 = model.Mirror,
            染色代號 = model.TintingCode,
            染色名稱 = model.TintingName,
            UV = model.Uv ?? false,
            拋光 = model.Polish ?? false,
            彩邊 = model.Auro,
            加硬 = model.Hard ?? false,
            車邊代號 = model.Edge,
            開坑代號 = model.SuperHole,
            批花代號 = model.Special,
            輸入日期 = model.CreationTime,
            收貨日期 = model.CreationTime.Date,
            出貨日期 = model.FinishedTime,
            已扣帳 = true,
            取消單 = false,
            中心R = model.CenterThicknessR?.ToString(),
            中心L = model.CenterThicknessL?.ToString(),
            刀邊R = model.KnifeSideR?.ToString(),
            刀邊L = model.KnifeSideL?.ToString(),
            面灣R = model.BaseR,
            面灣L = model.BaseL,
            鏡架模式 = string.Empty,
            移中心R = model.DecenterR,
            移中心L = model.DecenterL,
            稜鏡度R = model.PrismR,
            稜鏡度L = model.PrismL,
            車房 = false,
            客戶名稱 = customerName,
            客戶代號 = customerCode,
            玻璃膠片 = model.Material.IsNullOrWhiteSpace() ? "P" : model.Material,
            跟單條碼 = barCode,
            特別注明 = model.Remark,
            已列印 = true,
            已處理 = true,
            FRAME_CODE = string.Empty,
            FRAME_QTY = 0,
            LAST_UPDATE_DATE = model.LastModificationTime,
            LAST_UPDATED_BY_NAME = model.LastModifier,
        };
    }

    /// <summary>
    /// PD 列: 左右相同时只写一个, 否则用 / 连接(对齐旧系统/Java)
    /// </summary>
    private static string? BuildPd(double? pdR, double? pdL)
    {
        string left = pdR?.ToString() ?? string.Empty;
        string right = pdL?.ToString() ?? string.Empty;
        string value = left + "/" + right;
        string[] parts = value.Split('/');
        if (parts.Length == 2 && parts[0] == parts[1])
        {
            return parts[0];
        }

        return value.Trim('/');
    }

    /// <summary>
    /// 跟单条码: 空/长度不足 12/含中文时退回单号
    /// </summary>
    private static string ResolveDocumentaryBarCode(string? documentaryBarCode, string number)
    {
        if (documentaryBarCode.IsNullOrWhiteSpace())
        {
            return number;
        }

        if (documentaryBarCode.Length < 12 || ChinesePattern().IsMatch(documentaryBarCode))
        {
            return number;
        }

        return documentaryBarCode;
    }

    /// <summary>
    /// 中文字符正则
    /// </summary>
    [GeneratedRegex("[\u4e00-\u9fa5]")]
    private static partial Regex ChinesePattern();
}
