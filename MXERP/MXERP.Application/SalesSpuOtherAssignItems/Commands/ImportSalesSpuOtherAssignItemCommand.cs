using MXERP.Domain.SalesSpuOtherAssignItems;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpuOtherAssignItems.Commands;

/// <summary>
/// 导入销售产品其他分配项命令
/// </summary>
public sealed class ImportSalesSpuOtherAssignItemCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyCode">公司代码</param>
    /// <param name="salesSpuCode">销售产品代码</param>
    /// <param name="coating">焗色</param>
    /// <param name="spuCode">产品代码</param>
    /// <param name="warehouseCode">仓库代码</param>
    public ImportSalesSpuOtherAssignItemCommand(string companyCode, string salesSpuCode, string coating, string spuCode, string warehouseCode)
    {
        CompanyCode = companyCode;
        SalesSpuCode = salesSpuCode;
        Coating = coating;
        SpuCode = spuCode;
        WarehouseCode = warehouseCode;
    }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; private set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string SalesSpuCode { get; private set; }

    /// <summary>
    /// 焗色
    /// </summary>
    public string Coating { get; private set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string SpuCode { get; private set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string WarehouseCode { get; private set; }
}

/// <summary>
/// 导入销售产品其他分配项命令处理器
/// </summary>
[TransientService]
public sealed class ImportSalesSpuOtherAssignItemCommandHandler : ICommandHandler<ImportSalesSpuOtherAssignItemCommand>
{
    private readonly ISalesSpuOtherAssignItemDomainService _domainService;
    private readonly ISalesSpuOtherAssignItemRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">销售产品其他分配项领域服务</param>
    /// <param name="repository">销售产品其他分配项仓储</param>
    public ImportSalesSpuOtherAssignItemCommandHandler(ISalesSpuOtherAssignItemDomainService domainService, ISalesSpuOtherAssignItemRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportSalesSpuOtherAssignItemCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        SalesSpuOtherAssignItem model = await _domainService.ImportGenerateAsync(command.CompanyCode, command.SalesSpuCode, command.Coating, command.SpuCode, command.WarehouseCode, cancellationToken);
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
