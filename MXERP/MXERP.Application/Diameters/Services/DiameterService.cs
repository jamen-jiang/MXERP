using System.Text;
using MXERP.Application.Diameters.Commands;
using MXERP.Common.Consts;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Services;

/// <summary>
/// 直径应用服务: 对应 Java 侧 DiameterService
/// </summary>
/// <remarks>只做 Excel 解析与逐行下发命令, 业务规则全在领域层与命令处理器里。</remarks>
[ScopedService]
public sealed class DiameterService
{
    private const int HeaderRowCount = 2;
    private const int FirstDataRowNumber = 3;

    private readonly IExcelAccessor _excelAccessor;
    private readonly ICommandBus _commandBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 访问器</param>
    /// <param name="commandBus">命令总线</param>
    public DiameterService(IExcelAccessor excelAccessor, ICommandBus commandBus)
    {
        _excelAccessor = excelAccessor;
        _commandBus = commandBus;
    }

    /// <summary>
    /// 导入直径
    /// </summary>
    /// <param name="stream">Excel 文件流</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>表示导入过程的任务</returns>
    public async Task ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        List<DiameterImportFormat> rows = _excelAccessor.ReadExcel<DiameterImportFormat>(stream, HeaderRowCount);

        StringBuilder message = new();
        int rowNumber = FirstDataRowNumber;

        foreach (DiameterImportFormat row in rows)
        {
            try
            {
                await _commandBus.SendAsync(new ImportDiameterCommand(row.Size, row.Color, row.Remark), cancellationToken);

                message.Append($"第{rowNumber}行:导入成功!");
            }
            catch (Exception exception)
            {
                // 与 Java 一致: 逐行收集结果, 全部跑完再统一抛出展示
                message.Append($"第{rowNumber}行:{exception.Message}");
            }

            rowNumber++;
        }

        if (message.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, message.ToString());
        }
    }
}
