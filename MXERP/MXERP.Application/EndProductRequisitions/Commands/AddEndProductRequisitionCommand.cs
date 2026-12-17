using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Commands;

/// <summary>
/// 添加成品备货申请
/// </summary>
public class AddEndProductRequisitionCommand : ICommand<long>
{

    public AddEndProductRequisitionCommand(
        string applicationDepartment,
        long customerId,
        string storageRegion,
        string applicationReason,
        string package,
        string engraving,
        DateTime deliveryTime,
        DateTime launchTime,
        string? remark,
        List<EndProductRequisitionItemPayload> items
    )
    {
        ApplicationDepartment = applicationDepartment;
        CustomerId = customerId;
        StorageRegion = storageRegion;
        ApplicationReason = applicationReason;
        Package = package;
        Engraving = engraving;
        DeliveryTime = deliveryTime;
        LaunchTime = launchTime;
        Remark = remark;
        Items = items;
    }
    public string ApplicationDepartment { get; private set; } = string.Empty;
    public long CustomerId { get; private set; }
    public string StorageRegion { get; private set; } = string.Empty;
    public string ApplicationReason { get; private set; } = string.Empty;
    public string Package { get; private set; } = string.Empty;
    public string Engraving { get; private set; } = string.Empty;
    public DateTime DeliveryTime { get; private set; }
    public DateTime LaunchTime { get; private set; }
    public string? Remark { get; private set; }
    public List<EndProductRequisitionItemPayload> Items { get; private set; } = [];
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
            command.ApplicationDepartment,
            command.CustomerId,
            command.StorageRegion,
            command.ApplicationReason,
            command.Package,
            command.Engraving,
            command.DeliveryTime,
            command.LaunchTime,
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
