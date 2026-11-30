using Snow.Application.Dtos;

namespace MXERP.Application.Stores.Queries;

/// <summary>
/// 门店查询服务: 与 Java 侧 StoreQueryService 一致 —— 接口在应用层, 实现(EF 查询)在基础设施层
/// <para>控制器动作上没有缓存注解(Java 侧 StoreController 也没有), 所以这里同样不涉及缓存。</para>
/// </summary>
public interface IStoreQueryService
{
    /// <summary>
    /// 按Id取门店(含公司 + 联系人)
    /// </summary>
    /// <param name="id">门店Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>门店, 不存在为 null</returns>
    Task<StoreDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按门店代码取门店(含公司 + 联系人)
    /// </summary>
    /// <param name="code">门店代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>门店, 不存在为 null</returns>
    Task<StoreDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// 门店列表(按 uniqueValues 里的 Id/代码优先, 其余按代码升序)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>门店列表</returns>
    Task<List<StoreDto>> GetListAsync(GetStoresQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<StoreDto>> GetPageAsync(GetPageStoresQuery query, CancellationToken cancellationToken = default);
}
