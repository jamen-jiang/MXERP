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
        long departmentId,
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
        DepartmentId = departmentId;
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
    /// <summary>
    /// 申请部门
    /// </summary>
    public long DepartmentId { get; private set; }
    /// <summary>
    /// 客户Id
    /// </summary>
    public long CustomerId { get; private set; }
    /// <summary>
    /// 存储区域
    /// </summary>
    public string StorageRegion { get; private set; } = string.Empty;
    /// <summary>
    /// 申请原因
    /// </summary>
    public string ApplicationReason { get; private set; } = string.Empty;
    /// <summary>
    /// 包装
    /// </summary>
    public string Package { get; private set; } = string.Empty;
    /// <summary>
    /// 刻字
    /// </summary>
    public string Engraving { get; private set; } = string.Empty;
    /// <summary>
    /// 交货时间
    /// </summary>
    public DateTime DeliveryTime { get; private set; }
    /// <summary>
    /// 上市时间
    /// </summary>
    public DateTime LaunchTime { get; private set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
    /// <summary>
    /// 明细列表
    /// </summary>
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
            command.DepartmentId,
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
