using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.CustomersSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.CustomersSpus.Commands;

/// <summary>
/// 删除客人产品命令(对应 Java RemoveCustomerSpuCommand)
/// </summary>
public sealed class RemoveCustomerSpuCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">客人产品Id</param>
    public RemoveCustomerSpuCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 客人产品Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除客人产品处理器(对应 Java RemoveCustomerSpuCommandHandler)
/// <para>实体 Delete() 是软删, 必须走 UpdateAsync 才会落库。</para>
/// </summary>
[TransientService]
public sealed class RemoveCustomerSpuCommandHandler : ICommandHandler<RemoveCustomerSpuCommand>
{
    private readonly ICustomerSpuRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">客人产品仓储</param>
    public RemoveCustomerSpuCommandHandler(ICustomerSpuRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.CustomerSpu, "command.Id")]
    public async Task HandleAsync(RemoveCustomerSpuCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        CustomerSpu? model = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"客人产品{command.Id}不存在!");
        }

        model.Delete();

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
