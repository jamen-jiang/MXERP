using MXERP.Application.Common.Dtos;
using MXERP.Application.Common.Excel;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Basics.Queries;

/// <summary>
/// Excel 转 SKU 明细: 对应 Java 侧 GetSkuInfosQuery
/// </summary>
/// <remarks>
/// 文件内容无法走 JSON 绑定, 由控制器读 IFormFile 后塞进 File 属性。
/// </remarks>
public sealed class GetSkuInfosQuery : IQuery<List<SkuInfoDto>>
{
    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long? SalesSpuId { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 上传的 Excel 内容
    /// </summary>
    public Stream? File { get; set; }
}

/// <summary>
/// Excel 转 SKU 明细处理器
/// </summary>
[TransientService]
public sealed class GetSkuInfosQueryHandler : IQueryHandler<GetSkuInfosQuery, List<SkuInfoDto>>
{
    private readonly ISkuInfoService _skuInfoService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuInfoService">Sku 明细服务</param>
    public GetSkuInfosQueryHandler(ISkuInfoService skuInfoService)
    {
        _skuInfoService = skuInfoService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU 明细列表</returns>
    public async Task<List<SkuInfoDto>> HandleAsync(GetSkuInfosQuery query, CancellationToken cancellationToken)
    {
        if (query.File is null)
        {
            throw new UserFriendlyException("文件不允许为空!");
        }

        try
        {
            return await _skuInfoService.ReadRangesExcelAsync(query.File, query.SalesSpuId, query.SpuId, cancellationToken);
        }
        catch (IOException exception)
        {
            throw new UserFriendlyException("文件读取失败: " + exception.Message);
        }
    }
}
