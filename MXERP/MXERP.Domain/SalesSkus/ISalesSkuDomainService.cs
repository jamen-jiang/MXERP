using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;

namespace MXERP.Domain.SalesSkus;

/// <summary>
/// 销售SKU领域服务接口
/// </summary>
public interface ISalesSkuDomainService
{
    /// <summary>
    /// 创建销售SKU(入参为Id, 不解析Code)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售SKU聚合</returns>
    Task<SalesSku> CreateAsync(string productType, long salesSpuId, string? opc, SpecAttributeVO? specAttributes, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken = default);

    /// <summary>
    /// 导入生成(存在则修改, 不存在则新建)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="specAttributes">关键属性</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售SKU聚合</returns>
    Task<SalesSku> ImportGenerateAsync(string productType, long salesSpuId, string? opc, SpecAttributeVO? specAttributes, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken = default);

    /// <summary>
    /// 修改(按Id查询后修改)
    /// </summary>
    /// <param name="id">销售SKU Id</param>
    /// <param name="opc">Opc</param>
    /// <param name="otherAttributes">非关键属性</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售SKU聚合</returns>
    Task<SalesSku> ModifyAsync(long id, string? opc, SortedDictionary<string, object?>? otherAttributes, CancellationToken cancellationToken = default);

    /// <summary>
    /// 从销售产品生成销售SKU(按产品类型分流)
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>需要持久化的聚合列表(含新增 + 已标记删除的)</returns>
    Task<List<SalesSku>> CreateFromSalesSpuAsync(long salesSpuId, CancellationToken cancellationToken = default);
}
