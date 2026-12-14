using MXERP.Domain.Brands;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Brands.Commands;

/// <summary>
/// 修改品牌命令(对应 Java 的 ModifyBrandCommand)
/// </summary>
/// <remarks>继承 <see cref="AddBrandCommand"/>, 只多一个 Id, 与 Java 的 ModifyBrandCommand extends AddBrandCommand 一致。</remarks>
public sealed class ModifyBrandCommand : AddBrandCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">品牌Id</param>
    /// <param name="code">品牌代码</param>
    /// <param name="name">品牌名称</param>
    /// <param name="remark">备注</param>
    public ModifyBrandCommand(long id, string code, string name, string? remark)
        : base(code, name, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 品牌Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改品牌处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddBrandCommand"/>, 因此也带返回值, 返回被修改的品牌Id。</remarks>
[TransientService]
public sealed class ModifyBrandCommandHandler : ICommandHandler<ModifyBrandCommand, long>
{
    private readonly IBrandRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">品牌仓储</param>
    public ModifyBrandCommandHandler(IBrandRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Brand, "command.Id")]
    public async Task<long> HandleAsync(ModifyBrandCommand command, CancellationToken cancellationToken)
    {
        Brand brand = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException("品牌不存在");

        brand.Modify(command.Code, command.Name, command.Remark);
        await _repository.UpdateAsync(brand, autoSave: true, cancellationToken: cancellationToken);

        return brand.Id;
    }
}
