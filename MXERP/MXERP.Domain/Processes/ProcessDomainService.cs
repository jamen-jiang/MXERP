using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Processes;

[ScopedService]
public class ProcessDomainService
{
    private readonly ProcessFactory _factory;
    private readonly IProcessRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">工序工厂</param>
    /// <param name="repository">工序仓储</param>
    public ProcessDomainService(ProcessFactory factory, IProcessRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 修改工序(按Id查询后修改)
    /// </summary>
    /// <param name="id">工序Id</param>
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
    public async Task<Process> ModifyAsync(long id, string type, string code, string name, decimal price, decimal cost, bool isCFUsable, bool isKCUsable, string? remark, CancellationToken cancellationToken = default)
    {
        Process? model = await _repository.FindAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("工序不存在!");
        }

        await ModifyAsync(model, type, code, name, price, cost, isCFUsable, isKCUsable, remark, cancellationToken);
        return model;
    }

    /// <summary>
    /// 修改工序(使用已有聚合)
    /// </summary>
    /// <param name="process">工序聚合</param>
    /// <param name="type">工序类型</param>
    /// <param name="code">工序代码</param>
    /// <param name="name">工序名称</param>
    /// <param name="price">价格</param>
    /// <param name="cost">成本</param>
    /// <param name="isCFUsable">车房可用</param>
    /// <param name="isKCUsable">库存可用</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(Process process, string type, string code, string name, decimal price, decimal cost, bool isCFUsable, bool isKCUsable, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByTypeAndCodeExcludeIdAsync(type, code, process.Id, cancellationToken))
        {
            throw new UserFriendlyException($"工序代码{code}已存在!");
        }

        process.Modify(type, code, name, price, cost, isCFUsable, isKCUsable, remark);
    }

    /// <summary>
    /// 导入生成: 工序存在则修改, 不存在则创建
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
    public async Task<Process> ImportGenerateAsync(string type, string code, string name, decimal price, decimal cost, bool isCFUsable, bool isKCUsable, string? remark, CancellationToken cancellationToken = default)
    {
        Process? model = await _repository.GetByTypeAndCodeAsync(type, code, cancellationToken);
        if (model is null)
        {
            model = await _factory.CreateAsync(type, code, name, price, cost, isCFUsable, isKCUsable, remark, cancellationToken);
        }
        else
        {
            await ModifyAsync(model, type, code, name, price, cost, isCFUsable, isKCUsable, remark, cancellationToken);
        }

        return model;
    }
}
