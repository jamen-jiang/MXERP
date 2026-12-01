using System.Globalization;
using System.IO.Compression;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 导出批量订单眼镜袋(对应 Java ExportBulkOrderYjjdkQuery)
/// </summary>
/// <remarks>
/// Java 侧用 ReportGateway.exportMicrosoftExcel + "SJDLDC"/"VTable" 模板输出 xls 再打 zip;
/// .NET 侧没有报表网关, 这里按同一份列定义直接生成 xlsx 再打 zip, 文件名与异常文案保持一致。
/// </remarks>
public sealed class ExportBulkOrderYjjdkQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ExportBulkOrderYjjdkQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">批量订单Id列表</param>
    /// <param name="type">导出类型(COL=车房眼镜袋, 其余=POI)</param>
    public ExportBulkOrderYjjdkQuery(List<long>? ids, string? type)
    {
        Ids = ids ?? [];
        Type = type;
    }

    /// <summary>批量订单Id列表</summary>
    public List<long> Ids { get; set; } = [];

    /// <summary>导出类型(COL=车房眼镜袋, 其余=POI)</summary>
    public string? Type { get; set; }
}

/// <summary>
/// 导出批量订单眼镜袋处理器
/// </summary>
public sealed class ExportBulkOrderYjjdkQueryHandler : IQueryHandler<ExportBulkOrderYjjdkQuery, FileDto>
{
    private static readonly string[] ColHeaders =
    [
        "流水號", "擬出貨", "擬出時段", "客戶單號", "鏡大R", "鏡種類R", "SPHR", "CYLR", "AXISR", "ADDR", "片數R",
        "鏡大L", "鏡種類L", "SPHL", "CYLL", "AXISL", "ADDL", "片數L", "輸入日期", "特別注明", "玻璃膠片",
    ];

    private static readonly string[] PoiHeaders =
    [
        "SEQUENCE_NUM", "OUT_GOOD", "OUT_GOODTIME", "ORDER_NO", "RLENS_SIZE", "RLENS_TYPE", "RSPH", "RCYL", "RAXIS", "RADDS", "RQTY",
        "LLENS_SIZE", "LLENS_TYPE", "LSPH", "LCYL", "LAXIS", "LADDS", "LQTY", "INPUT_DATE", "REMARK", "LENS_MATERIAL",
    ];

