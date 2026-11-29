using MXERP.Application.Common.Contracts;
using Snow.Application.Dtos;

namespace MXERP.Application.Dictionaries.Queries;

/// <summary>
/// 字典查询服务(对应 Java 的 DictionaryQueryService)
/// </summary>
public interface IDictionaryQueryService
{
    /// <summary>
    /// 按Id查询(含字典项)
    /// </summary>
    /// <param name="id">字典Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>字典响应, 不存在返回 null</returns>
    Task<DictionaryDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询字典(含字典项)
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页响应</returns>
    Task<PagedResultDto<DictionaryDto>> GetPageAsync(GetPageDictionariesQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有字典下拉框列表(按 category 分组, 只保留有字典项的)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>下拉框列表</returns>
    Task<List<ComboBoxDto>> GetComboBoxsAsync(CancellationToken cancellationToken = default);
}
