using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Processes;

[ScopedService]
public class ProcessFactory
{
    private readonly IProcessRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">工序仓储</param>
    public ProcessFactory(IProcessRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建工序
    /// </summary>
    /// <param name="type">工序类型</param>
    /// <param name="code">工序代码</param>
    /// <param name="name">工序名称</param>
    /// <param name="price">价格</param>
    /// <param name="cost">成本</param>
    /// <param name="isCFUsable">车房可用</param>
    /// <param name="isKCUsable">库存可用</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工序聚合</returns>
    public async Task<Process> CreateAsync(string type, string code, string name, decimal price, decimal cost, bool isCFUsable, bool isKCUsable, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByTypeAndCodeExcludeIdAsync(type, code, null, cancellationToken))
        {
            throw new UserFriendlyException($"工序代码{code}已存在!");
        }

        return new Process(type, code, name, price, cost, isCFUsable, isKCUsable, remark);
    }
}
