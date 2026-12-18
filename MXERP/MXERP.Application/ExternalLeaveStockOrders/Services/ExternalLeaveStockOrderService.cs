using System.Text;
using MXERP.Application.ExternalLeaveStockOrders.Commands;
using MXERP.Common.Responses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Services;

/// <summary>
/// 外部出库单应用服务(对应 Java ExternalLeaveStockOrderService)
/// </summary>
/// <remarks>
/// 导入用单行表头, 逐行发送 ImportExternalLeaveStockOrderCommand, 汇总成功/失败信息后一次性提示。
/// </remarks>
[ScopedService]
public sealed class ExternalLeaveStockOrderService
{
    /// <summary>
    /// 首个数据行号
    /// </summary>
    public const int FirstDataRowNumber = 2;

    private readonly ICommandBus _commandBus;
    private readonly IExcelReader _excelReader;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelReader">Excel 访问器</param>
    public ExternalLeaveStockOrderService(ICommandBus commandBus, IExcelReader excelReader)
    {
        _commandBus = commandBus;
        _excelReader = excelReader;
    }

    /// <summary>
    /// 导入外部出库单
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stream">导入文件流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<List<OperationResultDto>> ImportFileAsync(
        string? productType,
        Stream stream,
        CancellationToken cancellationToken = default
    )
    {
        if (productType.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("产品类型不能为空!");
        }

        List<ExternalLeaveStockOrderImportFormat> rows =
            _excelReader.Read<ExternalLeaveStockOrderImportFormat>(stream);

        List<OperationResultDto> results = [];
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
                        row.OrderOn,
                        row.DeliveryOn,
                        row.Remark
                    ),
                    cancellationToken
                );

                results.Add(OperationResultDto.Success("第" + rowNumber + "行:导入成功!"));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                results.Add(
                    OperationResultDto.Failure("第" + rowNumber + "行:" + exception.Message)
                );
            }

            rowNumber++;
        }

        return results;
    }

    /// <summary>
    /// 按 Java 的 "Y".equalsIgnoreCase 判定标志
    /// </summary>
    /// <param name="value">单元格值</param>
    /// <returns>是否勾选</returns>
    private static bool IsYes(string? value)
    {
        return !value.IsNullOrWhiteSpace()
            && string.Equals(value.Trim(), "Y", StringComparison.OrdinalIgnoreCase);
    }
}
