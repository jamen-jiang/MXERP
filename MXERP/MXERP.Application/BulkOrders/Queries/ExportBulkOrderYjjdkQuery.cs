using System.Data;
using System.IO.Compression;
using MXERP.Application.Abstractions.Excel;
using MXERP.Application.Common.Attributes;
using MXERP.Application.Common.Excel;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 导出批量订单眼镜袋(对应 Java ExportBulkOrderYjjdkQuery)
/// </summary>
/// <remarks>
/// Java 侧走 ReportGateway.exportMicrosoftExcel(SJDLDC / VTable 模板) 输出 xls 再打 zip;
/// .NET 侧没有报表网关, 改为"列模型 -> DataTable -> Write"的旧系统写法,
/// 直接产出 BIFF8 .xls 再打 zip, 文件名、列顺序与异常文案保持一致。
/// </remarks>
public sealed class ExportBulkOrderYjjdkQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ExportBulkOrderYjjdkQuery() { }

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

    /// <summary>
    /// 批量订单Id列表
    /// </summary>
    public List<long> Ids { get; set; } = [];

    /// <summary>
    /// 导出类型(COL=车房眼镜袋, 其余=POI)
    /// </summary>
    public string? Type { get; set; }
}

/// <summary>
/// 导出批量订单眼镜袋处理器
/// </summary>
[TransientService]
public sealed class ExportBulkOrderYjjdkQueryHandler
    : IQueryHandler<ExportBulkOrderYjjdkQuery, FileDto>
{
    private readonly IBulkOrderQueryService _bulkOrderQueryService;
    private readonly IXlsWriter _xlsWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderQueryService">批量订单查询服务</param>
    /// <param name="xlsWriter">DataTable Excel 导出器</param>
    public ExportBulkOrderYjjdkQueryHandler(
        IBulkOrderQueryService bulkOrderQueryService,
        IXlsWriter xlsWriter
    )
    {
        _bulkOrderQueryService = bulkOrderQueryService;
        _xlsWriter = xlsWriter;
    }

    /// <inheritdoc />
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public async Task<FileDto> HandleAsync(
        ExportBulkOrderYjjdkQuery query,
        CancellationToken cancellationToken = default
    )
    {
        var list = new List<BulkOrderDto>();

        foreach (long id in query.Ids)
        {
            BulkOrderDto? model = await _bulkOrderQueryService.GetByIdOrNumberAsync(
                id,
                null,
                cancellationToken
            );

            if (model is not null)
            {
                list.Add(model);
            }
        }

        bool isCol = "COL".Equals(query.Type, StringComparison.OrdinalIgnoreCase);

        using var zipStream = new MemoryStream();

        try
        {
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (BulkOrderDto item in list)
                {
                    DataTable table = isCol
                        ? BuildCfyjjdkList(item).ToDataTable("SJDLDC")
                        : BuildPoiList(item).ToDataTable("VTable");

                    byte[] content = _xlsWriter.Write(table);
                    ZipArchiveEntry entry = archive.CreateEntry(
                        item.Number + "-" + item.Qty.ToString() + ".xls",
                        CompressionLevel.Optimal
                    );

                    using Stream entryStream = entry.Open();
                    entryStream.Write(content, 0, content.Length);
                }
            }
        }
        catch (IOException exception)
        {
            throw new UserFriendlyException($"生成 zip 失败: {exception.Message}");
        }

        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");

        return new FileDto(
            "转换散镜订单格式列表" + stamp + ".zip",
            zipStream.ToArray(),
            "application/zip"
        );
    }

    /// <summary>
    /// 构造车房眼镜袋列表(对齐 Java buildCfyjjdkList)
    /// </summary>
    /// <param name="model">批量订单</param>
    /// <returns>车房眼镜袋行</returns>
    private static List<CfyjjdkResponse> BuildCfyjjdkList(BulkOrderDto model)
    {
        var rows = new List<CfyjjdkResponse>();
        string outGood = DateTime.Now.AddDays(3).Day.ToString();

        foreach (BulkOrderItemDto bulkOrderItem in model.BulkOrderItems)
        {
            foreach (BulkOrderItemSalesSkuInfoDto skuInfo in bulkOrderItem.SkuInfos)
            {
                double qty = skuInfo.Qty;

                if (qty <= 0)
                {
                    continue;
                }

                var count = (int)Math.Ceiling(qty / 2.0);
                int sph = skuInfo.SpecAttributes?.Sph ?? 0;
                int cyl = skuInfo.SpecAttributes?.Cyl ?? 0;
                int size = GetInt(skuInfo.OtherAttributes, "Size");

                for (var index = 0; index < count; index++)
                {
                    var row = new CfyjjdkResponse
                    {
                        流水號 = model.Number,
                        擬出貨 = outGood,
                        擬出時段 = "AM",
                        客戶單號 = model.CustomerOrderNumber,
                        鏡大R = size,
                        鏡種類R = bulkOrderItem.SalesSpuCode ?? string.Empty,
                        SPHR = sph,
                        CYLR = cyl,
                        AXISR = 0,
                        ADDR = 0,
                        片數R = 1,
                        鏡大L = size,
                        鏡種類L = bulkOrderItem.SalesSpuCode ?? string.Empty,
                        SPHL = sph,
                        CYLL = cyl,
                        AXISL = 0,
                        ADDL = 0,
                        片數L = 0,
                        輸入日期 = model.CreationTime,
                        特別注明 = bulkOrderItem.Remark ?? string.Empty,
                        玻璃膠片 = "P",
                    };

                    qty -= 2;

                    if (qty > -1)
                    {
                        row.片數L = 1;
                    }

                    rows.Add(row);
                }
            }
        }

        return rows;
    }

    /// <summary>
    /// 构造 POI 列表(对齐 Java buildPoiList)
    /// </summary>
    /// <param name="model">批量订单</param>
    /// <returns>POI 行</returns>
    private static List<PoiResponse> BuildPoiList(BulkOrderDto model)
    {
        var rows = new List<PoiResponse>();
        string outGood = DateTime.Now.AddDays(3).Day.ToString();

        foreach (BulkOrderItemDto bulkOrderItem in model.BulkOrderItems)
        {
            foreach (BulkOrderItemSalesSkuInfoDto skuInfo in bulkOrderItem.SkuInfos)
            {
                double qty = skuInfo.Qty;

                if (qty <= 0)
                {
                    continue;
                }

                var count = (int)Math.Ceiling(qty / 2.0);
                int sph = skuInfo.SpecAttributes?.Sph ?? 0;
                int cyl = skuInfo.SpecAttributes?.Cyl ?? 0;
                int size = GetInt(skuInfo.OtherAttributes, "Size");

                for (var index = 0; index < count; index++)
                {
                    var row = new PoiResponse
                    {
                        SEQUENCE_NUM = model.Number,
                        OUT_GOOD = outGood,
                        OUT_GOODTIME = "AM",
                        ORDER_NO = model.CustomerOrderNumber,
                        RLENS_SIZE = size,
                        RLENS_TYPE = bulkOrderItem.SalesSpuCode ?? string.Empty,
                        RSPH = sph,
                        RCYL = cyl,
                        RAXIS = 0,
                        RADDS = 0,
                        RQTY = 1,
                        LLENS_SIZE = size,
                        LLENS_TYPE = bulkOrderItem.SalesSpuCode ?? string.Empty,
                        LSPH = sph,
                        LCYL = cyl,
                        LAXIS = 0,
                        LADDS = 0,
                        LQTY = 0,
                        INPUT_DATE = model.CreationTime,
                        REMARK = bulkOrderItem.Remark ?? string.Empty,
                        LENS_MATERIAL = "P",
                    };

                    qty -= 2;

                    if (qty > -1)
                    {
                        row.LQTY = 1;
                    }

                    rows.Add(row);
                }
            }
        }

        return rows;
    }

    /// <summary>
    /// 从属性表取整数, 取不到或解析失败返回 0
    /// </summary>
    /// <param name="attributes">属性表</param>
    /// <param name="key">键</param>
    /// <returns>整数值</returns>
    private static int GetInt(IReadOnlyDictionary<string, object?>? attributes, string key)
    {
        object? value = AttributeValueReader.Get(attributes, key);
        if (value is null)
        {
            return 0;
        }

        if (value is int intValue)
        {
            return intValue;
        }

        return int.TryParse(Convert.ToString(value), out int parsed) ? parsed : 0;
    }
}
