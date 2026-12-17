using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Warehouses;

[ScopedService]
public class WarehouseFactory
{
    private readonly IWarehouseRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">仓储</param>
    public WarehouseFactory(IWarehouseRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 创建仓库
    /// </summary>
    /// <param name="code">代码</param>
    /// <param name="name">名称</param>
    /// <param name="address">地址</param>
    /// <param name="manageManName">管理员</param>
    /// <param name="telephone">电话</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>返回仓库</returns>
    public async Task<Warehouse> CreateAsync(string code, string name, string? address, string? manageManName, string? telephone, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _repository.IsExistByCodeExcludeIdAsync(code, null, cancellationToken))
        {
            throw new UserFriendlyException($"仓库代码{code}已存在!");
        }

        return new Warehouse(code, name, address, manageManName, telephone, remark);
    }
}
