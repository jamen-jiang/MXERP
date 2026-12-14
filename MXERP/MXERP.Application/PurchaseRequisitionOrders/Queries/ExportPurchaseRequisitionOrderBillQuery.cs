using MXERP.Common.Responses;
using MXERP.Application.Common.Reports;
using MXERP.Application.Abstractions.Reports;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Queries;

/// <summary>
/// 导出申购单打印单据
/// </summary>
/// <remarks>
/// 对应 Java 侧 ExportPurchaseRequisitionOrderBillQuery。
/// </remarks>
public sealed class ExportPurchaseRequisitionOrderBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">申购单Id列表</param>
    public ExportPurchaseRequisitionOrderBillQuery(List<long>? ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 申购单Id列表
    /// </summary>
    public List<long> Ids { get; set; }
}

/// <summary>
/// 导出申购单打印单据处理器
/// </summary>
/// <remarks>
/// 文件名与异常文案对齐 Java: 申购单+时间戳+.fpx / 申购单生成失败! / 申购单模板不存在!。
/// </remarks>
[TransientService]
public sealed class ExportPurchaseRequisitionOrderBillQueryHandler : IQueryHandler<ExportPurchaseRequisitionOrderBillQuery, FileDto>
{
    /// <summary>
    /// 文件名时间格式
    /// </summary>
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    /// <summary>
    /// 响应内容类型
    /// </summary>
    private const string ContentType = "application/octet-stream";

    private readonly IPurchaseRequisitionOrderQueryService _purchaseRequisitionOrderQueryService;
    private readonly IFastReportRenderer _fastReportRenderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseRequisitionOrderQueryService">申购单查询服务</param>
    /// <param name="fastReportRenderer">报表渲染器</param>
    public ExportPurchaseRequisitionOrderBillQueryHandler(
        IPurchaseRequisitionOrderQueryService purchaseRequisitionOrderQueryService,
        IFastReportRenderer fastReportRenderer)
    {
        _purchaseRequisitionOrderQueryService = purchaseRequisitionOrderQueryService;
        _fastReportRenderer = fastReportRenderer;
    }

    /// <summary>
    /// 处理导出申购单打印单据
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件响应</returns>
    public async Task<FileDto> HandleAsync(ExportPurchaseRequisitionOrderBillQuery query, CancellationToken cancellationToken = default)
    {
        List<PurchaseRequisitionOrderDto> models = await _purchaseRequisitionOrderQueryService.GetListByIdsAsync(query.Ids, cancellationToken);

        List<PurchaseRequisitionOrderBillRow> rows = [.. models.Select(ToBillRow)];
        MemoryStream stream = _fastReportRenderer.Render("PurchaseRequisitionOrderBill", rows);
        if (stream is null || stream.Length == 0)
        {
            throw new UserFriendlyException("申购单生成失败!");
        }

        string fileName = "申购单" + DateTime.Now.ToString(FileTimeFormat) + ".fpx";
        return new FileDto(fileName, stream.ToArray(), ContentType);
    }

    /// <summary>
    /// 把申购单响应转成模板行
    /// </summary>
    /// <param name="model">申购单</param>
    /// <returns>模板行</returns>
    private static PurchaseRequisitionOrderBillRow ToBillRow(PurchaseRequisitionOrderDto model)
    {
        static List<ReportAttributeRow> ToAttributes(SortedDictionary<string, object?>? attributes)
        {
            if (attributes is null || attributes.Count == 0)
            {
                return [];
            }

            return [.. attributes.Select(x => new ReportAttributeRow
            {
                Key = x.Key,
                Value = x.Value?.ToString() ?? string.Empty,
            })];
        }

        return new PurchaseRequisitionOrderBillRow
        {
            Number = model.Number,
            SerialNumber = model.SerialNumber,
            DepartmentCode = model.DepartmentCode,
            DepartmentName = model.DepartmentName,
            CompanyCode = model.CompanyCode,
            CompanyName = model.CompanyName,
            CompanyTelephone = string.Empty,
            Qty = model.Qty,
            Remark = model.Remark,
            Creator = model.Creator,
            CreationTime = model.CreationTime,
            CheckedName = model.CheckedName,
            CheckedTime = model.CheckedTime,
            ApprovedName = model.ApprovedName,
            ApprovedOn = model.ApprovedOn,
            PurchaseRequisitionOrderItems = [.. model.PurchaseRequisitionOrderItems.Select(x => new PurchaseRequisitionOrderBillItemRow
            {
                IsFirst = x.IsFirst,
                WeeklyUsage = x.WeeklyUsage,
                CurrentQty = x.CurrentQty,
                Purpose = x.Purpose,
                MustDeliveryOn = x.MustDeliveryOn,
                DeliveryAddress = x.DeliveryAddress,
                DeliveryOn = x.DeliveryOn,
                SpuCode = x.SpuCode ?? string.Empty,
                SpuName = x.SpuName ?? string.Empty,
                SpuDescription = x.SpuDescription ?? string.Empty,
                SupplierCode = x.SupplierCode ?? string.Empty,
                SupplierName = x.SupplierName ?? string.Empty,
                Unit = string.Empty,
                Qty = x.Qty,
                Remark = x.Remark,
                SpuAttributes = ToAttributes(x.SpuAttributes),
            })],
        };
    }
}
