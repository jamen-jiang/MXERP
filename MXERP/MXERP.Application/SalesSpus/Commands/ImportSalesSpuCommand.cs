using Snow.DependencyInjection;
using System.Text;
using MXERP.Domain.Companies;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Warehouses;
using MXERP.Domain.WorkSteps;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Commands;

/// <summary>
/// 导入销售产品命令
/// </summary>
public sealed class ImportSalesSpuCommand : ICommand
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ImportSalesSpuCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="companyCode">公司代码</param>
    /// <param name="code">销售产品代码</param>
    /// <param name="name">销售产品名称</param>
    /// <param name="description">销售产品描述</param>
    /// <param name="bulkOrderPacketInfo">批量订单包装信息</param>
    /// <param name="retailOrderPacketInfo">散镜订单包装信息</param>
    /// <param name="attributes">属性值</param>
    /// <param name="workStepCodes">工序代码集合</param>
    /// <param name="salesSpuAssignItems">分配项列表</param>
    public ImportSalesSpuCommand(
        string productType,
        string companyCode,
        string code,
        string name,
        string? description,
        string? bulkOrderPacketInfo,
        string? retailOrderPacketInfo,
        SortedDictionary<string, object?>? attributes,
        List<string>? workStepCodes,
        List<ImportSalesSpuAssignItemPayload>? salesSpuAssignItems)
    {
        ProductType = productType;
        CompanyCode = companyCode;
        Code = code;
        Name = name;
        Description = description;
        BulkOrderPacketInfo = bulkOrderPacketInfo;
        RetailOrderPacketInfo = retailOrderPacketInfo;
        Attributes = attributes;
        WorkStepCodes = workStepCodes;
        SalesSpuAssignItems = salesSpuAssignItems;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 批量订单包装信息
    /// </summary>
    public string? BulkOrderPacketInfo { get; set; }

    /// <summary>
    /// 散镜订单包装信息
    /// </summary>
    public string? RetailOrderPacketInfo { get; set; }

    /// <summary>
    /// 属性值
    /// </summary>
    public SortedDictionary<string, object?>? Attributes { get; set; }

    /// <summary>
    /// 工序代码集合
    /// </summary>
    public List<string>? WorkStepCodes { get; set; }

    /// <summary>
    /// 分配项列表
    /// </summary>
    public List<ImportSalesSpuAssignItemPayload>? SalesSpuAssignItems { get; set; }
}

/// <summary>
/// 导入销售产品命令处理器
/// </summary>
[TransientService]
public sealed class ImportSalesSpuCommandHandler : ICommandHandler<ImportSalesSpuCommand>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ISpuRepository _spuRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IWorkStepRepository _workStepRepository;
    private readonly ISalesSpuDomainService _domainService;
    private readonly ISalesSpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    /// <param name="workStepRepository">工序仓储</param>
    /// <param name="domainService">销售产品领域服务</param>
    /// <param name="repository">销售产品仓储</param>
    public ImportSalesSpuCommandHandler(
        ICompanyRepository companyRepository,
        ISpuRepository spuRepository,
        IWarehouseRepository warehouseRepository,
        IWorkStepRepository workStepRepository,
        ISalesSpuDomainService domainService,
        ISalesSpuRepository repository)
    {
        _companyRepository = companyRepository;
        _spuRepository = spuRepository;
        _warehouseRepository = warehouseRepository;
        _workStepRepository = workStepRepository;
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportSalesSpuCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new StringBuilder();

        Company? company = await _companyRepository.GetByCodeAsync(command.CompanyCode, cancellationToken);
        if (company is null)
        {
            errors.Append("公司" + command.CompanyCode + "不存在,");
        }

        List<SalesSpuAssignItemData> assignItems = [];
        foreach (ImportSalesSpuAssignItemPayload item in command.SalesSpuAssignItems ?? [])
        {
            Spu? spu = await _spuRepository.GetByProductTypeAndCodeAsync(command.ProductType, item.SpuCode, cancellationToken);
            if (spu is null)
            {
                errors.Append("产品" + item.SpuCode + "不存在,");
            }

            Warehouse? warehouse = await _warehouseRepository.GetByCodeAsync(item.WarehouseCode, cancellationToken);
            if (warehouse is null)
            {
                errors.Append("仓库" + item.WarehouseCode + "不存在,");
            }

            if (spu is not null && warehouse is not null)
            {
                assignItems.Add(new SalesSpuAssignItemData(item.Sequence, spu.Id, warehouse.Id, item.IsPriorityCustomized));
            }
        }

        List<long> workStepIds = [];
        foreach (string workStepCode in command.WorkStepCodes ?? [])
        {
            WorkStep? workStep = await _workStepRepository.GetByCodeAsync(workStepCode, cancellationToken);
            if (workStep is null)
            {
                errors.Append("工序" + workStepCode + "不存在,");
                continue;
            }

            workStepIds.Add(workStep.Id);
        }

        if (errors.Length > 0)
        {
            throw new UserFriendlyException(errors.ToString().Trim(','));
        }

        SalesSpu model = await _domainService.ImportGenerateAsync(
            command.ProductType,
            company!.Id,
            command.Code,
            command.Name,
            command.Description,
            command.BulkOrderPacketInfo,
            command.RetailOrderPacketInfo,
            command.Attributes,
            workStepIds,
            assignItems,
            cancellationToken);

        if (model.Id == 0)
        {
            await _repository.InsertAsync(model, autoSave: true, cancellationToken);
            return;
        }

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
