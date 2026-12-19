using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Common.Dtos;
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
    /// 客户组Id
    /// </summary>
    public long CustomerId { get; private set; }
    /// <summary>
    /// 存货地区
    /// </summary>
    public string StorageRegion { get; private set; } = string.Empty;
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
    /// 申请原因
    /// </summary>
    public string ApplicationReason { get; private set; } = string.Empty;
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
    private readonly EndProductRequisitionDomainService _endProductRequisitionDomainService;

    public AddEndProductRequisitionCommandHandler(
        IEndProductRequisitionRepository repository,
        EndProductRequisitionDomainService endProductRequisitionDomainService)
    {
        _repository = repository;
        _endProductRequisitionDomainService = endProductRequisitionDomainService;
    }

    public async Task<long> HandleAsync(AddEndProductRequisitionCommand command, CancellationToken cancellationToken)
    {
        EndProductRequisition model = await _endProductRequisitionDomainService.CreateAsync(
            command.DepartmentId,
            command.CustomerId,
            command.StorageRegion,
            command.ApplicationReason,
            command.Package,
            command.Engraving,
            command.DeliveryTime,
            command.LaunchTime,
            command.Remark,
            cancellationToken);

        List<EndProductRequisitionItemData> endProductRequisitionItems = command.Items
            .Select(x => new EndProductRequisitionItemData(
                x.SpuCode,
                x.SpuDescription,
                x.MinSph,
                x.MaxSph,
                x.MinCyl,
                x.MaxCyl,
                x.Month1Qty,
                x.Month2Qty,
                x.Month3Qty,
                x.Month4Qty,
                x.Month5Qty,
                x.Month6Qty,
                x.Price))
            .ToList();

        _endProductRequisitionDomainService.SyncEndProductRequisitionItems(model, endProductRequisitionItems);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
