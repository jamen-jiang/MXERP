using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Routings;

[ScopedService]
public class RoutingDomainService
{
    private readonly RoutingFactory _factory;
    private readonly IRoutingRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">路线工厂</param>
    /// <param name="repository">路线仓储</param>
    public RoutingDomainService(RoutingFactory factory, IRoutingRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建路线(含工序行)
    /// </summary>
    /// <param name="code">路线代码</param>
    /// <param name="name">路线名称</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="steps">工序行列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路线聚合</returns>
    public async Task<Routing> CreateAsync(string code, string name, string? remark, List<RoutingStepData>? steps, CancellationToken cancellationToken = default)
    {
        Routing model = await _factory.CreateAsync(code, name, remark, cancellationToken);
        await SyncRoutingStepsAsync(model, steps, cancellationToken);
        return model;
    }

    /// <summary>
    /// 修改路线(含工序行整表同步)
    /// </summary>
    /// <param name="id">路线Id</param>
    /// <param name="name">路线名称</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="steps">工序行列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路线聚合</returns>
    public async Task<Routing> ModifyAsync(long id, string name, string? remark, List<RoutingStepData>? steps, CancellationToken cancellationToken = default)
    {
        Routing? model = await _repository.GetWithStepsAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"路线{id}不存在!");
        }

        model.Modify(name, remark);
        await SyncRoutingStepsAsync(model, steps, cancellationToken);
        return model;
    }

    /// <summary>
    /// 同步工序行(按 WorkStepId 匹配: 删除不在输入中的、更新已存在的、添加新的)
    /// </summary>
    /// <param name="routing">路线聚合</param>
    /// <param name="steps">目标工序行列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task SyncRoutingStepsAsync(Routing routing, List<RoutingStepData>? steps, CancellationToken cancellationToken = default)
    {
        List<RoutingStepData> inputs = steps ?? new List<RoutingStepData>();

        HashSet<long> workStepIds = [];
        foreach (RoutingStepData data in inputs)
        {
            if (!workStepIds.Add(data.WorkStepId))
            {
                throw new UserFriendlyException($"工序 {data.WorkStepId} 已存在!");
            }
        }

        IEnumerable<RoutingStep> toRemoves = routing.RoutingSteps.Where(s => !workStepIds.Contains(s.WorkStepId));
        foreach (RoutingStep step in toRemoves)
        {
            routing.DeleteStep(step.Id);
        }

        Dictionary<long, long> existingDict = routing.RoutingSteps
            .GroupBy(x => x.WorkStepId)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (RoutingStepData data in inputs)
        {
            if (existingDict.TryGetValue(data.WorkStepId, out long id))
            {
                routing.ModifyStep(id, data.WorkStepId, data.Sequence, data.IsMust, data.TimeInMins, data.Remark);
            }
            else
            {
                routing.AddStep(data.WorkStepId, data.Sequence, data.IsMust, data.TimeInMins, data.Remark);
            }
        }

        return Task.CompletedTask;
    }
}
