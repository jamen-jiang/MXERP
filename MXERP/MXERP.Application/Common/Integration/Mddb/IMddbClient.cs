using MXERP.Common.Responses;
using Snow.Http.Client;

namespace MXERP.Application.Common.Integration.Mddb;

/// <summary>
/// MDDB 系统 HTTP 客户端契约(对应 Java 侧 <c>MddbHttpApi</c>)
/// <para>65102 / 65127 两个分组共用这套接口, 只是基地址(配置节)不同。</para>
/// </summary>
[HttpExchange]
public interface IMddbClient
{
    /// <summary>
    /// 按序列号查询眼镜订单
    /// </summary>
    [GetExchange("/api/Yjjdk/Get")]
    Task<ApiDto<YjjdkResult>> GetYjjdkAsync([Query("serialNumber")] string serialNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按客户单号查询眼镜订单
    /// </summary>
    [GetExchange("/api/Yjjdk/GetFromCustomerOrderNumber")]
    Task<ApiDto<YjjdkResult>> GetYjjdkFromCustomerOrderNumberAsync([Query("customerOrderNumber")] string customerOrderNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 JINS 镜片基础数据
    /// </summary>
    [GetExchange("/api/BaseJinsLens/Get")]
    Task<ApiDto<BaseJinsLensResult>> GetBaseJinsLensAsync([Query("jz")] string salesSpuCode, [Query("sph")] int sph, [Query("cyl")] int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 JINS 台湾镜片基础数据
    /// </summary>
    [GetExchange("/api/BaseJinsLensTw/Get")]
    Task<ApiDto<BaseJinsLensTwResult>> GetBaseJinsLensTwAsync([Query("jz")] string salesSpuCode, [Query("sph")] int sph, [Query("cyl")] int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 KT 镜片基础数据
    /// </summary>
    [GetExchange("/api/BaseKtLens/Get")]
    Task<ApiDto<BaseKtLensResult>> GetBaseKtLensAsync([Query("jz")] string salesSpuCode, [Query("sph")] int sph, [Query("cyl")] int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 TW OD 镜片基础数据
    /// </summary>
    [GetExchange("/api/BaseTwOdLens/Get")]
    Task<ApiDto<BaseTwOdLensResult>> GetBaseTwOdLensAsync([Query("jz")] string salesSpuCode, [Query("sph")] int sph, [Query("cyl")] int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 Rodenstock 镜片基础数据
    /// </summary>
    [GetExchange("/api/BaseRodenstockLens/Get")]
    Task<ApiDto<BaseRodenstockLensResult>> GetBaseRodenstockLensAsync([Query("jz")] string salesSpuCode, [Query("sph")] int sph, [Query("cyl")] int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 Suminda 镜片基础数据 2
    /// </summary>
    [GetExchange("/api/BaseSumindaLens2/Get")]
    Task<ApiDto<BaseSumindaLens2Result>> GetBaseSumindaLens2Async([Query("jz")] string salesSpuCode, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 Suminda 镜片基础数据 1
    /// </summary>
    [GetExchange("/api/BaseSumindaLens1/Get")]
    Task<ApiDto<BaseSumindaLens1Result>> GetBaseSumindaLens1Async([Query("sph")] int sph, [Query("cyl")] int cyl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询 AS214 镜片基础数据
    /// </summary>
    [GetExchange("/api/BaseAs214Lens/Get")]
    Task<ApiDto<BaseAs214LensResult>> GetBaseAs214LensAsync([Query("jz")] string salesSpuCode, [Query("sph")] int sph, [Query("cyl")] int cyl, CancellationToken cancellationToken = default);
}
