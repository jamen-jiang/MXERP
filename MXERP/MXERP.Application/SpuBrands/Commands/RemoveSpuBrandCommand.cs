using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.SpuBrands;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SpuBrands.Commands;

/// <summary>
/// 删除产品品牌命令
/// </summary>
public sealed class RemoveSpuBrandCommand : ICommand
{
    /// <summary>
    /// 品牌Id
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">品牌Id</param>
    public RemoveSpuBrandCommand(long id)
    {
        Id = id;
    }
}

/// <summary>
/// 删除产品品牌命令处理器
/// </summary>
[TransientService]
public sealed class RemoveSpuBrandCommandHandler : ICommandHandler<RemoveSpuBrandCommand>
{
    private readonly ISpuBrandRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">品牌仓储</param>
    public RemoveSpuBrandCommandHandler(ISpuBrandRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.SpuBrand, "command.Id")]
    public async Task HandleAsync(RemoveSpuBrandCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        SpuBrand model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException("产品品牌不存在!");

        model.Delete();
        await _repository.UpdateAsync(model, autoSave: true, cancellationToken);
    }
}
