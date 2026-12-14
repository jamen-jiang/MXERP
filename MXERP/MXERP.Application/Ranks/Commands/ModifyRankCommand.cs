using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Ranks;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Ranks.Commands;

/// <summary>
/// 修改职级命令(对应 Java 的 ModifyRankCommand)
/// </summary>
/// <remarks>继承 <see cref="AddRankCommand"/>, 只多一个 Id, 与 Java 的 ModifyRankCommand extends AddRankCommand 一致。</remarks>
public sealed class ModifyRankCommand : AddRankCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">职级Id</param>
    /// <param name="parentId">上级Id</param>
    /// <param name="name">职级名称</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    public ModifyRankCommand(long id, long? parentId, string name, int? sort, string? remark)
        : base(parentId, name, sort, remark)
    {
        Id = id;
    }

    /// <summary>
    /// 职级Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改职级处理器
/// </summary>
/// <remarks>命令继承自 <see cref="AddRankCommand"/>, 因此也带返回值, 返回被修改的职级Id。</remarks>
[TransientService]
public sealed class ModifyRankCommandHandler : ICommandHandler<ModifyRankCommand, long>
{
    private readonly IRankDomainService _domainService;
    private readonly IRankRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">职级领域服务</param>
    /// <param name="repository">职级仓储</param>
    public ModifyRankCommandHandler(IRankDomainService domainService, IRankRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Rank, "command.Id")]
    public async Task<long> HandleAsync(ModifyRankCommand command, CancellationToken cancellationToken)
    {
        RankGenerateResult result = await _domainService.ModifyAsync(command.Id, command.ParentId, command.Name, command.Sort, command.Remark, cancellationToken);

        await _repository.UpdateAsync(result.Rank, autoSave: true, cancellationToken: cancellationToken);

        // 子职级的 level 被重算过, 逐个更新
        foreach (Rank rank in result.Ranks)
        {
            await _repository.UpdateAsync(rank, autoSave: true, cancellationToken: cancellationToken);
        }

        return result.Rank.Id;
    }
}
