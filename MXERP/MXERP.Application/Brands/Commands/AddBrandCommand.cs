using MXERP.Domain.Brands;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Brands.Commands;

/// <summary>
/// 添加品牌命令: 返回新品牌Id(对应 Java 的 AddBrandCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyBrandCommand extends AddBrandCommand。
/// </remarks>
public class AddBrandCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">品牌代码</param>
    /// <param name="name">品牌名称</param>
    /// <param name="remark">备注</param>
    public AddBrandCommand(string code, string name, string? remark)
    {
        Code = code;
        Name = name;
        Remark = remark;
    }

    /// <summary>
    /// 品牌代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 品牌名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加品牌处理器
/// </summary>
[TransientService]
public sealed class AddBrandCommandHandler : ICommandHandler<AddBrandCommand, long>
{
    private readonly IBrandFactory _factory;
    private readonly IBrandRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">品牌工厂</param>
    /// <param name="repository">品牌仓储</param>
    public AddBrandCommandHandler(IBrandFactory factory, IBrandRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddBrandCommand command, CancellationToken cancellationToken)
    {
        Brand brand = await _factory.CreateAsync(command.Code, command.Name, command.Remark, cancellationToken);
        await _repository.InsertAsync(brand, autoSave: true, cancellationToken: cancellationToken);

        return brand.Id;
    }
}
