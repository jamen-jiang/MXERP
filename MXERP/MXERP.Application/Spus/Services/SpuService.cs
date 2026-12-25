using MXERP.Application.Attributes.Queries;
using MXERP.Application.Common.Excel;
using MXERP.Application.Spus.Commands;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.Spus.Services;

/// <summary>
/// 产品服务: 导入
/// </summary>
/// <remarks>
/// 对应 Java 侧 SpuService.importFile。EAV 属性列由 ExcelAttributeColumns 按属性表 Spu 范围展开,
/// 服务只负责把行对象转成命令。
/// </remarks>
[ScopedService]
public sealed class SpuService
{
    private const int FirstDataRowNumber = 2;

    private readonly ICommandBus _commandBus;
    private readonly IExcelReader _excelReader;
    private readonly IAttributeQueryService _attributeQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelReader">Excel 读写端口</param>
    /// <param name="attributeQueryService">属性查询服务</param>
    public SpuService(ICommandBus commandBus, IExcelReader excelReader, IAttributeQueryService attributeQueryService)
    {
        _commandBus = commandBus;
        _excelReader = excelReader;
        _attributeQueryService = attributeQueryService;
    }

    /// <summary>
    /// 导入产品
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stream">Excel 内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<List<OperationResultDto>> ImportFileAsync(string productType, Stream stream, CancellationToken cancellationToken = default)
    {
        if (productType.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("产品类型不能为空!");
        }

        List<AttributeDto> attributes = await _attributeQueryService.GetListByProductTypeAndEntityTypeAsync(
            productType,
            EntityTypeEnum.Spu,
            cancellationToken);
        List<SpuImportFormat> rows = _excelReader.Read<SpuImportFormat>(stream, attributes.ToExcelColumns());

        List<OperationResultDto> results = [];
        for (int index = 0; index < rows.Count; index++)
        {
            int rowNumber = FirstDataRowNumber + index;
            SpuImportFormat row = rows[index];

            try
            {
                await _commandBus.SendAsync(
                    new ImportSpuCommand(
                        productType,
                        row.Group,
                        row.SupplierCode,
                        row.BrandCode,
                        row.Code,
                        row.Name,
                        row.Description,
                        row.PurchasePrice,
                        row.CurrencyCode,
                        row.UnitCode,
                        row.TaxRateCode,
                        row.Moq,
                        row.Remark,
                        row.Attributes.Count == 0 ? null : new SortedDictionary<string, object?>(row.Attributes, StringComparer.Ordinal),
                        SplitCompanyCodes(row.CompanyCodes)),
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

    private static List<string>? SplitCompanyCodes(string? companyCodes)
    {
        if (companyCodes.IsNullOrWhiteSpace())
        {
            return null;
        }

        List<string> codes = [.. companyCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
        return codes.Count == 0 ? null : codes;
    }
}
