using System.Text;
using MXERP.Application.Stores.Commands;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.Stores.Services;

/// <summary>
/// 门店导入编排: 与 Java 侧 StoreService 一致 —— 逐行下发导入命令, 把每行结果拼成一段提示
/// <para>Java 版的行为是「只要有行就抛 FAIL_APP_SHOW_TIP 把整份结果展示出来」, 这里原样保留, 前端据此弹明细。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class StoreService
{
    /// <summary>
    /// 第一条数据在 Excel 里的行号(1 起算, 便于给用户报「第N行」)
    /// </summary>
    public const int FirstDataRowNumber = 2;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public StoreService(ICommandBus commandBus, IExcelAccessor excelAccessor)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="stream">上传的文件内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>表示导入过程的任务</returns>
    public async Task<List<OperationResultDto>> ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<StoreImportFormat> rows = _excelAccessor.ReadExcel<StoreImportFormat>(stream);

        List<OperationResultDto> results = [];

        for (int index = 0; index < rows.Count; index++)
        {
            StoreImportFormat row = rows[index];
            int rowNumber = FirstDataRowNumber + index;

            try
            {
                await _commandBus.SendAsync(
                    new ImportStoreCommand(
                        row.CompanyCode ?? string.Empty,
                        row.Code ?? string.Empty,
                        row.Name ?? string.Empty,
                        row.ShortName,
                        row.Number,
                        row.InvoiceTitle,
                        row.Telephone,
                        row.Fax,
                        row.Email,
                        row.CityCode,
                        row.CityName,
                        row.AreaCode,
                        row.PostCode,
                        row.LogisticsCode,
                        row.LogisticsName,
                        row.Signer,
                        row.ConvertCode,
                        row.Address,
                        row.BillingAddress
                    ),
                    cancellationToken
                );

                results.Add(OperationResultDto.Success($"第{rowNumber}行:导入成功!"));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                results.Add(OperationResultDto.Failure($"第{rowNumber}行:{exception.Message}"));
            }
        }

        return results;
    }
}
