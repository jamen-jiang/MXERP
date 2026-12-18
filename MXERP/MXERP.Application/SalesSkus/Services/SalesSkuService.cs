using MXERP.Application.Attributes.Queries;
using MXERP.Application.Common.Commands;
using MXERP.Application.Common.Excel;
using MXERP.Application.SalesSkus.Commands;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.SalesSkus.Services;

/// <summary>
/// 销售SKU服务: 导入
/// </summary>
/// <remarks>
/// 对应 Java 侧 SalesSkuService.importFile。EAV 属性列由 ExcelAttributeColumns 按属性表 SalesSku 范围展开,
/// 服务只负责把行对象转成命令。
/// </remarks>
[ScopedService]
public sealed class SalesSkuService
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
    public SalesSkuService(ICommandBus commandBus, IExcelReader excelReader, IAttributeQueryService attributeQueryService)
    {
        _commandBus = commandBus;
        _excelReader = excelReader;
        _attributeQueryService = attributeQueryService;
    }

    /// <summary>
    /// 导入销售SKU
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

        List<AttributeDto> attributes = await _attributeQueryService.GetListByProductTypeAndScopeAsync(
            productType,
            AttributeScopeEnum.SalesSku,
            cancellationToken);
        List<SalesSkuImportFormat> rows = _excelReader.Read<SalesSkuImportFormat>(stream, attributes.ToExcelColumns());

        List<OperationResultDto> results = [];
        for (int index = 0; index < rows.Count; index++)
        {
            int rowNumber = FirstDataRowNumber + index;
            SalesSkuImportFormat row = rows[index];

            try
            {
                HashSet<string> keyCodes = attributes.Where(x => x.IsKey).Select(x => x.Code).ToHashSet(StringComparer.Ordinal);
                SpecAttributesPayload? specAttributes = SpecAttributesPayload.FromAttributes(row.Attributes, keyCodes, out Dictionary<string, object?> otherAttributes);
                await _commandBus.SendAsync(
                    new ImportSalesSkuCommand(
                        productType,
                        row.CustomerGroupCode,
                        row.SalesSpuCode,
                        row.Opc,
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
