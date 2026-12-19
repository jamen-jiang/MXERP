using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Commands;

/// <summary>
/// 添加销售预测
/// </summary>
public class AddSalesForecastCommand : ICommand<long>
{

    public AddSalesForecastCommand(
        DateTime launchTime,
        long departmentId,
        long customerId,
        string? projectName,
        string salesRegion,
        List<SalesForecastItemPayload> items
    )
    {
        LaunchTime = launchTime;
        DepartmentId = departmentId;
        CustomerId = customerId;
        ProjectName = projectName;
        SalesRegion = salesRegion;
        Items = items;
    }
    /// <summary>
    /// 上市时间
    /// </summary>
    public DateTime LaunchTime { get; private set; }
    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; private set; }
    /// <summary>
    /// 客户组Id
    /// </summary>
    public long CustomerId { get; private set; }
    /// <summary>
    /// 项目名称
    /// </summary>
    public string? ProjectName { get; private set; }
    /// <summary>
    /// 销售区域
    /// </summary>
    public string SalesRegion { get; private set; } = string.Empty;
    /// <summary>
    /// 明细列表
    /// </summary>
    public List<SalesForecastItemPayload> Items { get; private set; } = [];
}

/// <summary>
/// 添加销售预测处理器
/// </summary>
[TransientService]
public sealed class AddSalesForecastCommandHandler : ICommandHandler<AddSalesForecastCommand, long>
{
    private readonly ISalesForecastRepository _repository;
    private readonly SalesForecastDomainService _salesForecastDomainService;

    public AddSalesForecastCommandHandler(
        ISalesForecastRepository repository,
        SalesForecastDomainService salesForecastDomainService)
    {
        _repository = repository;
        _salesForecastDomainService = salesForecastDomainService;
    }

    public async Task<long> HandleAsync(AddSalesForecastCommand command, CancellationToken cancellationToken)
    {
        SalesForecast model = await _salesForecastDomainService.CreateAsync(
            command.DepartmentId,
            command.CustomerId,
            command.ProjectName,
            command.SalesRegion,
            command.LaunchTime,
            cancellationToken);
        List<SalesForecastItemData> salesForecastItems = command.Items
            .Select(x => new SalesForecastItemData(
                x.SalesCode,
                x.SalesName,
                x.BrandCode,
                x.Type,
                x.Month1Qty,
                x.Month2Qty,
                x.Month3Qty,
                x.Month4Qty,
                x.Month5Qty,
                x.Month6Qty))
            .ToList();

        _salesForecastDomainService.SyncSalesForecastItems(model, salesForecastItems);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
