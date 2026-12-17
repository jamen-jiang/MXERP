using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SemiProductRequisitions.Commands;

/// <summary>
/// 半成品备货申请规格行入参
/// </summary>
public sealed class SemiProductRequisitionItemSkuPayload
{
    public string SpuCode { get; set; } = string.Empty;
    public int Diameter { get; set; }
    public int Base { get; set; }
    public int Add { get; set; }
    public string? EyeType { get; set; }
    public long SupplierId { get; set; }
    public double Forecast { get; set; }
    public decimal Price { get; set; }
}

/// <summary>
/// 半成品备货申请明细行入参(按销售代码聚合)
/// </summary>
public sealed class SemiProductRequisitionItemPayload
{
    public string SalesCode { get; set; } = string.Empty;
    public double Forecast { get; set; }
    public List<SemiProductRequisitionItemSkuPayload> Skus { get; set; } = [];
}

/// <summary>
/// 添加半成品备货申请
/// </summary>
public class AddSemiProductRequisitionCommand : ICommand<long>
{
    public long SalesForecastId { get; set; }
    public string Applicant { get; set; } = string.Empty;
    public string ApplicationRegion { get; set; } = string.Empty;
    public DateTime ApplicationTime { get; set; }
    public string StorageRegion { get; set; } = string.Empty;
    public DateTime DeliveryTime { get; set; }
    public string? ApplicationReason { get; set; }
    public string? Remark { get; set; }
    public List<SemiProductRequisitionItemPayload> Items { get; set; } = [];
}

/// <summary>
/// 添加半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class AddSemiProductRequisitionCommandHandler : ICommandHandler<AddSemiProductRequisitionCommand, long>
{
    private readonly ISemiProductRequisitionRepository _repository;
    private readonly ISalesForecastRepository _salesForecastRepository;
    private readonly ISerialNumberGenerator _serialNumberGenerator;

    public AddSemiProductRequisitionCommandHandler(
        ISemiProductRequisitionRepository repository,
        ISalesForecastRepository salesForecastRepository,
        ISerialNumberGenerator serialNumberGenerator)
    {
        _repository = repository;
        _salesForecastRepository = salesForecastRepository;
        _serialNumberGenerator = serialNumberGenerator;
    }

    public async Task<long> HandleAsync(AddSemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SalesForecast forecast = await _salesForecastRepository.FindAsync(command.SalesForecastId, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.SalesForecastId}不存在!");

        var model = new SemiProductRequisition(
            string.Empty,
            forecast.Id,
            forecast.CustomerId,
            command.Applicant,
            command.ApplicationRegion,
            command.ApplicationTime,
            command.StorageRegion,
            command.DeliveryTime,
            command.ApplicationReason,
            command.Remark);

        model.AssignNumber(await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken));
        AddItems(model, command.Items);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }

    internal static void AddItems(SemiProductRequisition model, IEnumerable<SemiProductRequisitionItemPayload> items)
    {
        foreach (SemiProductRequisitionItemPayload item in items)
        {
            SemiProductRequisitionItem modelItem = model.AddItem(item.SalesCode, item.Forecast);
            foreach (SemiProductRequisitionItemSkuPayload sku in item.Skus ?? [])
            {
                modelItem.AddSku(
                    sku.SpuCode,
                    sku.EyeType,
                    sku.Diameter,
                    sku.Base,
                    sku.Add,
                    sku.SupplierId,
                    sku.Forecast,
                    sku.Price);
            }
        }
    }
}

/// <summary>
/// 修改半成品备货申请
/// </summary>
public sealed class ModifySemiProductRequisitionCommand : AddSemiProductRequisitionCommand
{
    public long Id { get; set; }
}

/// <summary>
/// 修改半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class ModifySemiProductRequisitionCommandHandler : ICommandHandler<ModifySemiProductRequisitionCommand, long>
{
    private readonly ISemiProductRequisitionRepository _repository;
    private readonly ISalesForecastRepository _salesForecastRepository;

    public ModifySemiProductRequisitionCommandHandler(
        ISemiProductRequisitionRepository repository,
        ISalesForecastRepository salesForecastRepository)
    {
        _repository = repository;
        _salesForecastRepository = salesForecastRepository;
    }

    [DistributedLock(EntityConst.SemiProductRequisition, "command.Id")]
    public async Task<long> HandleAsync(ModifySemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SemiProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"半成品备货申请:{command.Id}不存在!");

        SalesForecast forecast = await _salesForecastRepository.FindAsync(command.SalesForecastId, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.SalesForecastId}不存在!");

        model.Update(
            forecast.Id,
            forecast.CustomerId,
            command.Applicant,
            command.ApplicationRegion,
            command.ApplicationTime,
            command.StorageRegion,
            command.DeliveryTime,
            command.ApplicationReason,
            command.Remark);
        model.RemoveAllItems();
        AddSemiProductRequisitionCommandHandler.AddItems(model, command.Items);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}

