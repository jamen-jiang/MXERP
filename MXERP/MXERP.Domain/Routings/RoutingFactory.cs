using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Routings;

[ScopedService]
public class RoutingFactory
{
    private readonly IRoutingRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">路线仓储</param>
    public RoutingFactory(IRoutingRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建路线
    /// </summary>
    /// <param name="code">路线代码</param>
    /// <param name="name">路线名称</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路线聚合</returns>
    public async Task<Routing> CreateAsync(string code, string name, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, null, cancellationToken))
        {
            throw new UserFriendlyException($"路线代码{code}已存在!");
        }

        return new Routing(code, name, remark);
    }
}
