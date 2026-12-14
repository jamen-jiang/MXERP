using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Commands;

/// <summary>
/// 成品备货申请明细入参
/// </summary>
public sealed class EndProductRequisitionItemPayload
{
    public string SpuCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Month1Qty { get; set; }
    public double Month2Qty { get; set; }
    public double Month3Qty { get; set; }
    public double Month4Qty { get; set; }
    public double Month5Qty { get; set; }
    public double Month6Qty { get; set; }
    public decimal Price { get; set; }
    public int MinSph { get; set; }
    public int MaxSph { get; set; }
    public int MinCyl { get; set; }
    public int MaxCyl { get; set; }
}

/// <summary>
/// 添加成品备货申请
/// </summary>
public class AddEndProductRequisitionCommand : ICommand<long>
{
    public string ApplicationDepartment { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string Applicant { get; set; } = string.Empty;
    public string StorageRegion { get; set; } = string.Empty;
    public string ApplicationReason { get; set; } = string.Empty;
    public string Package { get; set; } = string.Empty;
    public string Engraving { get; set; } = string.Empty;
    public DateTime RequestDeliveryDate { get; set; }
    public DateTime LaunchDate { get; set; }
    public string? Remark { get; set; }
    public List<EndProductRequisitionItemPayload> Items { get; set; } = [];
}

/// <summary>
/// 添加成品备货申请处理器
/// </summary>
[TransientService]
public sealed class AddEndProductRequisitionCommandHandler : ICommandHandler<AddEndProductRequisitionCommand, long>
{
    private readonly IEndProductRequisitionRepository _repository;
    private readonly ISerialNumberGenerator _serialNumberGenerator;

    public AddEndProductRequisitionCommandHandler(
        IEndProductRequisitionRepository repository,
        ISerialNumberGenerator serialNumberGenerator)
    {
        _repository = repository;
        _serialNumberGenerator = serialNumberGenerator;
    }

    public async Task<long> HandleAsync(AddEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        var model = new EndProductRequisition(
            string.Empty,
            command.ApplicationDepartment,
            command.CustomerId,
            command.Applicant,
            command.StorageRegion,
            command.ApplicationReason,
            command.Package,
            command.Engraving,
            command.RequestDeliveryDate,
            command.LaunchDate,
            command.Remark);

        model.AssignNumber(await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken));
        AddItems(model, command.Items);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }

    internal static void AddItems(EndProductRequisition model, IEnumerable<EndProductRequisitionItemPayload> items)
    {
        foreach (EndProductRequisitionItemPayload item in items)
        {
            model.AddItem(
                item.SpuCode,
                item.Description,
                item.Month1Qty,
                item.Month2Qty,
                item.Month3Qty,
                item.Month4Qty,
                item.Month5Qty,
                item.Month6Qty,
                item.Price,
                item.MinSph,
                item.MaxSph,
                item.MinCyl,
                item.MaxCyl);
        }
    }
}

/// <summary>
/// 修改成品备货申请
/// </summary>
public sealed class ModifyEndProductRequisitionCommand : AddEndProductRequisitionCommand
{
    public long Id { get; set; }
}

/// <summary>
/// 修改成品备货申请处理器
/// </summary>
[TransientService]
public sealed class ModifyEndProductRequisitionCommandHandler : ICommandHandler<ModifyEndProductRequisitionCommand, long>
{
    private readonly IEndProductRequisitionRepository _repository;

    public ModifyEndProductRequisitionCommandHandler(IEndProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.EndProductRequisition, "command.Id")]
    public async Task<long> HandleAsync(ModifyEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        EndProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"成品备货申请:{command.Id}不存在!");

        model.Update(
            command.ApplicationDepartment,
            command.CustomerId,
            command.Applicant,
            command.StorageRegion,
            command.ApplicationReason,
            command.Package,
            command.Engraving,
            command.RequestDeliveryDate,
            command.LaunchDate,
            command.Remark);
        model.RemoveAllItems();
        AddEndProductRequisitionCommandHandler.AddItems(model, command.Items);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}

/// <summary>
/// 提交成品备货申请
/// </summary>
public sealed class CommitEndProductRequisitionCommand(long id) : ICommand
{
    public long Id { get; } = id;
}

/// <summary>
/// 提交成品备货申请处理器
/// </summary>
[TransientService]
public sealed class CommitEndProductRequisitionCommandHandler : ICommandHandler<CommitEndProductRequisitionCommand>
{
    private readonly IEndProductRequisitionRepository _repository;

    public CommitEndProductRequisitionCommandHandler(IEndProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.EndProductRequisition, "command.Id")]
    public async Task HandleAsync(CommitEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        EndProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"成品备货申请:{command.Id}不存在!");
        model.Commit();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}

/// <summary>
/// 取消成品备货申请
/// </summary>
public sealed class CancelEndProductRequisitionCommand(long id) : ICommand
{
    public long Id { get; } = id;
}

/// <summary>
/// 取消成品备货申请处理器
/// </summary>
[TransientService]
public sealed class CancelEndProductRequisitionCommandHandler : ICommandHandler<CancelEndProductRequisitionCommand>
{
    private readonly IEndProductRequisitionRepository _repository;

    public CancelEndProductRequisitionCommandHandler(IEndProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.EndProductRequisition, "command.Id")]
    public async Task HandleAsync(CancelEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        EndProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"成品备货申请:{command.Id}不存在!");
        model.Cancel();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}

/// <summary>
/// 删除成品备货申请
/// </summary>
public sealed class RemoveEndProductRequisitionCommand(long id) : ICommand
{
    public long Id { get; } = id;
}

/// <summary>
/// 删除成品备货申请处理器
/// </summary>
[TransientService]
public sealed class RemoveEndProductRequisitionCommandHandler : ICommandHandler<RemoveEndProductRequisitionCommand>
{
    private readonly IEndProductRequisitionRepository _repository;

    public RemoveEndProductRequisitionCommandHandler(IEndProductRequisitionRepository repository)
    {
        _repository = repository;
    }

    [DistributedLock(EntityConst.EndProductRequisition, "command.Id")]
    public async Task HandleAsync(RemoveEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        EndProductRequisition model = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException($"成品备货申请:{command.Id}不存在!");
        if (model.Status != nameof(EndProductRequisitionStatusEnum.Pending))
        {
            throw new UserFriendlyException("只有待提交的成品备货申请才能删除!");
        }

        await _repository.DeleteAsync(model, autoSave: true, cancellationToken);
    }
}