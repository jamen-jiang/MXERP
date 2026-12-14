using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.CustomersSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.CustomersSpus.Commands;

/// <summary>
/// 修改客人产品命令(对应 Java ModifyCustomerSpuCommand extends AddCustomerSpuCommand)
/// </summary>
public sealed class ModifyCustomerSpuCommand : AddCustomerSpuCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">客人产品Id</param>
    /// <param name="productType">产品类型</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="bagNumber">镜袋编号(可空)</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="brandId">品牌Id</param>
    /// <param name="attachmentIds">附件Id集合(可空)</param>
    public ModifyCustomerSpuCommand(long id, string productType, string code, string name, string? bagNumber, long salesSpuId, long brandId, List<long>? attachmentIds)
        : base(productType, code, name, bagNumber, salesSpuId, brandId, attachmentIds)
    {
        Id = id;
    }

    /// <summary>
    /// 客人产品Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改客人产品处理器(对应 Java ModifyCustomerSpuCommandHandler)
/// <para>Java 侧只改名称、镜袋编号、销售产品、品牌与附件, 产品类型与代码不可改。</para>
/// </summary>
[TransientService]
public sealed class ModifyCustomerSpuCommandHandler : ICommandHandler<ModifyCustomerSpuCommand>
{
    private readonly ICustomerSpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">客人产品仓储</param>
    public ModifyCustomerSpuCommandHandler(ICustomerSpuRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.CustomerSpu, "command.Id")]
    public async Task HandleAsync(ModifyCustomerSpuCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        CustomerSpu? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"客人产品{command.Id}不存在!");
        }

        model.Modify(command.Name, command.BagNumber, command.SalesSpuId, command.BrandId, command.AttachmentIds);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
