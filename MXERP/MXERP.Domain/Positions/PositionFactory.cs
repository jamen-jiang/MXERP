using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Positions;

[ScopedService]
public class PositionFactory
{
    private readonly IPositionRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓储</param>
    public PositionFactory(IPositionRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建职位
    /// </summary>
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
    public async Task<Position> CreateAsync(string? category, string code, string name, string? shortName, string? endProductCode, string? semiProductCode, int? sort, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, null, cancellationToken))
        {
            throw new UserFriendlyException($"仓位代码{code}已存在!");
        }

        return new Position(category, code, name, shortName, endProductCode, semiProductCode, sort, remark);
    }
}
