using Snow.Application.Dtos;

namespace MXERP.Application.SerialNumbers.Queries;

/// <summary>
/// 流水号查询服务接口(对应 Java 的 SerialNumberQueryService)
/// </summary>
public interface ISerialNumberQueryService
{
    /// <summary>
    /// 按Id查询流水号
    /// </summary>
    /// <param name="id">流水号Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>流水号, 不存在返回 null</returns>
    Task<SerialNumberDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询流水号
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SerialNumberDto>> GetPageAsync(GetPageSerialNumbersQuery query, CancellationToken cancellationToken = default);
}

