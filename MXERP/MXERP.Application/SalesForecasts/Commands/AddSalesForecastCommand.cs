using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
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
    public DateTime LaunchTime { get; private set; }
    public long DepartmentId { get; private set; }
    public long CustomerId { get; private set; }
    public string? ProjectName { get; private set; }
    public string SalesRegion { get; private set; } = string.Empty;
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

    public AddSalesForecastCommandHandler(ISalesForecastRepository repository, SalesForecastDomainService salesForecastDomainService)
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
        AddItems(model, command.Items);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }

    internal static void AddItems(SalesForecast model, IEnumerable<SalesForecastItemPayload> items)
    {
        foreach (SalesForecastItemPayload item in items)
        {
            model.AddItem(
                item.SalesCode,
                item.SalesName,
                item.BrandCode,
                item.Type,
                item.Month1Qty,
                item.Month2Qty,
                item.Month3Qty,
                item.Month4Qty,
                item.Month5Qty,
                item.Month6Qty);
        }
    }
}
