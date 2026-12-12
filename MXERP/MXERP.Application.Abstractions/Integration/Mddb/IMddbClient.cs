using MXERP.Common.Responses;
using Snow.Application.Dtos;

namespace MXERP.Application.Abstractions.Integration.Mddb;

/// <summary>
/// MDDB 系统 HTTP 客户端契约(对应 Java 侧 <c>MddbHttpApi</c>)
/// <para>65102 / 65127 两个分组共用这套接口, 只是基地址(配置节)不同。</para>
/// </summary>
public interface IMddbClient
{
    /// <summary>
    /// 按序列号查询眼镜订单
    /// </summary>
    Task<ApiResult<YjjdkResult>> GetYjjdkAsync(string serialNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按客户单号查询眼镜订单
    /// </summary>
    Task<ApiResult<YjjdkResult>> GetYjjdkFromCustomerOrderNumberAsync(string customerOrderNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 JINS 镜片基础数据
    /// </summary>
    Task<ApiResult<BaseJinsLensResult>> GetBaseJinsLensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 JINS 台湾镜片基础数据
    /// </summary>
    Task<ApiResult<BaseJinsLensTwResult>> GetBaseJinsLensTwAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 KT 镜片基础数据
    /// </summary>
    Task<ApiResult<BaseKtLensResult>> GetBaseKtLensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 TW OD 镜片基础数据
    /// </summary>
    Task<ApiResult<BaseTwOdLensResult>> GetBaseTwOdLensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 Rodenstock 镜片基础数据
    /// </summary>
    Task<ApiResult<BaseRodenstockLensResult>> GetBaseRodenstockLensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 Suminda 镜片基础数据 2
    /// </summary>
    Task<ApiResult<BaseSumindaLens2Result>> GetBaseSumindaLens2Async(string salesSpuCode, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 Suminda 镜片基础数据 1
    /// </summary>
    Task<ApiResult<BaseSumindaLens1Result>> GetBaseSumindaLens1Async(int sph, int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 AS214 镜片基础数据
    /// </summary>
    Task<ApiResult<BaseAs214LensResult>> GetBaseAs214LensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default);
}
