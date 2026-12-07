using MXERP.Application.Common.Excel;
using MXERP.Application.TaxRates.Commands;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.TaxRates.Services;

/// <summary>
/// 税率导入编排: 逐行下发导入命令, 每行结果收进 results 交给前端弹明细
/// </summary>
[ScopedService]
public sealed class TaxRateService
{
    /// <summary>
    /// 第一条数据在 Excel 里的行号(单行表头, 数据从第 2 行开始, 1 起算便于报「第N行」)
    /// </summary>
    public const int FirstDataRowNumber = 2;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public TaxRateService(ICommandBus commandBus, IExcelAccessor excelAccessor)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="stream">上传的文件内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>每行的导入结果</returns>
    public async Task<List<OperationResultDto>> ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<TaxRateImportFormat> rows = _excelAccessor.ReadExcel<TaxRateImportFormat>(stream);

        List<OperationResultDto> results = [];

        for (int index = 0; index < rows.Count; index++)
        {
            TaxRateImportFormat row = rows[index];
            int rowNumber = FirstDataRowNumber + index;

            try
            {
                await _commandBus.SendAsync(
                    new ImportTaxRateCommand(
                        row.Code ?? string.Empty,
                        row.Name ?? string.Empty,
                        row.Rate,
                        row.Sort,
                        row.Remark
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
