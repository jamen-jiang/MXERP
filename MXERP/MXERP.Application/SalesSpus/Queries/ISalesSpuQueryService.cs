using MXERP.Application.Common.Dtos;
using Snow.Application.Dtos;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 销售产品查询服务接口(对应 Java SalesSpuQueryService)
/// </summary>
public interface ISalesSpuQueryService
{
    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">销售产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品响应, 不存在返回 null</returns>
    Task<SalesSpuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按产品类型+客户分组Id+代码查询
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="customerGroupId">客户分组Id</param>
    /// <param name="code">代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品响应, 不存在返回 null</returns>
    Task<SalesSpuDto?> GetByProductTypeAndCustomerGroupIdAndCodeAsync(string productType, long customerGroupId, string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询销售产品
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SalesSpuDto>> GetPageAsync(GetPageSalesSpusQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询销售产品列表
    /// </summary>
    /// <param name="query">列表查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品响应列表</returns>
    Task<List<SalesSpuDto>> GetListAsync(GetSalesSpusQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取下拉框项(code 去重, 按 code 升序)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>下拉框项列表</returns>
    Task<List<ComboBoxItemDto>> GetComboBoxItemsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询销售产品具体信息列表(用于导出, 按分配项展开)
    /// </summary>
    /// <param name="ids">销售产品Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>具体信息列表</returns>
    Task<List<SalesSpuSpecificInfoDto>> GetSpecificInfosAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default);
}
