using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.RetailOrderWorkSteps;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrderWorkSteps.Commands;

/// <summary>
/// 修改散镜订单工作步骤命令(对应 Java ModifyRetailOrderWorkStepCommand extends AddRetailOrderWorkStepCommand): 只多一个 Id
/// </summary>
public sealed class ModifyRetailOrderWorkStepCommand : AddRetailOrderWorkStepCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">散镜订单工作步骤Id</param>
    /// <param name="departmentId">组织机构Id</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="prevSequence">上一个序列(0 表示插入最前)</param>
    public ModifyRetailOrderWorkStepCommand(long id, long departmentId, string code, string name, string? remark, int prevSequence)
        : base(departmentId, code, name, remark, prevSequence)
    {
        Id = id;
    }

    /// <summary>
    /// 散镜订单工作步骤Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 修改散镜订单工作步骤处理器(对应 Java ModifyRetailOrderWorkStepCommandHandler)
/// </summary>
[TransientService]
public sealed class ModifyRetailOrderWorkStepCommandHandler : ICommandHandler<ModifyRetailOrderWorkStepCommand, long>
{
    private readonly IRetailOrderWorkStepDomainService _domainService;
    private readonly IRetailOrderWorkStepRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">散镜订单工作步骤领域服务</param>
    /// <param name="repository">散镜订单工作步骤仓储</param>
    public ModifyRetailOrderWorkStepCommandHandler(IRetailOrderWorkStepDomainService domainService, IRetailOrderWorkStepRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.RetailOrderWorkStep, "command.Id")]
    public async Task<long> HandleAsync(ModifyRetailOrderWorkStepCommand command, CancellationToken cancellationToken)
    {
        RetailOrderWorkStepGenerateResult result = await _domainService.ModifyAsync(
            command.Id,
            command.DepartmentId,
            command.Code,
            command.Name,
            command.Remark,
            command.PrevSequence,
            cancellationToken
        );

        // 1. 保存主步骤
        await _repository.UpdateAsync(result.Main, autoSave: true, cancellationToken: cancellationToken);

        // 2. 保存需要重排的步骤
        foreach (RetailOrderWorkStep item in result.ToResequence)
        {
            await _repository.UpdateAsync(item, autoSave: true, cancellationToken: cancellationToken);
        }

        return result.Main.Id;
    }
}
