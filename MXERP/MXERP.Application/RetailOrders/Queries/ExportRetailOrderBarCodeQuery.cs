using MXERP.Application.Abstractions.Integration.Mddb;
using MXERP.Application.Abstractions.Reports;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单条码贴纸: 对齐 Java 侧 ExportRetailOrderBarCodeQueryHandler
/// </summary>
public sealed class ExportRetailOrderBarCodeQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">条码贴纸类型</param>
    /// <param name="number">散镜订单号</param>
    public ExportRetailOrderBarCodeQuery(string? type, string? number)
    {
        Type = type ?? string.Empty;
        Number = number ?? string.Empty;
    }

    /// <summary>
    /// 条码贴纸类型
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// 散镜订单号
    /// </summary>
    public string Number { get; private set; }
}

/// <summary>
/// 导出散镜订单条码贴纸处理器
/// <para>与 Java 一致: 按类型组装模板行, 用 FastReport 渲染为 .fpx; JINS/JINS_174/TW_JINS/RODEN_STOCK 的镜种基础资料只做校验, 行为空(Java 侧 toJinsBill/toRodenstockBill 即返回空对象)。</para>
/// </summary>
[TransientService]
public sealed class ExportRetailOrderBarCodeQueryHandler
    : IQueryHandler<ExportRetailOrderBarCodeQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private const string NoBaseDataMessage = "眼鏡種無基礎資料，無法進行打印操作!";

    private readonly IRetailOrderQueryService _queryService;

    private readonly IMddb65127Client _mddbClient;

    private readonly IFastReportRenderer _fastReportRenderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    /// <param name="mddbClient">MDDB 65127 客户端</param>
    /// <param name="fastReportRenderer">FastReport 渲染器</param>
    public ExportRetailOrderBarCodeQueryHandler(
        IRetailOrderQueryService queryService,
        IMddb65127Client mddbClient,
        IFastReportRenderer fastReportRenderer
    )
    {
        _queryService = queryService;
        _mddbClient = mddbClient;
        _fastReportRenderer = fastReportRenderer;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(
        ExportRetailOrderBarCodeQuery query,
        CancellationToken cancellationToken
    )
    {
        RetailOrderDto? model = await _queryService.GetByIdOrNumberAsync(
            null,
            query.Number,
            cancellationToken
        );
        if (model is null)
        {
            throw new UserFriendlyException($"散镜订单{query.Number}不存在!");
        }

        MemoryStream stream = query.Type.ToUpperInvariant() switch
        {
            "JINS" => await BuildJinsAsync(model, "JinsBill", isTw: false, cancellationToken),
            "JINS_174" => await BuildJinsAsync(
                model,
                "Jins174Bill",
                isTw: false,
                cancellationToken
            ),
            "TW_JINS" => await BuildJinsAsync(model, "JinsTWBill", isTw: true, cancellationToken),
            "KTASAHIS" => await BuildKtAsahisAsync(model, cancellationToken),
            "OD" => BuildOdBills(model),
            "TWOD" => await BuildTwOdAsync(model, cancellationToken),
            "RODEN_STOCK" => await BuildRodenstockAsync(model, cancellationToken),
            "SMD" => await BuildSmdAsync(model, cancellationToken),
            "SEA" => BuildSeaBills(model),
            "KT" => BuildKtBills(model),
            "AS704" => BuildAs704Bills(model),
            "AS214" => await BuildAs214Async(model, cancellationToken),
            "KH" => BuildKhBills(model),
            _ => throw new UserFriendlyException($"不支持的条码贴纸类型: {query.Type}"),
        };

        if (stream.Length == 0)
        {
            throw new UserFriendlyException("条码贴纸生成失败!");
        }

        string fileName = "条码贴纸" + DateTime.Now.ToString(FileTimeFormat) + ".fpx";

        return new FileDto(fileName, stream.ToArray(), "application/octet-stream");
    }

    /// <summary>
    /// JINS / JINS_174 / TW_JINS: 只校验镜种基础资料, 行内为空(对齐 Java toJinsBill)
    /// </summary>
    private async Task<MemoryStream> BuildJinsAsync(
        RetailOrderDto model,
        string templateName,
        bool isTw,
        CancellationToken cancellationToken
    )
    {
        string spuCodeR = model.SalesSpuCodeR;
        string spuCodeL = model.SalesSpuCodeL;

        if (isTw)
        {
            // Java: TW 侧镜种里的 OJZ 需要替换成 A
            spuCodeR = spuCodeR.Replace("OJZ", "A", StringComparison.Ordinal);
            spuCodeL = spuCodeL.Replace("OJZ", "A", StringComparison.Ordinal);
        }

        if (isTw)
        {
            ApiResult<BaseJinsLensTwResult>? lensR = await _mddbClient.GetBaseJinsLensTwAsync(
                spuCodeR,
                model.SphR,
                model.CylR,
                cancellationToken
            );
            if (lensR?.Data is null)
            {
                throw new UserFriendlyException($"R{NoBaseDataMessage}");
            }

            ApiResult<BaseJinsLensTwResult>? lensL = await _mddbClient.GetBaseJinsLensTwAsync(
                spuCodeL,
                model.SphL,
                model.CylL,
                cancellationToken
            );
            if (lensL?.Data is null)
            {
                throw new UserFriendlyException($"L{NoBaseDataMessage}");
            }
        }
        else
        {
            ApiResult<BaseJinsLensResult>? lensR = await _mddbClient.GetBaseJinsLensAsync(
                spuCodeR,
                model.SphR,
                model.CylR,
                cancellationToken
            );
            if (lensR?.Data is null)
            {
                throw new UserFriendlyException($"R{NoBaseDataMessage}");
            }

            ApiResult<BaseJinsLensResult>? lensL = await _mddbClient.GetBaseJinsLensAsync(
                spuCodeL,
                model.SphL,
                model.CylL,
                cancellationToken
            );
            if (lensL?.Data is null)
            {
                throw new UserFriendlyException($"L{NoBaseDataMessage}");
            }
        }

        int qtyR = (int)model.QtyR;
        int qtyL = (int)model.QtyL;

        List<JinsBillRow> rows = [];

        for (int i = 0; i < qtyR; i++)
        {
            rows.Add(new JinsBillRow());
        }

        for (int i = 0; i < qtyL; i++)
        {
            rows.Add(new JinsBillRow());
        }

        return _fastReportRenderer.Render(templateName, rows);
    }

    /// <summary>
    /// KTASAHIS: R数量+L数量 > 2 不允许打印
    /// </summary>
    private async Task<MemoryStream> BuildKtAsahisAsync(
        RetailOrderDto model,
        CancellationToken cancellationToken
    )
    {
        if (model.QtyR + model.QtyL > 2)
        {
            throw new UserFriendlyException("R数量+L数量>2，無法進行打印操作!");
        }

        ApiResult<BaseKtLensResult>? lensR = await _mddbClient.GetBaseKtLensAsync(
            model.SalesSpuCodeR,
            model.SphR,
            model.CylR,
            cancellationToken
        );
        if (lensR?.Data is null)
        {
            throw new UserFriendlyException($"R{NoBaseDataMessage}");
        }

        ApiResult<BaseKtLensResult>? lensL = await _mddbClient.GetBaseKtLensAsync(
            model.SalesSpuCodeL,
            model.SphL,
            model.CylL,
            cancellationToken
        );
        if (lensL?.Data is null)
        {
            throw new UserFriendlyException($"L{NoBaseDataMessage}");
        }

        List<KtBillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(
                new KtBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = lensR.Data.MirrorSpecies,
                    Sph = lensR.Data.Sph,
                    Cyl = lensR.Data.Cyl,
                    Axis = model.AxisR ?? 0,
                    EyeType = model.QtyR == 2 ? "RL" : "R",
                }
            );
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(
                new KtBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = lensL.Data.MirrorSpecies,
                    Sph = lensL.Data.Sph,
                    Cyl = lensL.Data.Cyl,
                    Axis = model.AxisL ?? 0,
                    EyeType = model.QtyL == 2 ? "RL" : "L",
                }
            );
        }

        return _fastReportRenderer.Render("KtAsahisBill", rows);
    }

    /// <summary>
    /// OD: 日期码 + 销售产品编号/度数
    /// </summary>
    private MemoryStream BuildOdBills(RetailOrderDto model)
    {
        string dateCode = BuildDateCode(model.CreationTime);
        List<OdBillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(
                new OdBillRow
                {
                    DateCode = dateCode,
                    BarCode = model.SalesSpuCodeR + " " + FormatDegrees(model.SphR, model.CylR),
                }
            );
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(
                new OdBillRow
                {
                    DateCode = dateCode,
                    BarCode = model.SalesSpuCodeL + " " + FormatDegrees(model.SphL, model.CylL),
                }
            );
        }

        return _fastReportRenderer.Render("OdBill", rows);
    }

    /// <summary>
    /// TWOD: 日期码为 yyMMdd + 年月码, 条码取 MDDB 镜种/条码
    /// </summary>
    private async Task<MemoryStream> BuildTwOdAsync(
        RetailOrderDto model,
        CancellationToken cancellationToken
    )
    {
        ApiResult<BaseTwOdLensResult>? lensR = await _mddbClient.GetBaseTwOdLensAsync(
            model.SalesSpuCodeR,
            model.SphR,
            model.CylR,
            cancellationToken
        );
        if (lensR?.Data is null)
        {
            throw new UserFriendlyException($"R{NoBaseDataMessage}");
        }

        ApiResult<BaseTwOdLensResult>? lensL = await _mddbClient.GetBaseTwOdLensAsync(
            model.SalesSpuCodeL,
            model.SphL,
            model.CylL,
            cancellationToken
        );
        if (lensL?.Data is null)
        {
            throw new UserFriendlyException($"L{NoBaseDataMessage}");
        }

        string dateCode =
            model.CreationTime.ToString("yyMMdd") + " " + BuildDateCode(model.CreationTime);

        List<OdBillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(
                new OdBillRow
                {
                    DateCode = dateCode,
                    BarCode = lensR.Data.MirrorSpecies + " " + lensR.Data.BarCode,
                }
            );
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(
                new OdBillRow
                {
                    DateCode = dateCode,
                    BarCode = lensL.Data.MirrorSpecies + " " + lensL.Data.BarCode,
                }
            );
        }

        return _fastReportRenderer.Render("OdTWBill", rows);
    }

    /// <summary>
    /// RODEN_STOCK: 只校验镜种基础资料, 行内为空(对齐 Java toRodenstockBill)
    /// </summary>
    private async Task<MemoryStream> BuildRodenstockAsync(
        RetailOrderDto model,
        CancellationToken cancellationToken
    )
    {
        ApiResult<BaseRodenstockLensResult>? lensR = await _mddbClient.GetBaseRodenstockLensAsync(
            model.SalesSpuCodeR,
            model.SphR,
            model.CylR,
            cancellationToken
        );
        if (lensR?.Data is null)
        {
            throw new UserFriendlyException($"R{NoBaseDataMessage}");
        }

        ApiResult<BaseRodenstockLensResult>? lensL = await _mddbClient.GetBaseRodenstockLensAsync(
            model.SalesSpuCodeL,
            model.SphL,
            model.CylL,
            cancellationToken
        );
        if (lensL?.Data is null)
        {
            throw new UserFriendlyException($"L{NoBaseDataMessage}");
        }

        List<RodenstockBillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(new RodenstockBillRow());
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(new RodenstockBillRow());
        }

        return _fastReportRenderer.Render("RodenstockBill", rows);
    }

    /// <summary>
    /// SMD: 先按镜种取 2 表校验, 再按度数取 1 表校验; 双眼同号同度数时眼别合并为 R/L
    /// </summary>
    private async Task<MemoryStream> BuildSmdAsync(
        RetailOrderDto model,
        CancellationToken cancellationToken
    )
    {
        ApiResult<BaseSumindaLens2Result>? sumindaR = await _mddbClient.GetBaseSumindaLens2Async(
            model.SalesSpuCodeR,
            cancellationToken
        );
        if (sumindaR?.Data is null)
        {
            throw new UserFriendlyException($"R{NoBaseDataMessage}");
        }

        ApiResult<BaseSumindaLens2Result>? sumindaL = await _mddbClient.GetBaseSumindaLens2Async(
            model.SalesSpuCodeL,
            cancellationToken
        );
        if (sumindaL?.Data is null)
        {
            throw new UserFriendlyException($"L{NoBaseDataMessage}");
        }

        ApiResult<BaseSumindaLens1Result>? lensR = await _mddbClient.GetBaseSumindaLens1Async(
            model.SphR,
            model.CylR,
            cancellationToken
        );
        if (lensR?.Data is null)
        {
            throw new UserFriendlyException($"R{NoBaseDataMessage}");
        }

        ApiResult<BaseSumindaLens1Result>? lensL = await _mddbClient.GetBaseSumindaLens1Async(
            model.SphL,
            model.CylL,
            cancellationToken
        );
        if (lensL?.Data is null)
        {
            throw new UserFriendlyException($"L{NoBaseDataMessage}");
        }

        bool same =
            lensR.Data.No is not null && lensR.Data.No == lensL.Data.No && model.SphR == model.SphL;

        List<SmdBillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(
                new SmdBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeR,
                    Sph = model.SphR,
                    Cyl = model.CylR,
                    Add = model.AddR,
                    EyeType = same ? "R/L" : "R",
                }
            );
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(
                new SmdBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeL,
                    Sph = model.SphL,
                    Cyl = model.CylL,
                    Add = model.AddL,
                    EyeType = same ? "R/L" : "L",
                }
            );
        }

        return _fastReportRenderer.Render("SmdBill", rows);
    }

    /// <summary>
    /// SEA: 无镜种基础资料校验
    /// </summary>
    private MemoryStream BuildSeaBills(RetailOrderDto model)
    {
        List<SeaBillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(
                new SeaBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeR,
                    Sph = model.SphR,
                    Cyl = model.CylR,
                    Axis = model.AxisR ?? 0,
                    EyeType = model.QtyR == 2 ? "RL" : "R",
                }
            );
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(
                new SeaBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeL,
                    Sph = model.SphL,
                    Cyl = model.CylL,
                    Axis = model.AxisL ?? 0,
                    EyeType = model.QtyL == 2 ? "RL" : "L",
                }
            );
        }

        return _fastReportRenderer.Render("SeaBill", rows);
    }

    /// <summary>
    /// KT: 无镜种基础资料校验
    /// </summary>
    private MemoryStream BuildKtBills(RetailOrderDto model)
    {
        List<KtBillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(
                new KtBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeR,
                    Sph = model.SphR,
                    Cyl = model.CylR,
                    Axis = model.AxisR ?? 0,
                    EyeType = model.QtyR == 2 ? "RL" : "R",
                }
            );
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(
                new KtBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeL,
                    Sph = model.SphL,
                    Cyl = model.CylL,
                    Axis = model.AxisL ?? 0,
                    EyeType = model.QtyL == 2 ? "RL" : "L",
                }
            );
        }

        return _fastReportRenderer.Render("KtBill", rows);
    }

    /// <summary>
    /// AS704: 带产品描述
    /// </summary>
    private MemoryStream BuildAs704Bills(RetailOrderDto model)
    {
        List<As704BillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(
                new As704BillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeR,
                    Description = model.SalesSpuDescriptionR ?? string.Empty,
                    Sph = model.SphR,
                    Cyl = model.CylR,
                    Axis = model.AxisR ?? 0,
                    EyeType = model.QtyR == 2 ? "RL" : "R",
                }
            );
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(
                new As704BillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeL,
                    Description = model.SalesSpuDescriptionL ?? string.Empty,
                    Sph = model.SphL,
                    Cyl = model.CylL,
                    Axis = model.AxisL ?? 0,
                    EyeType = model.QtyL == 2 ? "RL" : "L",
                }
            );
        }

        return _fastReportRenderer.Render("AS704Bill", rows);
    }

    /// <summary>
    /// AS214: 镜种基础资料缺失时条码为空, 不抛异常
    /// </summary>
    private async Task<MemoryStream> BuildAs214Async(
        RetailOrderDto model,
        CancellationToken cancellationToken
    )
    {
        ApiResult<BaseAs214LensResult>? lensR = await _mddbClient.GetBaseAs214LensAsync(
            model.SalesSpuCodeR,
            model.SphR,
            model.CylR,
            cancellationToken
        );
        ApiResult<BaseAs214LensResult>? lensL = await _mddbClient.GetBaseAs214LensAsync(
            model.SalesSpuCodeL,
            model.SphL,
            model.CylL,
            cancellationToken
        );

        List<As214BillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(
                new As214BillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    CustomerCode = model.StoreCode,
                    CustomerName = model.StoreName,
                    SalesLensCode = model.SalesSpuCodeR,
                    SalesLensName = model.SalesSpuNameR,
                    BarCode = lensR?.Data?.BarCode,
                    Sph2 = null,
                    Cyl2 = null,
                    Sph3 = null,
                    Cyl3 = null,
                    Add = model.AddR,
                    Axis = model.AxisR,
                    EyeType = "R",
                }
            );
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(
                new As214BillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    CustomerCode = model.StoreCode,
                    CustomerName = model.StoreName,
                    SalesLensCode = model.SalesSpuCodeL,
                    SalesLensName = model.SalesSpuNameL,
                    BarCode = lensL?.Data?.BarCode,
                    Sph2 = null,
                    Cyl2 = null,
                    Sph3 = null,
                    Cyl3 = null,
                    Add = model.AddL,
                    Axis = model.AxisL,
                    EyeType = "L",
                }
            );
        }

        return _fastReportRenderer.Render("As214Bill", rows);
    }

    /// <summary>
    /// KH: 带产品描述
    /// </summary>
    private MemoryStream BuildKhBills(RetailOrderDto model)
    {
        List<KhBillRow> rows = [];

        for (int i = 0; i < (int)model.QtyR; i++)
        {
            rows.Add(
                new KhBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeR,
                    Description = model.SalesSpuDescriptionR ?? string.Empty,
                    Sph = model.SphR,
                    Cyl = model.CylR,
                    Axis = model.AxisR ?? 0,
                    EyeType = model.QtyR == 2 ? "RL" : "R",
                }
            );
        }

        for (int i = 0; i < (int)model.QtyL; i++)
        {
            rows.Add(
                new KhBillRow
                {
                    CustomerOrderNumber = model.CustomerOrderNumber,
                    MirrorSpecies = model.SalesSpuCodeL,
                    Description = model.SalesSpuDescriptionL ?? string.Empty,
                    Sph = model.SphL,
                    Cyl = model.CylL,
                    Axis = model.AxisL ?? 0,
                    EyeType = model.QtyL == 2 ? "RL" : "L",
                }
            );
        }

        return _fastReportRenderer.Render("KhBill", rows);
    }

    /// <summary>
    /// 生成日期码: 年份码 + 月份码
    /// </summary>
    private static string BuildDateCode(DateTime createdOn)
    {
        return YearCodeFromYear(createdOn.Year) + MonthCodeFromMonth(createdOn.Month);
    }

    /// <summary>
    /// 年份码(按 year % 10 映射)
    /// </summary>
    private static string YearCodeFromYear(int year)
    {
        return (year % 10) switch
        {
            0 => "C",
            1 => "H",
            2 => "I",
            3 => "K",
            4 => "L",
            5 => "P",
            6 => "Q",
            7 => "R",
            8 => "T",
            9 => "U",
            _ => "C",
        };
    }

    /// <summary>
    /// 月份码(非法月份抛 BusinessException)
    /// </summary>
    private static string MonthCodeFromMonth(int month)
    {
        return month switch
        {
            1 => "A",
            2 => "B",
            3 => "D",
            4 => "E",
            5 => "F",
            6 => "G",
            7 => "J",
            8 => "M",
            9 => "N",
            10 => "O",
            11 => "S",
            12 => "W",
            _ => throw new UserFriendlyException($"非法月份: {month}"),
        };
    }

    /// <summary>
    /// 度数文本: +/-NNN-NNN
    /// </summary>
    private static string FormatDegrees(int sph, int cyl)
    {
        string sphSign = sph > 0 ? "+" : "-";
        return sphSign + Math.Abs(sph).ToString("000") + "-" + Math.Abs(cyl).ToString("000");
    }
}