/// <summary>
/// 从销售预测生成半成品铺货(备货申请)
/// </summary>
public sealed class GenerateSemiProductRequisitionCommand(long salesForecastId) : ICommand<long>
{
    public long SalesForecastId { get; } = salesForecastId;
}

/// <summary>
/// 从销售预测生成半成品铺货处理器: 按销售代码聚合预测数量生成明细行(规格行由用户后续填写)
/// </summary>
[TransientService]
public sealed class GenerateSemiProductRequisitionCommandHandler : ICommandHandler<GenerateSemiProductRequisitionCommand, long>
{
    private readonly ISemiProductRequisitionRepository _repository;
    private readonly ISalesForecastRepository _salesForecastRepository;
    private readonly ISerialNumberGenerator _serialNumberGenerator;

    public GenerateSemiProductRequisitionCommandHandler(
        ISemiProductRequisitionRepository repository,
        ISalesForecastRepository salesForecastRepository,
        ISerialNumberGenerator serialNumberGenerator)
    {
        _repository = repository;
        _salesForecastRepository = salesForecastRepository;
        _serialNumberGenerator = serialNumberGenerator;
    }

    public async Task<long> HandleAsync(GenerateSemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SalesForecast forecast = await _salesForecastRepository.GetByIdAsync(command.SalesForecastId, cancellationToken)
            ?? throw new UserFriendlyException($"销售预测:{command.SalesForecastId}不存在!");
        if (forecast.Status == nameof(SalesForecastStatusEnum.Canceled))
        {
            throw new UserFriendlyException("已取消的销售预测不能生成半成品铺货!");
        }

        DateTime now = DateTime.Now;
        var model = new SemiProductRequisition(
            string.Empty,
            forecast.Id,
            forecast.CustomerId,
            string.Empty,
            string.Empty,
            now,
            string.Empty,
            now,
            null,
            null);
        model.AssignNumber(await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken));

        foreach (var group in forecast.SalesForecastItems
            .Where(x => !x.IsDeleted && !string.IsNullOrWhiteSpace(x.SalesCode))
            .GroupBy(x => x.SalesCode.Trim()))
        {
            model.AddItem(group.Key, group.Sum(x => x.TotalQty));
        }

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}

/// <summary>
/// 提交半成品备货申请
/// </summary>
public sealed class CommitSemiProductRequisitionCommand(long id) : ICommand
{
    public long Id { get; } = id;
}

/// <summary>
/// 提交半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class CommitSemiProductRequisitionCommandHandler : ICommandHandler<CommitSemiProductRequisitionCommand>
{
    private readonly ISemiProductRequisitionRepository _repository;

    public CommitSemiProductRequisitionCommandHandler(ISemiProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SemiProductRequisition, "command.Id")]
    public async Task HandleAsync(CommitSemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SemiProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"半成品备货申请:{command.Id}不存在!");
        model.Commit();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}

/// <summary>
/// 取消半成品备货申请
/// </summary>
public sealed class CancelSemiProductRequisitionCommand(long id) : ICommand
{
    public long Id { get; } = id;
}

/// <summary>
/// 取消半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class CancelSemiProductRequisitionCommandHandler : ICommandHandler<CancelSemiProductRequisitionCommand>
{
    private readonly ISemiProductRequisitionRepository _repository;

    public CancelSemiProductRequisitionCommandHandler(ISemiProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SemiProductRequisition, "command.Id")]
    public async Task HandleAsync(CancelSemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SemiProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"半成品备货申请:{command.Id}不存在!");
        model.Cancel();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}

/// <summary>
/// 删除半成品备货申请
/// </summary>
public sealed class RemoveSemiProductRequisitionCommand(long id) : ICommand
{
    public long Id { get; } = id;
}

/// <summary>
/// 删除半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class RemoveSemiProductRequisitionCommandHandler : ICommandHandler<RemoveSemiProductRequisitionCommand>
{
    private readonly ISemiProductRequisitionRepository _repository;

    public RemoveSemiProductRequisitionCommandHandler(ISemiProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.SemiProductRequisition, "command.Id")]
    public async Task HandleAsync(RemoveSemiProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        SemiProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"半成品备货申请:{command.Id}不存在!");
        if (model.Status != nameof(SemiProductRequisitionStatusEnum.Pending))
        {
            throw new UserFriendlyException("只有待提交的半成品备货申请才能删除!");
        }

        await _repository.DeleteAsync(model, autoSave: true, cancellationToken);
    }
}
