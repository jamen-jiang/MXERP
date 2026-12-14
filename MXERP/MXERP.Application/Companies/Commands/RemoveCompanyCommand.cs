using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Companies;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Companies.Commands;

/// <summary>
/// 删除公司命令(对应 Java 的 RemoveCompanyCommand)
/// </summary>
public sealed class RemoveCompanyCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">公司Id</param>
    public RemoveCompanyCommand(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 删除公司处理器
/// </summary>
[TransientService]
public sealed class RemoveCompanyCommandHandler : ICommandHandler<RemoveCompanyCommand>
{
    private readonly ICompanyRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">公司仓储</param>
    public RemoveCompanyCommandHandler(ICompanyRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Company, "command.Id")]
    public async Task HandleAsync(RemoveCompanyCommand command, CancellationToken cancellationToken)
    {
        _ = await _repository.FindAsync(command.Id, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"公司{command.Id}不存在!");

        await _repository.DeleteAsync(command.Id, autoSave: true, cancellationToken: cancellationToken);
    }
}
