using MXERP.Application.Abstractions.Integration.Jpdb;
using MXERP.Application.Abstractions.Integration.Mddb;
using MXERP.Application.Abstractions.Integration.Oms;
using MXERP.Application.Stores.Queries;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 按波次号取分拣数据(对应 Java GetSortingDataByWaveCodeQuery)
/// </summary>
public sealed class GetSortingDataByWaveCodeQuery : IQuery<List<SortingDataDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">波次号/客户代码/快递单号/出库批次号</param>
    public GetSortingDataByWaveCodeQuery(string code)
    {
        Code = code;
    }

    /// <summary>
    /// 波次号/客户代码/快递单号/出库批次号
    /// </summary>
    public string Code { get; private set; }
}

/// <summary>
/// 按波次号取分拣数据处理器
/// 与 Java 一致: 依次尝试 门店波次号 / 快递单号 / 出库批次号, 取不到再兜底 OMS 分单信息, 最后回落 MDDB 原始单
/// </summary>
[TransientService]
public sealed class GetSortingDataByWaveCodeQueryHandler : IQueryHandler<GetSortingDataByWaveCodeQuery, List<SortingDataDto>>
{
    private readonly ILeaveStockOrderQueryService _queryService;

    private readonly IStoreQueryService _storeQueryService;

    private readonly IOmsClient _omsClient;

    private readonly IMddb65102Client _mddbClient;

    private readonly IJpdbClient _jpdbClient;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库单查询服务</param>
    /// <param name="storeQueryService">门店查询服务</param>
    /// <param name="omsClient">OMS 分单信息客户端</param>
    /// <param name="mddbClient">MDDB 客户端</param>
    /// <param name="jpdbClient">JPDB 客户端</param>
    public GetSortingDataByWaveCodeQueryHandler(
        ILeaveStockOrderQueryService queryService,
        IStoreQueryService storeQueryService,
        IOmsClient omsClient,
        IMddb65102Client mddbClient,
        IJpdbClient jpdbClient)
    {
        _queryService = queryService;
        _storeQueryService = storeQueryService;
        _omsClient = omsClient;
        _mddbClient = mddbClient;
        _jpdbClient = jpdbClient;
    }

    /// <inheritdoc />
    public async Task<List<SortingDataDto>> HandleAsync(GetSortingDataByWaveCodeQuery query, CancellationToken cancellationToken)
    {
        // 本地: 20 位波次号 / 顺丰快递单号 / 出库批次号
        List<SortingDataDto> local = await _queryService.GetSortingDataAsync(query.Code, cancellationToken);
        if (local.Count > 0)
        {
            return local;
        }

        // 兜底 1: OMS 分单信息
        ApiResult<DistributeOrderInfoResult>? omsResponse = await _omsClient.GetDistributeOrderInfoAsync(query.Code, cancellationToken);
        DistributeOrderInfoResult? oms = omsResponse?.Data;
        if (oms is not null)
        {
            return await BuildSortingFromOmsAsync(oms, cancellationToken);
        }

        // 兜底 2: MDDB 原始单 + JPDB AS501
        return await BuildSortingFromYjjdkAsync(query.Code, cancellationToken);
    }

    /// <summary>
    /// 由 OMS 分单信息构建分拣数据(对应 Java buildSortingFromOms)
    /// </summary>
    /// <param name="oms">OMS 分单信息</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分拣数据列表</returns>
    private async Task<List<SortingDataDto>> BuildSortingFromOmsAsync(DistributeOrderInfoResult oms, CancellationToken cancellationToken)
    {
        // Java: orderNo 长度 >= 11 时取第 7-11 位作为客户代码
        string storeCode = oms.OrderNo is not null && oms.OrderNo.Length >= 11
            ? oms.OrderNo.Substring(6, 5)
            : string.Empty;

        StoreDto store = await RequireStoreAsync(storeCode, cancellationToken);

        string shipmentCode = oms.OrderNo ?? string.Empty;
        bool isSendOn = ContainsZhuanJi(oms.Remark);

        List<SortingDataDto> result = [];

        if ((oms.RQty ?? 0) > 0)
        {
            result.Add(BuildSortingData(store, shipmentCode, oms.RLensType, oms.RQty ?? 0, isSendOn));
        }

        if ((oms.LQty ?? 0) > 0)
        {
            result.Add(BuildSortingData(store, shipmentCode, oms.LLensType, oms.LQty ?? 0, isSendOn));
        }

        return result;
    }

