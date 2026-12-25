using MXERP.Application.Attributes.Queries;
using MXERP.Application.SpecAttributes.Queries;
using MXERP.Application.Common.Commands;
using MXERP.Application.Common.Excel;
using MXERP.Application.Skus.Commands;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.Skus.Services;

/// <summary>
/// SKU服务: 导入
/// </summary>
/// <remarks>
/// 对应 Java 侧 SkuService.importFile。属性列由 ExcelAttributeColumns 按产品类型的属性 + 规格属性展开,
/// 服务只负责把行对象转成命令。
/// </remarks>
[ScopedService]
public sealed class SkuService
{
    private const int FirstDataRowNumber = 2;

    private readonly ICommandBus _commandBus;
    private readonly IExcelReader _excelReader;
    private readonly IAttributeQueryService _attributeQueryService;
    private readonly ISpecAttributeQueryService _specAttributeQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelReader">Excel 读写端口</param>
    /// <param name="attributeQueryService">属性查询服务</param>
    /// <param name="specAttributeQueryService">规格属性查询服务</param>
    public SkuService(
        ICommandBus commandBus,
        IExcelReader excelReader,
        IAttributeQueryService attributeQueryService,
        ISpecAttributeQueryService specAttributeQueryService)
    {
        _commandBus = commandBus;
        _excelReader = excelReader;
        _attributeQueryService = attributeQueryService;
        _specAttributeQueryService = specAttributeQueryService;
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

        if (productType.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("产品类型不能为空!");
        }

        List<AttributeDto> attributes = await _attributeQueryService.GetListByProductTypeAndEntityTypeAsync(
            productType,
            EntityTypeEnum.Sku,
            cancellationToken);
        List<SpecAttributeDto> specAttributeDtos = await _specAttributeQueryService.GetListByProductTypeAsync(
            productType,
            cancellationToken);
        List<SkuImportFormat> rows = _excelReader.Read<SkuImportFormat>(stream, specAttributeDtos.ToExcelColumns(attributes));

        List<OperationResultDto> results = [];
        for (int index = 0; index < rows.Count; index++)
        {
            int rowNumber = FirstDataRowNumber + index;
            SkuImportFormat row = rows[index];

            try
            {
                SpecAttributesPayload? specAttributes = SpecAttributesPayload.FromAttributes(row.Attributes, out Dictionary<string, object?> otherAttributes);
                await _commandBus.SendAsync(
                    new ImportSkuCommand(
                        productType,
                        row.SpuCode,
                        row.Opc,
                        row.PurchasePrice,
                        row.CurrencyCode,
                        row.UnitCode,
                        row.TaxRateCode,
                        row.Moq,
                        specAttributes,
                        otherAttributes.Count == 0 ? null : otherAttributes),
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
