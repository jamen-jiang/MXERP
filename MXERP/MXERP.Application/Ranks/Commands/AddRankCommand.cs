using MXERP.Domain.Ranks;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Ranks.Commands;

/// <summary>
/// 添加职级命令: 返回新职级Id(对应 Java 的 AddRankCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyRankCommand extends AddRankCommand。
/// </remarks>
public class AddRankCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="parentId">上级Id</param>
    /// <param name="name">职级名称</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    public AddRankCommand(long? parentId, string name, int? sort, string? remark)
    {
        ParentId = parentId;
        Name = name;
        Sort = sort;
        Remark = remark;
    }

    /// <summary>
    /// 上级Id
    /// </summary>
    public long? ParentId { get; private set; }

    /// <summary>
    /// 职级名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 添加职级处理器
/// </summary>
/// <remarks>
/// 领域服务内部算 level 并递归子职级, 这里把主职级与子职级一起落库, 与 Java 的 AddRankCommandHandler 一致。
/// </remarks>
[TransientService]
public sealed class AddRankCommandHandler : ICommandHandler<AddRankCommand, long>
{
    private readonly IRankDomainService _domainService;
    private readonly IRankRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">职级领域服务</param>
    /// <param name="repository">职级仓储</param>
    public AddRankCommandHandler(IRankDomainService domainService, IRankRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddRankCommand command, CancellationToken cancellationToken)
    {
        RankGenerateResult result = await _domainService.CreateAsync(command.ParentId, command.Name, command.Sort, command.Remark, cancellationToken);

        await _repository.InsertAsync(result.Rank, autoSave: true, cancellationToken: cancellationToken);

        // 子职级的 level 被重算过, 逐个更新
        foreach (Rank rank in result.Ranks)
        {
            await _repository.UpdateAsync(rank, autoSave: true, cancellationToken: cancellationToken);
        }

        return result.Rank.Id;
    }
}