    private readonly IBulkOrderQueryService _bulkOrderQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderQueryService">批量订单查询服务</param>
    public ExportBulkOrderYjjdkQueryHandler(IBulkOrderQueryService bulkOrderQueryService)
    {
        _bulkOrderQueryService = bulkOrderQueryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportBulkOrderYjjdkQuery query, CancellationToken cancellationToken = default)
    {
        var list = new List<BulkOrderDto>();

        foreach (long id in query.Ids)
        {
            BulkOrderDto? model = await _bulkOrderQueryService.GetByIdOrNumberAsync(new GetBulkOrderByIdOrNumberQuery(id), cancellationToken);

            if (model is not null)
            {
                list.Add(model);
            }
        }

        bool isCol = "COL".Equals(query.Type, StringComparison.OrdinalIgnoreCase);
        string outGood = DateTime.Now.AddDays(3).Day.ToString(CultureInfo.InvariantCulture);

        using var zipStream = new MemoryStream();

        try
        {
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (BulkOrderDto item in list)
                {
                    List<string[]> rows = isCol
                        ? BuildColRows(item, outGood)
                        : BuildPoiRows(item, outGood);

                    byte[] content = BuildWorkbook(isCol ? ColHeaders : PoiHeaders, rows);
                    ZipArchiveEntry entry = archive.CreateEntry(item.Number + "-" + item.Qty.ToString(CultureInfo.InvariantCulture) + ".xlsx", CompressionLevel.Optimal);

                    using Stream entryStream = entry.Open();
                    entryStream.Write(content, 0, content.Length);
                }
            }
        }
        catch (IOException exception)
        {
            throw new ApiException("生成 zip 失败: " + exception.Message);
        }

        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);

        return new FileDto("转换散镜订单格式列表" + stamp + ".zip", zipStream.ToArray(), "application/zip");
    }

    /// <summary>
    /// 构造车房眼镜袋行
    /// </summary>
    /// <param name="model">批量订单</param>
    /// <param name="outGood">擬出貨(日)</param>
    /// <returns>行数据</returns>
    private static List<string[]> BuildColRows(BulkOrderDto model, string outGood)
    {
        var rows = new List<string[]>();

        foreach (BulkOrderItemDto item in model.BulkOrderItems)
        {
            foreach (BulkOrderItemSalesSkuInfoDto sku in item.SkuInfos)
            {
                double qty = sku.Qty;

                if (qty <= 0)
                {
                    continue;
                }

                var count = (int)Math.Ceiling(qty / 2.0);
                int sph = GetInt(sku.SkuAttributes, "SPH");
                int cyl = GetInt(sku.SkuAttributes, "CYL");
                int size = GetInt(sku.OtherAttributes, "Size");
                string createdOn = model.CreationTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                for (var index = 0; index < count; index++)
                {
                    double rest = qty - (index * 2);

                    rows.Add(
                    [
                        model.Number,
                        outGood,
                        "AM",
                        model.CustomerOrderNumber,
                        size.ToString(CultureInfo.InvariantCulture),
                        item.SalesSpuCode ?? string.Empty,
                        sph.ToString(CultureInfo.InvariantCulture),
                        cyl.ToString(CultureInfo.InvariantCulture),
                        "0",
                        "0",
                        "1",
                        size.ToString(CultureInfo.InvariantCulture),
                        item.SalesSpuCode ?? string.Empty,
                        sph.ToString(CultureInfo.InvariantCulture),
                        cyl.ToString(CultureInfo.InvariantCulture),
                        "0",
                        "0",
                        rest > 1 ? "1" : "0",
                        createdOn,
                        item.Remark ?? string.Empty,
                        "P",
                    ]);
                }
            }
        }

        return rows;
    }

    /// <summary>
    /// 构造 POI 行
    /// </summary>
    /// <param name="model">批量订单</param>
    /// <param name="outGood">OUT_GOOD(日)</param>
    /// <returns>行数据</returns>
    private static List<string[]> BuildPoiRows(BulkOrderDto model, string outGood)
    {
        var rows = new List<string[]>();

        foreach (BulkOrderItemDto item in model.BulkOrderItems)
        {
            foreach (BulkOrderItemSalesSkuInfoDto sku in item.SkuInfos)
            {
                double qty = sku.Qty;

                if (qty <= 0)
                {
                    continue;
                }

                var count = (int)Math.Ceiling(qty / 2.0);
                int sph = GetInt(sku.SkuAttributes, "SPH");
                int cyl = GetInt(sku.SkuAttributes, "CYL");
                int size = GetInt(sku.OtherAttributes, "Size");
                string createdOn = model.CreationTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                for (var index = 0; index < count; index++)
                {
                    double rest = qty - (index * 2);

                    rows.Add(
                    [
                        model.Number,
                        outGood,
                        "AM",
                        model.CustomerOrderNumber,
                        size.ToString(CultureInfo.InvariantCulture),
                        item.SalesSpuCode ?? string.Empty,
                        sph.ToString(CultureInfo.InvariantCulture),
                        cyl.ToString(CultureInfo.InvariantCulture),
                        "0",
                        "0",
                        "1",
                        size.ToString(CultureInfo.InvariantCulture),
                        item.SalesSpuCode ?? string.Empty,
                        sph.ToString(CultureInfo.InvariantCulture),
                        cyl.ToString(CultureInfo.InvariantCulture),
                        "0",
                        "0",
                        rest > 1 ? "1" : "0",
                        createdOn,
                        item.Remark ?? string.Empty,
                        "P",
                    ]);
                }
            }
        }

        return rows;
    }

    /// <summary>
    /// 生成单表 xlsx 字节
    /// </summary>
    /// <param name="headers">表头</param>
    /// <param name="rows">行数据</param>
    /// <returns>xlsx 字节</returns>
    private static byte[] BuildWorkbook(string[] headers, IReadOnlyList<string[]> rows)
    {
        using var workbook = new XLWorkbook();
        IXLWorksheet sheet = workbook.Worksheets.Add("Sheet1");

        for (var index = 0; index < headers.Length; index++)
        {
            sheet.Cell(1, index + 1).Value = headers[index];
        }

        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            string[] row = rows[rowIndex];

            for (var colIndex = 0; colIndex < row.Length; colIndex++)
            {
                sheet.Cell(rowIndex + 2, colIndex + 1).Value = row[colIndex];
            }
        }

        ExcelUtils.ApplyCalibriFont(workbook);
        ExcelUtils.AutoSetWidth(sheet);
        ExcelUtils.AutoSetBorder(sheet);

        return ExcelUtils.ToBytes(workbook);
    }

    /// <summary>
    /// 从属性表取整数, 取不到或解析失败返回 0
    /// </summary>
    /// <param name="attributes">属性表</param>
    /// <param name="key">键</param>
    /// <returns>整数值</returns>
    private static int GetInt(IDictionary<string, object?>? attributes, string key)
    {
        if (attributes is null || !attributes.TryGetValue(key, out object? value) || value is null)
        {
            return 0;
        }

        if (value is int intValue)
        {
            return intValue;
        }

        return int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out int parsed)
            ? parsed
            : 0;
    }
}
