using MXERP.Domain.Works;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Works.Commands;

/// <summary>
/// 添加工作命令
/// </summary>
public sealed class AddWorkCommand : ICommand<long>
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public AddWorkCommand()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workflowId">工作流Id</param>
    /// <param name="name">工作名称</param>
    /// <param name="businessType">业务类型</param>
    /// <param name="businessId">业务Id</param>
    /// <param name="businessNumber">业务编号</param>
    public AddWorkCommand(string workflowId, string name, string businessType, long businessId, string businessNumber)
    {
        WorkflowId = workflowId;
        Name = name;
        BusinessType = businessType;
        BusinessId = businessId;
        BusinessNumber = businessNumber;
    }

    /// <summary>
    /// 工作流Id
    /// </summary>
    public string WorkflowId { get; private set; } = string.Empty;

    /// <summary>
    /// 工作名称
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// 业务类型
    /// </summary>
    public string BusinessType { get; private set; } = string.Empty;

    /// <summary>
    /// 业务Id
    /// </summary>
    public long BusinessId { get; private set; }

    /// <summary>
    /// 业务编号
    /// </summary>
    public string BusinessNumber { get; private set; } = string.Empty;
}

/// <summary>
/// 添加工作命令处理器
/// </summary>
[TransientService]
public sealed class AddWorkCommandHandler : ICommandHandler<AddWorkCommand, long>
{
    private readonly IWorkRepository _workRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workRepository">工作仓储</param>
    public AddWorkCommandHandler(IWorkRepository workRepository)
    {
        _workRepository = workRepository;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>新工作Id</returns>
    public async Task<long> HandleAsync(AddWorkCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var model = new Work(
            command.WorkflowId,
            command.Name,
            command.BusinessType,
            command.BusinessId,
            command.BusinessNumber);

        Work saved = await _workRepository.InsertAsync(model, autoSave: true, cancellationToken);
        return saved.Id;
    }
}
