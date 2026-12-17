using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Positions;

[ScopedService]
public class PositionDomainService
{
    private readonly PositionFactory _factory;
    private readonly IPositionRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">工厂</param>
    /// <param name="repository">仓储</param>
    public PositionDomainService(PositionFactory factory, IPositionRepository repository)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// ModifyAsync(职位)
    /// </summary>
    /// <param name="id">主键, 为空表示不排除</param>
    /// <param name="category">分类</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="shortName">简称</param>
    /// <param name="endProductCode">成品代码</param>
    /// <param name="semiProductCode">半成品代码</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回职位</returns>
    public async Task<Position> ModifyAsync(long id, string? category, string code, string name, string? shortName, string? endProductCode, string? semiProductCode, int? sort, string? remark, CancellationToken cancellationToken = default)
    {
        Position? model = await _repository.FindAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("仓位不存在!");
        }

        await ModifyAsync(model, category, code, name, shortName, endProductCode, semiProductCode, sort, remark, cancellationToken);
        return model;
    }

    /// <summary>
    /// ModifyAsync(职位)
    /// </summary>
    /// <param name="position">position</param>
    /// <param name="category">分类</param>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="shortName">简称</param>
    /// <param name="endProductCode">成品代码</param>
    /// <param name="semiProductCode">半成品代码</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(Position position, string? category, string code, string name, string? shortName, string? endProductCode, string? semiProductCode, int? sort, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, position.Id, cancellationToken))
        {
            throw new UserFriendlyException($"仓位代码{code}已存在!");
        }

        position.Modify(category, code, name, shortName, endProductCode, semiProductCode, sort, remark);
    }
}
