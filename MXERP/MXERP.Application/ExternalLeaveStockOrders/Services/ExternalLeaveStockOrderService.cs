using System.Text;
using MXERP.Application.ExternalLeaveStockOrders.Commands;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Services;

/// <summary>
/// 外部出库单应用服务(对应 Java ExternalLeaveStockOrderService)
/// </summary>
/// <remarks>
/// 导入用双行表头, 逐行发送 ImportExternalLeaveStockOrderCommand, 汇总成功/失败信息后一次性提示。
/// </remarks>
[ScopedService]
public sealed class ExternalLeaveStockOrderService
{
    /// <summary>
    /// 表头行数
    /// </summary>
    public const int HeaderRowCount = 2;

    /// <summary>
    /// 首个数据行号
    /// </summary>
    public const int FirstDataRowNumber = 3;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 访问器</param>
    public ExternalLeaveStockOrderService(ICommandBus commandBus, IExcelAccessor excelAccessor)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
    }

    /// <summary>
    /// 导入外部出库单
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stream">导入文件流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportFileAsync(string? productType, Stream stream, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productType))
        {
            throw new ApiException("产品类型不能为空!");
        }

        List<ExternalLeaveStockOrderImportFormat> rows = _excelAccessor.ReadExcel<ExternalLeaveStockOrderImportFormat>(stream, HeaderRowCount);

        StringBuilder message = new();
        int rowNumber = FirstDataRowNumber;

        foreach (ExternalLeaveStockOrderImportFormat row in rows)
        {
            try
            {
                await _commandBus.SendAsync(
                    new ImportExternalLeaveStockOrderCommand(
                        productType!,
                        row.StoreCode ?? string.Empty,
                        row.CustomerOrderNumber ?? string.Empty,
                        row.CustomerPONumber,
                        row.SalesSpuCode ?? string.Empty,
                        row.OrderQty ?? 0,
                        row.Qty ?? 0,
                        IsYes(row.SongCangKu),
                        IsYes(row.FaLiao),
                        IsYes(row.KouZhang),
                        IsYes(row.SongBaoZhuang),
                        IsYes(row.Etc),
                        IsYes(row.DaMai),
                        IsYes(row.HuangYou),
                        IsYes(row.DaYinTiaoMa),
                        IsYes(row.HuanJingDai),
                        IsYes(row.TieBeiTie),
                        IsYes(row.DaBao),
                        IsYes(row.ZhuangXiangMingXi),
                        IsYes(row.ChuHuoJianCha),
                        IsYes(row.FengXiang),
                        row.OrderOn ?? DateTime.Now,
                        row.DeliveryOn,
                        row.Remark),
                    cancellationToken);

                message.Append("第" + rowNumber + "行:导入成功!\n");
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.Append("第" + rowNumber + "行:" + exception.Message + "\n");
            }

            rowNumber++;
        }

        if (message.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, message.ToString().TrimEnd());
        }
    }

    /// <summary>
    /// 按 Java 的 "Y".equalsIgnoreCase 判定标志
    /// </summary>
    /// <param name="value">单元格值</param>
    /// <returns>是否勾选</returns>
    private static bool IsYes(string? value)
    {
        return !string.IsNullOrWhiteSpace(value) && string.Equals(value.Trim(), "Y", StringComparison.OrdinalIgnoreCase);
    }
}
