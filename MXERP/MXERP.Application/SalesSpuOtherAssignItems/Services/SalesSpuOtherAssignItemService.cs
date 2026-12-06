using System.Text;
using MXERP.Application.SalesSpuOtherAssignItems.Commands;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.SalesSpuOtherAssignItems.Services;

/// <summary>
/// 销售产品其他分配项服务
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class SalesSpuOtherAssignItemService
{
    private const int FirstDataRowNumber = 2;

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
    public async Task<List<OperationResultDto>> ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<SalesSpuOtherAssignItemImportFormat> formats = _excelAccessor.ReadExcel<SalesSpuOtherAssignItemImportFormat>(stream);

        List<OperationResultDto> results = [];
        for (int index = 0; index < formats.Count; index++)
        {
            SalesSpuOtherAssignItemImportFormat format = formats[index];
            int rowNumber = FirstDataRowNumber + index;
            try
            {
                await _commandBus.SendAsync(new ImportSalesSpuOtherAssignItemCommand(format.CompanyCode ?? string.Empty, format.SalesSpuCode ?? string.Empty, format.Coating ?? string.Empty, format.SpuCode ?? string.Empty, format.WarehouseCode ?? string.Empty), cancellationToken);
                results.Add(OperationResultDto.Success("第" + rowNumber + "行:导入成功!"));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                results.Add(OperationResultDto.Failure("第" + rowNumber + "行:" + exception.Message));
            }
        }

        return results;
    }
}
