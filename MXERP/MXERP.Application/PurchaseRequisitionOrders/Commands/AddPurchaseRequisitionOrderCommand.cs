using MXERP.Domain.Common.Dtos;
using MXERP.Domain.Departments;
using MXERP.Domain.PurchaseRequisitionOrders;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Commands;

/// <summary>
/// 添加申购单命令(对应 Java AddPurchaseRequisitionOrderCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyPurchaseRequisitionOrderCommand extends AddPurchaseRequisitionOrderCommand。
/// </remarks>
public class AddPurchaseRequisitionOrderCommand : ICommand<string>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="departmentId">部门Id</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="purchaseRequisitionOrderItems">项列表</param>
    public AddPurchaseRequisitionOrderCommand(
        long departmentId,
        string? remark,
        List<PurchaseRequisitionOrderItemPayload> purchaseRequisitionOrderItems
    )
    {
        DepartmentId = departmentId;
        Remark = remark;
        PurchaseRequisitionOrderItems = purchaseRequisitionOrderItems ?? [];
    }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 项列表
    /// </summary>
    public List<PurchaseRequisitionOrderItemPayload> PurchaseRequisitionOrderItems
    {
        get;
        private set;
    }
}

/// <summary>
/// 添加申购单命令处理器
/// </summary>
[TransientService]
public sealed class AddPurchaseRequisitionOrderCommandHandler
    : ICommandHandler<AddPurchaseRequisitionOrderCommand, string>
{
    private readonly PurchaseRequisitionOrderFactory _factory;
    private readonly PurchaseRequisitionOrderDomainService _domainService;
    private readonly IPurchaseRequisitionOrderRepository _repository;
    private readonly IDepartmentRepository _departmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">申购单工厂</param>
    /// <param name="domainService">申购单领域服务</param>
    /// <param name="repository">申购单仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    public AddPurchaseRequisitionOrderCommandHandler(
        PurchaseRequisitionOrderFactory factory,
        PurchaseRequisitionOrderDomainService domainService,
        IPurchaseRequisitionOrderRepository repository,
        IDepartmentRepository departmentRepository
    )
    {
        _factory = factory;
        _domainService = domainService;
        _repository = repository;
        _departmentRepository = departmentRepository;
    }

    /// <inheritdoc />
    public async Task<string> HandleAsync(
        AddPurchaseRequisitionOrderCommand command,
        CancellationToken cancellationToken
    )
    {
        Department department =
            await _departmentRepository.FindAsync(
                command.DepartmentId,
                cancellationToken: cancellationToken
            ) ?? throw new UserFriendlyException($"部门{command.DepartmentId}不存在!");

        PurchaseRequisitionOrder model = await _factory.CreateAsync(
            command.DepartmentId,
            department.CompanyId,
            command.Remark,
            cancellationToken
        );

        List<PurchaseRequisitionOrderItemData> items = command
            .PurchaseRequisitionOrderItems.Select(x => new PurchaseRequisitionOrderItemData(
                x.SkuId,
                x.IsFirst,
                x.Qty,
                x.WeeklyUsage,
                x.CurrentQty,
                x.Purpose,
                x.MustDeliveryOn,
                x.DeliveryAddress,
                x.DeliveryOn,
                x.Remark
            ))
            .ToList();

        await _domainService.SyncPurchaseRequisitionOrderItemsAsync(
            model,
            items,
            cancellationToken
        );
        await _repository.InsertAsync(model, autoSave: true, cancellationToken);

        return model.Number;
    }
}
