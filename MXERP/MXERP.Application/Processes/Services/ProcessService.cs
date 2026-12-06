using System.Text;
using MXERP.Application.Processes.Commands;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.Processes.Services;

/// <summary>
/// 工序服务: 只负责 Excel 导入的逐行编排, 与 Java 侧 ProcessService 一一对应
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class ProcessService
{
    /// <summary>
    /// 首个数据行行号(用于拼提示信息)
    /// </summary>
    public const int FirstDataRowNumber = 2;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ProcessService(ICommandBus commandBus, IExcelAccessor excelAccessor)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
    }

    /// <summary>
    /// 导入工序: 逐行发送导入命令, 每行结果汇总后整体抛成 AppShowTip(与 Java 一致)
    /// </summary>
    /// <param name="stream">Excel 文件流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<List<OperationResultDto>> ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<ProcessImportFormat> formats = _excelAccessor.ReadExcel<ProcessImportFormat>(stream);
        List<OperationResultDto> results = [];

        for (int index = 0; index < formats.Count; index++)
        {
            int rowNumber = FirstDataRowNumber + index;
            ProcessImportFormat format = formats[index];

            try
            {
                await _commandBus.SendAsync(
                    new ImportProcessCommand(
                        format.Type,
                        format.Code,
                        format.Name,
                        format.Price,
                        format.Cost,
                        format.IsCFUsable,
                        format.IsKCUsable,
                        format.Remark),
                    cancellationToken);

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
