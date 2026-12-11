namespace MXERP.Application.Common.Contracts;

/// <summary>
/// 成品度数矩阵导出器: 对应 Java 侧 SkuInfoService.generateEndProductSheets
/// </summary>
/// <remarks>
/// 一个请求 = 一个 (单据号, 产品, 仓库) 组合 = 一个 zip 条目, 条目里是该产品按
/// 负散(-/-)、正散(+/-) 各一张 SPH×CYL 矩阵 sheet。
/// 生成器依赖 Snow.Excel, 实现放基础设施层。
/// </remarks>
public interface IEndProductSheetBuilder
{
    /// <summary>
    /// 生成 zip 包
    /// </summary>
    /// <param name="requests">导出请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>zip 字节流</returns>
    Task<byte[]> BuildZipAsync(IReadOnlyList<EndProductSheetExportRequest> requests, CancellationToken cancellationToken = default);
}
