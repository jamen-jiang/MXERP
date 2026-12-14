using MXERP.Domain.SpuBrands;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpuBrands.Commands;

/// <summary>
/// 添加产品品牌命令
/// </summary>
public class AddSpuBrandCommand : ICommand<long>
{
    /// <summary>
    /// 品牌代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 品牌名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">品牌代码</param>
    /// <param name="name">品牌名称</param>
    /// <param name="remark">备注(可空)</param>
    public AddSpuBrandCommand(string code, string name, string? remark)
    {
        Code = code;
        Name = name;
        Remark = remark;
    }
}

/// <summary>
/// 添加产品品牌命令处理器
/// </summary>
[TransientService]
public sealed class AddSpuBrandCommandHandler : ICommandHandler<AddSpuBrandCommand, long>
{
    private readonly ISpuBrandFactory _factory;
    private readonly ISpuBrandRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">品牌工厂</param>
    /// <param name="repository">品牌仓储</param>
    public AddSpuBrandCommandHandler(ISpuBrandFactory factory, ISpuBrandRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddSpuBrandCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        SpuBrand model = await _factory.CreateAsync(command.Code, command.Name, command.Remark, cancellationToken);
        await _repository.InsertAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
