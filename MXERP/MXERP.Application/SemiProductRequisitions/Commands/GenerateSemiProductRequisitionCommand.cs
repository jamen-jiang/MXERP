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
/// 从销售预估生成半成品铺货(备货申请)
/// </summary>
public sealed class GenerateSemiProductRequisitionCommand : ICommand<long>
{
    public GenerateSemiProductRequisitionCommand(long salesForecastId)
    {
        SalesForecastId = salesForecastId;
    }

    /// <summary>
    /// 销售预估Id
    /// </summary>
    public long SalesForecastId { get; private set; }
}

/// <summary>
/// 从销售预估生成半成品铺货处理器: 按销售代码聚合预估数量生成明细行(规格行由用户后续填写)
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
            ?? throw new UserFriendlyException($"销售预估:{command.SalesForecastId}不存在!");
        if (forecast.Status != nameof(SalesForecastStatusEnum.Submitted))
        {
            throw new UserFriendlyException("只有已提交的销售预估才能生成半成品铺货!");
        }

        bool exists = await _repository.ExistsBySalesForecastIdAsync(command.SalesForecastId, cancellationToken);
        if (exists)
        {
            throw new UserFriendlyException($"销售预估:{command.SalesForecastId}已生成半成品备货申请, 不允许再次生成!");
        }

        DateTime now = DateTime.Now;
        var model = new SemiProductRequisition(
            forecast.Id,
            forecast.Number,
            forecast.CustomerId,
            string.Empty,
            now,
            null,
            null,
            forecast.Creator,
            forecast.DepartmentId,
            forecast.CreationTime);
        model.AssignNumber(await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken));

        foreach (var group in forecast.SalesForecastItems
            .Where(x => !x.IsDeleted && !string.IsNullOrWhiteSpace(x.SalesCode))
            .GroupBy(x => x.SalesCode.Trim()))
        {
            model.AddItem(group.Key, group.Sum(x => x.TotalQty));
        }

        model.UpdateQty();
        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