    /// <summary>
    /// 由 MDDB 原始单 + JPDB AS501 构建分拣数据(对应 Java buildSortingFromYjjdk)
    /// </summary>
    /// <param name="serialNumber">客户流水号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分拣数据列表</returns>
    private async Task<List<SortingDataDto>> BuildSortingFromYjjdkAsync(string serialNumber, CancellationToken cancellationToken)
    {
        ApiResult<YjjdkResult>? yjjdkResponse = await _mddbClient.GetYjjdkAsync(serialNumber, cancellationToken);
        YjjdkResult? yjjdk = yjjdkResponse?.Data;
        if (yjjdk is null)
        {
            throw new UserFriendlyException("数据为空!");
        }

        ApiResult<As501OrderResult>? as501Response = await _jpdbClient.GetAs501OrderAsync(yjjdk.CustomerOrderNumber ?? string.Empty, cancellationToken);
        As501OrderResult? as501Order = as501Response?.Data;
        if (as501Order is null)
        {
            throw new UserFriendlyException("原始单数据为空!");
        }

        StoreDto store = await RequireStoreAsync(as501Order.StoreNo ?? string.Empty, cancellationToken);

        string shipmentCode = yjjdk.CustomerOrderNumber ?? string.Empty;
        bool isSendOn = ContainsZhuanJi(yjjdk.Remark);

        List<SortingDataDto> result = [];

        if (yjjdk.QtyR > 0)
        {
            result.Add(BuildSortingData(store, shipmentCode, yjjdk.LensTypeR, yjjdk.QtyR, isSendOn));
        }

        if (yjjdk.QtyL > 0)
        {
            result.Add(BuildSortingData(store, shipmentCode, yjjdk.LensTypeL, yjjdk.QtyL, isSendOn));
        }

        return result;
    }

    /// <summary>
    /// 按客户代码取门店, 缺失直接抛异常
    /// </summary>
    /// <param name="code">客户代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>门店</returns>
    private async Task<StoreDto> RequireStoreAsync(string code, CancellationToken cancellationToken)
    {
        StoreDto? store = await _storeQueryService.GetByCodeAsync(code, cancellationToken);

        return store ?? throw new UserFriendlyException($"门店{code}不存在!");
    }

    /// <summary>
    /// 构建单条分拣数据(对应 Java buildSortingResponse)
    /// </summary>
    /// <param name="store">门店</param>
    /// <param name="shipmentCode">出货单号</param>
    /// <param name="lensCode">镜片编号</param>
    /// <param name="totalQty">总数量</param>
    /// <param name="isSendOn">是否转寄</param>
    /// <returns>分拣数据</returns>
    private static SortingDataDto BuildSortingData(StoreDto store, string shipmentCode, string? lensCode, double totalQty, bool isSendOn)
    {
        string lens = lensCode ?? string.Empty;

        return new SortingDataDto
        {
            WaveCode = shipmentCode,
            ShipmentCode = shipmentCode,
            CustomerCode = store.Code,
            CustomerAddress = store.Address ?? string.Empty,
            CustomerCityCode = store.CityCode ?? string.Empty,
            LensCode = lens,
            LensName = lens,
            TotalQty = totalQty,
            IsSendOn = isSendOn,
        };
    }

    /// <summary>
    /// 备注是否包含转寄
    /// </summary>
    /// <param name="text">备注</param>
    /// <returns>是否包含转寄</returns>
    private static bool ContainsZhuanJi(string? text)
    {
        return text is not null && (text.Contains("转寄", StringComparison.Ordinal) || text.Contains("轉寄", StringComparison.Ordinal));
    }
}
