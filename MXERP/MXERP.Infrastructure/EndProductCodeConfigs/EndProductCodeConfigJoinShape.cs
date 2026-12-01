using EndProductCodeConfigEntity = MXERP.Domain.EndProductCodeConfigs.EndProductCodeConfig;
using SpuEntity = MXERP.Domain.Spus.Spu;

namespace MXERP.Infrastructure.EndProductCodeConfigs;

/// <summary>
/// 「成品代码配置左连接产品」的中间形状: 供 Mapster 投影成 <see cref="MXERP.Application.EndProductCodeConfigs.Queries.EndProductCodeConfigDto"/>
/// </summary>
public sealed class EndProductCodeConfigJoinShape
{
    /// <summary>
    /// 成品代码配置
    /// </summary>
    public EndProductCodeConfigEntity Config { get; set; } = default!;

    /// <summary>
    /// 产品(左连接, 可能为 null)
    /// </summary>
    public SpuEntity? Spu { get; set; }
}
