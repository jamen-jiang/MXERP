using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Jobs;

[ScopedService]
public class JobFactory
{
    private readonly IJobRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓储</param>
    public JobFactory(IJobRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建任务
    /// </summary>
    /// <param name="name">名称</param>
    /// <param name="beanName">Bean 名称</param>
    /// <param name="methodName">方法名</param>
    /// <param name="cron">Cron 表达式</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回任务</returns>
    public async Task<Job> CreateAsync(string name, string beanName, string methodName, string? cron, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByNameExcludeIdAsync(name, null, cancellationToken))
        {
            throw new UserFriendlyException($"任务名称{name}已存在!");
        }

        if (await _repository.IsExistByBeanAndMethodExcludeIdAsync(beanName, methodName, null, cancellationToken))
        {
            throw new UserFriendlyException($"Bean名称{beanName}和方法名称{methodName}的组合已存在!");
        }

        return new Job(name, beanName, methodName, cron, remark);
    }
}
