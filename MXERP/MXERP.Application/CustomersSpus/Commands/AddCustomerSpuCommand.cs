using MXERP.Domain.CustomersSpus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.CustomersSpus.Commands;

/// <summary>
/// 添加客人产品命令(对应 Java AddCustomerSpuCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyCustomerSpuCommand extends AddCustomerSpuCommand。
/// </remarks>
public class AddCustomerSpuCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="bagNumber">镜袋编号(可空)</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="brandId">品牌Id</param>
    /// <param name="attachmentIds">附件Id集合(可空)</param>
    public AddCustomerSpuCommand(string productType, string code, string name, string? bagNumber, long salesSpuId, long brandId, List<long>? attachmentIds)
    {
        ProductType = productType;
        Code = code;
        Name = name;
        BagNumber = bagNumber;
        SalesSpuId = salesSpuId;
        BrandId = brandId;
        AttachmentIds = attachmentIds;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; }

    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 镜袋编号(可空)
    /// </summary>
    public string? BagNumber { get; private set; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; private set; }

    /// <summary>
    /// 品牌Id
    /// </summary>
    public long BrandId { get; private set; }

    /// <summary>
    /// 附件Id集合(可空)
    /// </summary>
    public List<long>? AttachmentIds { get; private set; }
}

/// <summary>
/// 添加客人产品处理器(对应 Java AddCustomerSpuCommandHandler)
/// </summary>
[TransientService]
public sealed class AddCustomerSpuCommandHandler : ICommandHandler<AddCustomerSpuCommand>
{
    private readonly ICustomerSpuFactory _factory;
    private readonly ICustomerSpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">客人产品工厂</param>
    /// <param name="repository">客人产品仓储</param>
    public AddCustomerSpuCommandHandler(ICustomerSpuFactory factory, ICustomerSpuRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddCustomerSpuCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        CustomerSpu model = await _factory.CreateAsync(
            command.ProductType,
            command.Code,
            command.Name,
            command.BagNumber,
            command.SalesSpuId,
            command.BrandId,
            command.AttachmentIds,
            cancellationToken
        );

        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
