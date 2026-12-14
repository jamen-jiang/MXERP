using MXERP.Domain.WorkSteps;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.WorkSteps.Commands;

/// <summary>
/// 添加工作步骤命令(对应 Java AddWorkStepCommand)
/// <para>是否必须可空: Java 侧用 Objects.requireNonNullElse(isMust, false), 这里同样缺省为 false。</para>
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyWorkStepCommand extends AddWorkStepCommand。
/// </remarks>
public class AddWorkStepCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="departmentId">部门Id</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="isMust">是否必须, 缺省 false</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="prevSequence">上一个序列(0 表示插入最前)</param>
    public AddWorkStepCommand(long departmentId, string code, string name, bool? isMust, string? remark, int prevSequence)
    {
        DepartmentId = departmentId;
        Code = code;
        Name = name;
        IsMust = isMust ?? false;
        Remark = remark;
        PrevSequence = prevSequence;
    }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long DepartmentId { get; private set; }

    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 是否必须
    /// </summary>
    public bool IsMust { get; private set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 上一个序列(0 表示插入最前)
    /// </summary>
    public int PrevSequence { get; private set; }
}

/// <summary>
/// 添加工作步骤处理器
/// <para>对应 Java AddWorkStepCommandHandler: 领域服务算出主步骤与需要重排的步骤, 这里先插主步骤再更新被挤动的步骤。</para>
/// </summary>
[TransientService]
public sealed class AddWorkStepCommandHandler : ICommandHandler<AddWorkStepCommand, long>
{
    private readonly IWorkStepDomainService _domainService;
    private readonly IWorkStepRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">工作步骤领域服务</param>
    /// <param name="repository">工作步骤仓储</param>
    public AddWorkStepCommandHandler(IWorkStepDomainService domainService, IWorkStepRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddWorkStepCommand command, CancellationToken cancellationToken)
    {
        WorkStepGenerateResult result = await _domainService.CreateAsync(
            command.DepartmentId,
            command.Code,
            command.Name,
            command.IsMust,
            command.Remark,
            command.PrevSequence,
            cancellationToken
        );

        // 1. 保存主步骤
        await _repository.InsertAsync(result.Main, autoSave: true, cancellationToken: cancellationToken);

        // 2. 保存需要重排的步骤(领域对象已改过序号, 必须走 Update)
        foreach (WorkStep item in result.ToResequence)
        {
            await _repository.UpdateAsync(item, autoSave: true, cancellationToken: cancellationToken);
        }

        return result.Main.Id;
    }
}
