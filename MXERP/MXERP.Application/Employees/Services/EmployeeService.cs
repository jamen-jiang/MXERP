using System.Text;
using MXERP.Application.Employees.Commands;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Employees.Services;

/// <summary>
/// 员工服务: 只负责 Excel 导入的逐行编排, 与 Java 侧 EmployeeService 一一对应
/// </summary>
[ScopedService]
public sealed class EmployeeService
{
    /// <summary>
    /// 表头行数(Java 侧 readExcel 跳过 2 行)
    /// </summary>
    public const int HeaderRowCount = 2;

    /// <summary>
    /// 首个数据行行号(用于拼提示信息)
    /// </summary>
    public const int FirstDataRowNumber = 3;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public EmployeeService(ICommandBus commandBus, IExcelAccessor excelAccessor)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
    }

    /// <summary>
    /// 导入员工: 逐行发送导入命令, 每行结果汇总后整体抛成 AppShowTip(与 Java 一致)
    /// </summary>
    /// <param name="stream">Excel 文件流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<EmployeeImportFormat> formats = _excelAccessor.ReadExcel<EmployeeImportFormat>(stream, HeaderRowCount);
        var message = new StringBuilder();

        for (int index = 0; index < formats.Count; index++)
        {
            int rowNumber = FirstDataRowNumber + index;
            EmployeeImportFormat format = formats[index];

            try
            {
                await _commandBus.SendAsync(
                    new ImportEmployeeCommand(
                        format.Number,
                        format.BarCode,
                        format.Name,
                        format.DepartmentCode,
                        format.Gender,
                        format.IsEnable,
                        format.Remark),
                    cancellationToken);

                message.Append($"第{rowNumber}行:导入成功!\n");
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.Append($"第{rowNumber}行:{exception.Message}\n");
            }
        }

        string detail = message.ToString().TrimEnd('\n');
        if (detail.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, detail);
        }
    }
}
