using MXERP.Common.Responses;
using MXERP.Application.Common.Reports;
using MXERP.Application.Abstractions.Reports;
using MXERP.Application.Companies.Queries;
using MXERP.Domain.Companies;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 导出采购单打印单据
/// </summary>
/// <remarks>
/// 对应 Java 侧 ExportPurchaseOrderBillQuery。
/// </remarks>
public sealed class ExportPurchaseOrderBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购单Id</param>
    public ExportPurchaseOrderBillQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 采购单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 导出采购单打印单据处理器
/// </summary>
/// <remarks>
/// Java 侧走 ReportGateway.exportFastReport 渲染 .frx; .NET 侧用 FastReportRenderer 渲染同一套模板,
/// 文件名与异常文案保持一致(采购单+时间戳+.fpx / 采购单生成失败!)。
/// </remarks>
[TransientService]
public sealed class ExportPurchaseOrderBillQueryHandler : IQueryHandler<ExportPurchaseOrderBillQuery, FileDto>
{
    /// <summary>
    /// 文件名时间格式
    /// </summary>
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    /// <summary>
    /// 响应内容类型
    /// </summary>
    private const string ContentType = "application/octet-stream";

    private readonly IPurchaseOrderQueryService _purchaseOrderQueryService;
    private readonly ICompanyQueryService _companyQueryService;
    private readonly IFastReportRenderer _fastReportRenderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseOrderQueryService">采购单查询服务</param>
    /// <param name="companyQueryService">公司查询服务</param>
    /// <param name="fastReportRenderer">报表渲染器</param>
    public ExportPurchaseOrderBillQueryHandler(
        IPurchaseOrderQueryService purchaseOrderQueryService,
        ICompanyQueryService companyQueryService,
        IFastReportRenderer fastReportRenderer)
    {
        _purchaseOrderQueryService = purchaseOrderQueryService;
        _companyQueryService = companyQueryService;
        _fastReportRenderer = fastReportRenderer;
    }

    /// <summary>
    /// 处理导出采购单打印单据
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件响应</returns>
    public async Task<FileDto> HandleAsync(ExportPurchaseOrderBillQuery query, CancellationToken cancellationToken = default)
    {
        PurchaseOrderDto? model = await _purchaseOrderQueryService.GetByIdAsync(query.Id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("采购单不存在!");
        }

        CompanyDto? company = await _companyQueryService.GetByIdAsync(model.CompanyId, cancellationToken);
        bool isInternational = company is not null
            && string.Equals(company.Region, nameof(CompanyRegionEnum.International), StringComparison.OrdinalIgnoreCase);
        string templateName = isInternational ? "PurchaseOrderBill_International" : "PurchaseOrderBill";

        List<PurchaseOrderBillRow> rows = [ToBillRow(model, company)];
        MemoryStream stream = _fastReportRenderer.Render(templateName, rows);
        if (stream is null || stream.Length == 0)
        {
            throw new UserFriendlyException("采购单生成失败!");
        }

        string fileName = "采购单" + DateTime.Now.ToString(FileTimeFormat) + ".fpx";
        return new FileDto(fileName, stream.ToArray(), ContentType);
    }

    /// <summary>
    /// 把采购单响应转成模板行
    /// </summary>
    /// <param name="model">采购单</param>
    /// <param name="company">公司(可空)</param>
    /// <returns>模板行</returns>
    private static PurchaseOrderBillRow ToBillRow(PurchaseOrderDto model, CompanyDto? company)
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

        return new PurchaseOrderBillRow
        {
            Number = model.Number,
            SerialNumber = model.SerialNumber,
            RelationType = model.RelationType,
            RelationNumber = model.RelationNumber,
            CompanyCode = model.CompanyCode,
            CompanyName = model.CompanyName,
            CompanyShortName = model.CompanyShortName,
            CompanyTelephone = string.IsNullOrEmpty(model.CompanyTelephone) ? company?.Telephone ?? string.Empty : model.CompanyTelephone,
            CompanyFax = string.IsNullOrEmpty(model.CompanyFax) ? company?.Fax ?? string.Empty : model.CompanyFax,
            CompanyAddress = string.IsNullOrEmpty(model.CompanyAddress) ? company?.Address ?? string.Empty : model.CompanyAddress,
            SupplierCode = model.SupplierCode,
            SupplierName = model.SupplierName,
            SupplierTelephone = model.SupplierTelephone,
            SupplierFax = model.SupplierFax,
            SupplierContactPerson = model.SupplierContactPerson,
            SupplierAddress = model.SupplierAddress,
            Qty = model.Qty,
            Money = model.Money,
            PayMode = model.PayMode,
            DeliveryMode = model.DeliveryMode,
            DeliveryOn = model.DeliveryOn,
            Deliveryer = model.Deliveryer,
            DeliveryerTelephone = model.DeliveryerTelephone,
            DeliveryArea = model.DeliveryArea,
            DeliveryAddress = model.DeliveryAddress,
            Purpose = model.Purpose,
            Remark = model.Remark,
            Creator = model.Creator,
            CreationTime = model.CreationTime,
            SkuInfos = [.. model.SkuInfos.Select(x => new PurchaseOrderBillItemRow
            {
                SpuCode = x.SpuCode ?? string.Empty,
                SpuName = x.SpuName ?? string.Empty,
                SpuDescription = x.SpuDescription ?? string.Empty,
                Unit = x.Unit ?? string.Empty,
                Qty = x.Qty,
                Price = x.Price,
                TaxRate = (double)(x.TaxRate ?? 0m),
                Discount = x.Discount ?? 0d,
                Money = x.Money,
                SpuAttributes = ToAttributes(x.SpuAttributes),
            })],
        };
    }
}
