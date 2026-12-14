using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Commands;

/// <summary>
/// 销售预测产品行入参
/// </summary>
public sealed class SalesForecastItemPayload
{
    public string SalesCode { get; set; } = string.Empty;
    public string SalesName { get; set; } = string.Empty;
    public string BrandCode { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public double Month1Qty { get; set; }
    public double Month2Qty { get; set; }
    public double Month3Qty { get; set; }
    public double Month4Qty { get; set; }
    public double Month5Qty { get; set; }
    public double Month6Qty { get; set; }
}

/// <summary>
/// 添加销售预测
/// </summary>
public class AddSalesForecastCommand : ICommand<long>
{
    public DateTime LaunchDate { get; set; }
    public long CustomerId { get; set; }
    public string? ProjectName { get; set; }
    public string SalesRegion { get; set; } = string.Empty;
    public string Salesperson { get; set; } = string.Empty;
    public List<SalesForecastItemPayload> Items { get; set; } = [];
}

/// <summary>
/// 添加销售预测处理器
/// </summary>
[TransientService]
public sealed class AddSalesForecastCommandHandler : ICommandHandler<AddSalesForecastCommand, long>
{
    private readonly ISalesForecastRepository _repository;
    private readonly ISerialNumberGenerator _serialNumberGenerator;

    public AddSalesForecastCommandHandler(ISalesForecastRepository repository, ISerialNumberGenerator serialNumberGenerator)
    {
        _repository = repository;
        _serialNumberGenerator = serialNumberGenerator;
    }

    public async Task<long> HandleAsync(AddSalesForecastCommand command, CancellationToken cancellationToken)
    {
        var model = new SalesForecast(
            string.Empty,
            command.LaunchDate,
            command.CustomerId,
            command.ProjectName,
            command.SalesRegion,
            command.Salesperson);

        model.AssignNumber(await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken));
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

/// <summary>
/// 修改销售预测
/// </summary>
public sealed class ModifySalesForecastCommand : AddSalesForecastCommand
{
    public long Id { get; set; }
}

/// <summary>
/// 修改销售预测处理器
/// </summary>
[TransientService]
public sealed class ModifySalesForecastCommandHandler : ICommandHandler<ModifySalesForecastCommand, long>
{
    private readonly ISalesForecastRepository _repository;

    public ModifySalesForecastCommandHandler(ISalesForecastRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.Id")]
    public async Task<long> HandleAsync(ModifySalesForecastCommand command, CancellationToken cancellationToken)
    {
        SalesForecast model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.Id}不存在!");

        model.Update(command.LaunchDate, command.CustomerId, command.ProjectName, command.SalesRegion, command.Salesperson);
        model.RemoveAllItems();
        AddSalesForecastCommandHandler.AddItems(model, command.Items);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}

/// <summary>
/// 提交销售预测
/// </summary>
public sealed class CommitSalesForecastCommand(long id) : ICommand
{
    public long Id { get; } = id;
}

/// <summary>
/// 提交销售预测处理器
/// </summary>
[TransientService]
public sealed class CommitSalesForecastCommandHandler : ICommandHandler<CommitSalesForecastCommand>
{
    private readonly ISalesForecastRepository _repository;

    public CommitSalesForecastCommandHandler(ISalesForecastRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.Id")]
    public async Task HandleAsync(CommitSalesForecastCommand command, CancellationToken cancellationToken)
    {
        SalesForecast model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.Id}不存在!");
        model.Commit();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}

/// <summary>
/// 取消销售预测
/// </summary>
public sealed class CancelSalesForecastCommand(long id) : ICommand
{
    public long Id { get; } = id;
}

/// <summary>
/// 取消销售预测处理器
/// </summary>
[TransientService]
public sealed class CancelSalesForecastCommandHandler : ICommandHandler<CancelSalesForecastCommand>
{
    private readonly ISalesForecastRepository _repository;

    public CancelSalesForecastCommandHandler(ISalesForecastRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.Id")]
    public async Task HandleAsync(CancelSalesForecastCommand command, CancellationToken cancellationToken)
    {
        SalesForecast model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.Id}不存在!");
        model.Cancel();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}

/// <summary>
/// 删除销售预测
/// </summary>
public sealed class RemoveSalesForecastCommand(long id) : ICommand
{
    public long Id { get; } = id;
}

/// <summary>
/// 删除销售预测处理器
/// </summary>
[TransientService]
public sealed class RemoveSalesForecastCommandHandler : ICommandHandler<RemoveSalesForecastCommand>
{
    private readonly ISalesForecastRepository _repository;

    public RemoveSalesForecastCommandHandler(ISalesForecastRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SalesForecast, "command.Id")]
    public async Task HandleAsync(RemoveSalesForecastCommand command, CancellationToken cancellationToken)
    {
        SalesForecast model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.Id}不存在!");
        if (model.Status != nameof(SalesForecastStatusEnum.Pending))
        {
            throw new UserFriendlyException("只有待提交的销售预测才能删除!");
        }

        await _repository.DeleteAsync(model, autoSave: true, cancellationToken);
    }
}