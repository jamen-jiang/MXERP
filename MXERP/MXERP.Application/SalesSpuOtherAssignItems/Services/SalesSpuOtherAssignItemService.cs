using System.Text;
using MXERP.Application.SalesSpuOtherAssignItems.Commands;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpuOtherAssignItems.Services;

/// <summary>
/// 销售产品其他分配项服务
/// </summary>
[ScopedService]
public sealed class SalesSpuOtherAssignItemService
{
    private const int HeaderRowCount = 2;
    private const int FirstDataRowNumber = 3;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写访问器</param>
    public SalesSpuOtherAssignItemService(ICommandBus commandBus, IExcelAccessor excelAccessor)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
    }

    /// <summary>
    /// 导入销售产品其他分配项
    /// </summary>
    /// <param name="stream">Excel 文件流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<SalesSpuOtherAssignItemImportFormat> formats = _excelAccessor.ReadExcel<SalesSpuOtherAssignItemImportFormat>(stream, HeaderRowCount);

        StringBuilder message = new StringBuilder();
        for (int index = 0; index < formats.Count; index++)
        {
            SalesSpuOtherAssignItemImportFormat format = formats[index];
            int rowNumber = FirstDataRowNumber + index;
            try
            {
                await _commandBus.SendAsync(new ImportSalesSpuOtherAssignItemCommand(format.CompanyCode ?? string.Empty, format.SalesSpuCode ?? string.Empty, format.Coating ?? string.Empty, format.SpuCode ?? string.Empty, format.WarehouseCode ?? string.Empty), cancellationToken);
                message.Append("第").Append(rowNumber).Append("行:导入成功!").Append('\n');
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.Append("第").Append(rowNumber).Append("行:").Append(exception.Message).Append('\n');
            }
        }

        string result = message.ToString().TrimEnd('\n');
        if (result.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, result);
        }
    }
}
