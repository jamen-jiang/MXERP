using MXERP.Domain.RetailOrderWorkSteps;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrderWorkSteps.Commands;

/// <summary>
/// 添加散镜订单工作步骤命令(对应 Java AddRetailOrderWorkStepCommand)
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifyRetailOrderWorkStepCommand extends AddRetailOrderWorkStepCommand。
/// </remarks>
public class AddRetailOrderWorkStepCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="departmentId">组织机构Id</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="prevSequence">上一个序列(0 表示插入最前)</param>
    public AddRetailOrderWorkStepCommand(long departmentId, string code, string name, string? remark, int prevSequence)
    {
        DepartmentId = departmentId;
        Code = code;
        Name = name;
        Remark = remark;
        PrevSequence = prevSequence;
    }

    /// <summary>
    /// 组织机构Id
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
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 上一个序列(0 表示插入最前)
    /// </summary>
    public int PrevSequence { get; private set; }
}

/// <summary>
/// 添加散镜订单工作步骤处理器
/// <para>对应 Java AddRetailOrderWorkStepCommandHandler: 领域服务算出主步骤与需要重排的步骤, 这里先插主步骤再更新被挤动的步骤。</para>
/// </summary>
[TransientService]
public sealed class AddRetailOrderWorkStepCommandHandler : ICommandHandler<AddRetailOrderWorkStepCommand, long>
{
    private readonly IRetailOrderWorkStepDomainService _domainService;
    private readonly IRetailOrderWorkStepRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">散镜订单工作步骤领域服务</param>
    /// <param name="repository">散镜订单工作步骤仓储</param>
    public AddRetailOrderWorkStepCommandHandler(IRetailOrderWorkStepDomainService domainService, IRetailOrderWorkStepRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddRetailOrderWorkStepCommand command, CancellationToken cancellationToken)
    {
        RetailOrderWorkStepGenerateResult result = await _domainService.CreateAsync(
            command.DepartmentId,
            command.Code,
            command.Name,
            command.Remark,
            command.PrevSequence,
            cancellationToken
        );

        // 1. 保存主步骤
        await _repository.InsertAsync(result.Main, autoSave: true, cancellationToken: cancellationToken);

        // 2. 保存需要重排的步骤(领域对象已改过序号, 必须走 Update)
        foreach (RetailOrderWorkStep item in result.ToResequence)
        {
            await _repository.UpdateAsync(item, autoSave: true, cancellationToken: cancellationToken);
        }

        return result.Main.Id;
    }
}
