using MXERP.Application.Common.Commands;
using MXERP.Domain.CustomerGroups;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Commands;

/// <summary>
/// 导入销售SKU命令
/// </summary>
public sealed class ImportSalesSkuCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="customerGroupCode">客户组代码</param>
    /// <param name="salesSpuCode">销售产品代码</param>
    /// <param name="opc">Opc</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    public ImportSalesSkuCommand(string productType, string customerGroupCode, string salesSpuCode, string? opc, SpecAttributesPayload? specAttributes, Dictionary<string, object?>? otherAttributes)
    {
        ProductType = productType;
        CustomerGroupCode = customerGroupCode;
        SalesSpuCode = salesSpuCode;
        Opc = opc;
        SpecAttributes = specAttributes;
        OtherAttributes = otherAttributes;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; } = string.Empty;

    /// <summary>
    /// 客户组代码
    /// </summary>
    public string CustomerGroupCode { get; private set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string SalesSpuCode { get; private set; } = string.Empty;

    /// <summary>
    /// Opc
    /// </summary>
    public string? Opc { get; private set; }

    /// <summary>
    /// 关键属性
    /// </summary>
    public SpecAttributesPayload? SpecAttributes { get; private set; }

    /// <summary>
    /// 非关键属性
    /// </summary>
    public Dictionary<string, object?>? OtherAttributes { get; private set; }
}

/// <summary>
/// 导入销售SKU命令处理器
/// </summary>
[TransientService]
public sealed class ImportSalesSkuCommandHandler : ICommandHandler<ImportSalesSkuCommand>
{
    private readonly ICustomerGroupRepository _customerGroupRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly SalesSkuDomainService _domainService;
    private readonly ISalesSkuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="customerGroupRepository">客户组仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="domainService">销售SKU领域服务</param>
    /// <param name="repository">销售SKU仓储</param>
    public ImportSalesSkuCommandHandler(
        ICustomerGroupRepository customerGroupRepository,
        ISalesSpuRepository salesSpuRepository,
        SalesSkuDomainService domainService,
        ISalesSkuRepository repository)
    {
        _customerGroupRepository = customerGroupRepository;
        _salesSpuRepository = salesSpuRepository;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportSalesSkuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new System.Text.StringBuilder();

        CustomerGroup? customerGroup = await _customerGroupRepository.GetByCodeAsync(command.CustomerGroupCode, cancellationToken);
        SalesSpu? salesSpu = null;
        if (customerGroup is null)
        {
            errors.Append("客户组").Append(command.CustomerGroupCode).Append("不存在,");
        }
        else
        {
            salesSpu = await _salesSpuRepository.GetByProductTypeAndCustomerGroupIdAndCodeAsync(
                command.ProductType,
                customerGroup.Id,
                command.SalesSpuCode,
                cancellationToken);

            if (salesSpu is null)
            {
                errors.Append("客户组").Append(command.CustomerGroupCode)
                    .Append("销售产品").Append(command.SalesSpuCode).Append("不存在,");
            }
        }

        if (errors.Length > 0)
        {
            throw new UserFriendlyException(errors.ToString().Trim(','));
        }

        SalesSku model = await _domainService.ImportGenerateAsync(
            command.ProductType,
            salesSpu!.Id,
            command.Opc,
            command.SpecAttributes?.ToValueObject(),
            AttributeValueNormalizer.Normalize(command.OtherAttributes),
            cancellationToken);

        if (model.Id == 0)
        {
            await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }
}
