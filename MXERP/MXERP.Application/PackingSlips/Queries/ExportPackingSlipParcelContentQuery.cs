using System.Globalization;
using System.IO.Compression;
using System.Text;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 导出包裹内容(对应 Java ExportPackingSlipParcelContentQuery)
/// </summary>
/// <remarks>
/// Java 侧直接打 zip(每个门店城市一个 DataList txt + 一个 ParcelContent csv), 不依赖报表网关, .NET 侧原样实现。
/// </remarks>
public sealed class ExportPackingSlipParcelContentQuery : PackingSlipQueryRequest, IQuery<FileDto>
{
}

/// <summary>
/// 导出包裹内容处理器
/// </summary>
public sealed class ExportPackingSlipParcelContentQueryHandler : IQueryHandler<ExportPackingSlipParcelContentQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string ParcelColumnSeparator = ",";
    private const int ParcelColumnCount = 23;

    private readonly IPackingSlipQueryService _packingSlipQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipQueryService">装箱单查询服务</param>
    public ExportPackingSlipParcelContentQueryHandler(IPackingSlipQueryService packingSlipQueryService)
    {
        _packingSlipQueryService = packingSlipQueryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportPackingSlipParcelContentQuery query, CancellationToken cancellationToken = default)
    {
        List<PackingSlipDto> list = await _packingSlipQueryService.GetListAsync(query, cancellationToken);
        string shortDate = DateTime.Now.ToString("yyMMdd", CultureInfo.InvariantCulture);

        using MemoryStream buffer = new();

        try
        {
            using (ZipArchive archive = new(buffer, ZipArchiveMode.Create, leaveOpen: true))
            {
                // 每个门店城市一份 DataList: 组内二维码去重后每行一个
                foreach (IGrouping<string, PackingSlipDto> group in list.GroupBy(x => (x.StoreCityCode ?? string.Empty) + "|" + (x.StoreCityName ?? string.Empty)))
                {
                    PackingSlipDto first = group.First();

                    if (string.IsNullOrWhiteSpace(first.StoreCityCode))
                    {
                        throw new UserFriendlyException("门店区号为空!");
                    }

                    ZipArchiveEntry entry = archive.CreateEntry(
                        "DataList_" + (first.StoreCityName ?? string.Empty) + "_" + shortDate + ".txt",
                        CompressionLevel.Optimal);

                    List<string> qrCodes = [.. group.Select(CalcQrCode).Distinct(StringComparer.Ordinal)];

                    using StreamWriter writer = new(entry.Open(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                    foreach (string qrCode in qrCodes)
                    {
                        writer.Write(qrCode);
                        writer.Write(Environment.NewLine);
                    }
                }

                // 一份 ParcelContent csv: 23 列, 第 5 列导出时间、第 17 列下单人、第 19 列门店代码、第 23 列二维码
                ZipArchiveEntry csvEntry = archive.CreateEntry("ParcelContent_" + shortDate + ".csv", CompressionLevel.Optimal);
                string exportTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                using StreamWriter csvWriter = new(csvEntry.Open(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

                foreach (PackingSlipDto item in list)
                {
                    string[] columns = new string[ParcelColumnCount];

                    for (int index = 0; index < ParcelColumnCount; index++)
                    {
                        columns[index] = index switch
                        {
                            4 => exportTime,
                            16 => item.Orderer ?? string.Empty,
                            18 => item.StoreCode,
                            22 => CalcQrCode(item),
                            _ => string.Empty,
                        };
                    }

                    csvWriter.Write(string.Join(ParcelColumnSeparator, columns));
                    csvWriter.Write(Environment.NewLine);
                }
            }
        }
        catch (IOException exception)
        {
            throw new UserFriendlyException("导出包裹内容失败:" + exception.Message);
        }

        string fileName = DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".zip";

        return new FileDto(fileName, buffer.ToArray(), ExcelContentType.Zip);
    }

    /// <summary>
    /// 二维码加日期码前缀: 与 Java calcQrCode 一致
    /// </summary>
    private static string CalcQrCode(PackingSlipDto item)
    {
        DateTime value = item.DeliveredOn;
        int dateCode = (value.Year % 100) * 10000 + value.Month * 100 + value.Day;

        return dateCode.ToString(CultureInfo.InvariantCulture) + item.QrCode;
    }
}
