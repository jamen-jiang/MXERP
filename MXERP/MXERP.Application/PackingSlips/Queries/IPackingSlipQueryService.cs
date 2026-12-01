using Snow.Application.Dtos;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 装箱单查询服务: 对应 Java 侧 PackingSlipQueryService
/// </summary>
public interface IPackingSlipQueryService
{
    /// <summary>
    /// 按Id取装箱单
    /// </summary>
    /// <param name="id">装箱单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>装箱单, 不存在返回 null</returns>
    Task<PackingSlipDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询装箱单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<PackingSlipDto>> GetPageAsync(GetPagePackingSlipsQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按条件取装箱单列表(导出用)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>装箱单列表</returns>
    Task<List<PackingSlipDto>> GetListAsync(PackingSlipQueryRequest query, CancellationToken cancellationToken = default);
}
