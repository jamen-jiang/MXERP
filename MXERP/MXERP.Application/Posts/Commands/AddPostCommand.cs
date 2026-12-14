using MXERP.Domain.Posts;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Posts.Commands;

/// <summary>
/// 添加岗位命令: 返回新岗位Id(对应 Java 的 AddPostCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyPostCommand extends AddPostCommand。
/// </remarks>
public class AddPostCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="name">岗位名称</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="rankId">职级Id</param>
    /// <param name="remark">备注</param>
    /// <param name="roleIds">角色Id列表</param>
    public AddPostCommand(string name, long departmentId, long rankId, string? remark, List<long>? roleIds)
    {
        Name = name;
        DepartmentId = departmentId;
        RankId = rankId;
        Remark = remark;
        RoleIds = roleIds ?? [];
    }

    /// <summary>
    /// 岗位名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; private set; }

    /// <summary>
    /// 职级Id
    /// </summary>
    public long RankId { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 角色Id列表
    /// </summary>
    public List<long> RoleIds { get; private set; }
}

/// <summary>
/// 添加岗位处理器
/// </summary>
[TransientService]
public sealed class AddPostCommandHandler : ICommandHandler<AddPostCommand, long>
{
    private readonly IPostFactory _factory;
    private readonly IPostRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">岗位工厂</param>
    /// <param name="repository">岗位仓储</param>
    public AddPostCommandHandler(IPostFactory factory, IPostRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddPostCommand command, CancellationToken cancellationToken)
    {
        // 工厂里名称唯一校验被 Java 侧注释掉了, 这里保持一致, 不再补校验
        Post post = await _factory.CreateAsync(command.Name, command.DepartmentId, command.RankId, command.Remark, command.RoleIds, cancellationToken);

        await _repository.InsertAsync(post, autoSave: true, cancellationToken: cancellationToken);

        return post.Id;
    }
}
