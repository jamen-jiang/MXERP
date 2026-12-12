using MXERP.Application.Abstractions.Integration.Jpdb;
using MXERP.Application.Abstractions.Integration.Mddb;
using MXERP.Application.Common.PackingSlips;
using MXERP.Application.PackingSlips.Commands;
using MXERP.Common.Responses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Infrastructure.PackingSlips;

/// <summary>
/// 装箱单原始单数据源的真实实现: JPDB(AS501) + MDDB65102
/// </summary>
/// <remarks>
/// 逐字段对齐 Java PackingSlipService 的 buildAddCommand / buildImportCommand:
/// orderNumber 取本地单号, customerOrderNumber 取 AS501 的 orderNumber, storeCode 取 AS501 的 storeNo,
/// orderer 取 AS501 的 customerName, 数值型按 Java 的 intOrDefault / doubleToInt 语义(null 视为 0, double 截断取整)。
/// </remarks>
[SingletonService]
public sealed class JpdbPackingSlipOrderSource : IPackingSlipOrderSource
{
    private readonly IMddb65102Client _mddb65102Client;
    private readonly IJpdbClient _jpdbClient;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="mddb65102Client">MDDB65102 客户端</param>
    /// <param name="jpdbClient">JPDB(AS501) 客户端</param>
    public JpdbPackingSlipOrderSource(IMddb65102Client mddb65102Client, IJpdbClient jpdbClient)
    {
        _mddb65102Client = mddb65102Client;
        _jpdbClient = jpdbClient;
    }

    /// <inheritdoc />
    public async Task<string?> GetCustomerOrderNumberByColNumberAsync(string colNumber, CancellationToken cancellationToken = default)
    {
        ApiResult<YjjdkResult>? response = await _mddb65102Client.GetYjjdkAsync(colNumber, cancellationToken);
        EnsureSuccess(response, string.Empty);

        return response?.Data?.CustomerOrderNumber;
    }

    /// <inheritdoc />
    public async Task<string?> GetSerialNumberByCustomerOrderNumberAsync(string customerOrderNumber, CancellationToken cancellationToken = default)
    {
        ApiResult<YjjdkResult>? response = await _mddb65102Client.GetYjjdkFromCustomerOrderNumberAsync(customerOrderNumber, cancellationToken);

        return response?.Data?.SerialNumber;
    }

    /// <inheritdoc />
    public async Task<PackingSlipPayload?> GetByOrderNumberAsync(string number, string customerOrderNumber, CancellationToken cancellationToken = default)
    {
        ApiResult<As501OrderResult>? response = await _jpdbClient.GetAs501OrderAsync(customerOrderNumber, cancellationToken);
        EnsureSuccess(response, "获取原始单数据失败!");

        As501OrderResult? data = response?.Data;

        if (data is null)
        {
            return null;
        }

        return new PackingSlipPayload
        {
            OrderNumber = number,
            CustomerOrderNumber = data.OrderNumber ?? string.Empty,
            StoreCode = data.StoreNo ?? string.Empty,
            Orderer = data.CustomerName,
            Brand = data.Brand,
            Coating = data.Coating ?? string.Empty,
            Uv = data.Uv ?? false,
            Hard = data.Hard ?? false,
            SalesLensCodeR = data.RLensCode ?? string.Empty,
            SalesLensNameR = data.RLensName ?? string.Empty,
            IsRxR = data.RIsRx ?? false,
            DiameterR = (int)(data.RDiameter ?? 0),
            QtyR = data.RQty ?? 0,
            SphR = data.RSph,
            CylR = data.RCyl,
            AxisR = data.RAxis ?? 0,
            AddR = data.RAdd,
            Prism1R = data.RPrism1,
            Base1R = data.RBase1,
            Prism2R = data.RPrism2,
            Base2R = data.RBase2,
            EtR = data.REt,
            BcR = data.RBc,
            DecenterR = data.RDecenter,
            AngleR = data.RAngle,
            DistanceR = data.RDistance,
            ThicknessR = data.RThickness,
            ColourR = data.RColour,
            IntermediateDistanceR = data.RIintermediateDistance,
            ReadingDistanceR = data.RRreadingDistance,
            VertexDistanceR = data.RVvertexDistance,
            WrapAngleR = data.RWwrapAngle,
            TiltAngleR = data.RTtiltAngle,
            PdR = data.RPd,
            EyePointR = data.REyePoint,
            FreamDataBoxAR = data.RFreamDataBoxA,
            FreamDataBoxBR = data.RFreamDataBoxB,
            FreamDataBoxEDR = data.RFreamDataBoxEd,
            DblR = data.RDbl,
            MirrorCoatingR = data.RMirrorCoating,
            SalesLensCodeL = data.LLensCode ?? string.Empty,
            SalesLensNameL = data.LLensName ?? string.Empty,
            IsRxL = data.LIsRx ?? false,
            DiameterL = (int)(data.LDiameter ?? 0),
            QtyL = data.LQty ?? 0,
            SphL = data.LSph,
            CylL = data.LCyl,
            AxisL = data.LAxis ?? 0,
            AddL = data.LAdd,
            Prism1L = data.LPrism1,
            Base1L = data.LBase1,
            Prism2L = data.LPrism2,
            Base2L = data.LBase2,
            EtL = data.LEt,
            BcL = data.LBc,
            DecenterL = data.LDecenter,
            AngleL = data.LAngle,
            DistanceL = data.LDistance,
            ThicknessL = data.LThickness,
            ColourL = data.LColour,
            IntermediateDistanceL = data.LIintermediateDistance,
            ReadingDistanceL = data.LRreadingDistance,
            VertexDistanceL = data.LVvertexDistance,
            WrapAngleL = data.LWwrapAngle,
            TiltAngleL = data.LTtiltAngle,
            PdL = data.LPd,
            EyePointL = data.LEyePoint,
            FreamDataBoxAL = data.LFreamDataBoxA,
            FreamDataBoxBL = data.LFreamDataBoxB,
            FreamDataBoxEDL = data.LFreamDataBoxEd,
            DblL = data.LDbl,
            MirrorCoatingL = data.LMirrorCoating,
            Remark = data.Remark,
        };
    }

    /// <summary>
    /// 校验对方返回的状态: 失败时抛 BusinessException(优先对方 message)
    /// </summary>
    private static void EnsureSuccess<T>(ApiResult<T>? response, string fallbackMessage)
    {
        if (response is not null && response.IsSuccess)
        {
            return;
        }

        string message = response is null || response.Message.IsNullOrWhiteSpace() ? fallbackMessage : response.Message;

        throw new UserFriendlyException(message);
    }
}
