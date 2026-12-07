using MXERP.Application.Common.Excel;
using MXERP.Application.Skus.Commands;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.Skus.Services;

/// <summary>
/// SKU服务: 导入
/// </summary>
/// <remarks>
/// 对应 Java 侧 SkuService.importFile。EAV 属性列由 IExcelAccessor 按属性表 Sku 范围展开,
/// 服务只负责把行对象转成命令。
/// </remarks>
[ScopedService]
public sealed class SkuService
{
    private const int FirstDataRowNumber = 2;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public SkuService(ICommandBus commandBus, IExcelAccessor excelAccessor)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
    }

    /// <summary>
    /// 导入SKU
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stream">Excel 内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<List<OperationResultDto>> ImportFileAsync(string? productType, Stream? stream, CancellationToken cancellationToken = default)
    {
        if (stream is null || stream == Stream.Null)
        {
            throw new UserFriendlyException("文件不能为空!");
        }

        if (string.IsNullOrWhiteSpace(productType))
        {
            throw new UserFriendlyException("产品类型不能为空!");
        }

        List<SkuImportFormat> rows = await _excelAccessor.ReadExcelAsync<SkuImportFormat>(
            stream,
            productType,
            AttributeScopeEnum.Sku,
            cancellationToken);

        List<OperationResultDto> results = [];
        for (int index = 0; index < rows.Count; index++)
        {
            int rowNumber = FirstDataRowNumber + index;
            SkuImportFormat row = rows[index];

            try
            {
                await _commandBus.SendAsync(
                    new ImportSkuCommand(
                        productType,
                        row.SpuCode ?? string.Empty,
                        row.Opc,
                        row.PurchasePrice,
                        row.CurrencyCode,
                        row.UnitCode,
                        row.TaxRateCode,
                        row.Moq,
                        row.Attributes.Count == 0 ? null : new Dictionary<string, object?>(row.Attributes, StringComparer.Ordinal)),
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
