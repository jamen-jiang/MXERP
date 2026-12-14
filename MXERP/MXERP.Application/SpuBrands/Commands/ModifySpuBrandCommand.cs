using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SpuBrands;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SpuBrands.Commands;

/// <summary>
/// 修改产品品牌命令
/// </summary>
public sealed class ModifySpuBrandCommand : AddSpuBrandCommand
{
    /// <summary>
    /// 品牌Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">品牌Id</param>
    /// <param name="code">品牌代码</param>
    /// <param name="name">品牌名称</param>
    /// <param name="remark">备注(可空)</param>
    public ModifySpuBrandCommand(long id, string code, string name, string? remark)
        : base(code, name, remark)
    {
        Id = id;
    }
}

/// <summary>
/// 修改产品品牌命令处理器
/// </summary>
[TransientService]
public sealed class ModifySpuBrandCommandHandler : ICommandHandler<ModifySpuBrandCommand, long>
{
    private readonly ISpuBrandRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">品牌仓储</param>
    public ModifySpuBrandCommandHandler(ISpuBrandRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SpuBrand, "command.Id")]
    public async Task<long> HandleAsync(ModifySpuBrandCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        SpuBrand model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException("产品品牌不存在!");

        model.Modify(command.Name, command.Remark);
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
        return model.Id;
    }
}
