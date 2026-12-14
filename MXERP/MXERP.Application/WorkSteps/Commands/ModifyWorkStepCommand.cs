using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.WorkSteps;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.WorkSteps.Commands;

/// <summary>
/// 修改工作步骤命令(对应 Java ModifyWorkStepCommand extends AddWorkStepCommand): 只多一个 Id
/// </summary>
public sealed class ModifyWorkStepCommand : AddWorkStepCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">工作步骤Id</param>
    /// <param name="departmentId">部门Id</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="isMust">是否必须, 缺省 false</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="prevSequence">上一个序列(0 表示插入最前)</param>
    public ModifyWorkStepCommand(long id, long departmentId, string code, string name, bool? isMust, string? remark, int prevSequence)
        : base(departmentId, code, name, isMust, remark, prevSequence)
    {
        Id = id;
    }

    /// <summary>
    /// 工作步骤Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改工作步骤处理器(对应 Java ModifyWorkStepCommandHandler)
/// </summary>
[TransientService]
public sealed class ModifyWorkStepCommandHandler : ICommandHandler<ModifyWorkStepCommand, long>
{
    private readonly IWorkStepDomainService _domainService;
    private readonly IWorkStepRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">工作步骤领域服务</param>
    /// <param name="repository">工作步骤仓储</param>
    public ModifyWorkStepCommandHandler(IWorkStepDomainService domainService, IWorkStepRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.WorkStep, "command.Id")]
    public async Task<long> HandleAsync(ModifyWorkStepCommand command, CancellationToken cancellationToken)
    {
        WorkStepGenerateResult result = await _domainService.ModifyAsync(
            command.Id,
            command.DepartmentId,
            command.Code,
            command.Name,
            command.IsMust,
            command.Remark,
            command.PrevSequence,
            cancellationToken
        );

        // 1. 保存主步骤
        await _repository.UpdateAsync(result.Main, autoSave: true, cancellationToken: cancellationToken);

        // 2. 保存需要重排的步骤
        foreach (WorkStep item in result.ToResequence)
        {
            await _repository.UpdateAsync(item, autoSave: true, cancellationToken: cancellationToken);
        }

        return result.Main.Id;
    }
}
