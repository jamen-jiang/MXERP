using System.Text;
using MXERP.Application.SpuBrands.Commands;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.SpuBrands.Services;

/// <summary>
/// 产品品牌服务
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class SpuBrandService
{
    private const int FirstDataRowNumber = 2;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写访问器</param>
    public SpuBrandService(ICommandBus commandBus, IExcelAccessor excelAccessor)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
    }

    /// <summary>
    /// 导入产品品牌
    /// </summary>
    /// <param name="stream">Excel 文件流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<List<OperationResultDto>> ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<SpuBrandImportFormat> formats = _excelAccessor.ReadExcel<SpuBrandImportFormat>(stream);

        List<OperationResultDto> results = [];
        for (int index = 0; index < formats.Count; index++)
        {
            SpuBrandImportFormat format = formats[index];
            int rowNumber = FirstDataRowNumber + index;
            try
            {
                await _commandBus.SendAsync(
                    new ImportSpuBrandCommand(format.Code, format.Name, format.Remark),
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
