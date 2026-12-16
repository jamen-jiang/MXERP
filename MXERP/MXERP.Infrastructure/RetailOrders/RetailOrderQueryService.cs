using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.RetailOrders;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Infrastructure.RetailOrders;

/// <summary>
/// 散镜订单查询服务实现: 对齐 Java 侧 RetailOrderQueryServiceImpl + RetailOrderQueryMapper.xml 的语义
/// </summary>
[ScopedService]
public sealed class RetailOrderQueryService : IRetailOrderQueryService
{
    /// <summary>
    /// SMD 公司Id(Java 侧常量 SMD_COMPANY_ID)
    /// </summary>
    private const long SmdCompanyId = 349L;

    /// <summary>
    /// 右眼标识
    /// </summary>
    private const string EyeTypeR = "R";

    /// <summary>
    /// 左眼标识
    /// </summary>
    private const string EyeTypeL = "L";

    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public RetailOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<RetailOrderDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        RetailOrderSummary? view = await _context
            .RetailOrderSummary.IgnoreAutoIncludes()
            .FirstOrDefaultAsync(x => x.RetailOrder.Id == id, cancellationToken);
        if (view is null)
        {
            throw new UserFriendlyException("散镜订单不存在!");
        }

        return ToDto(view);
    }

    /// <inheritdoc />
    public async Task<RetailOrderDto?> GetByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    )
    {
        RetailOrderSummary? view = await _context
            .RetailOrderSummary.IgnoreAutoIncludes()
            .FirstOrDefaultAsync(x => x.RetailOrder.Number == number, cancellationToken);
        if (view is null)
        {
            throw new UserFriendlyException($"散镜订单{number}不存在!");
        }

        return ToDto(view);
    }

    /// <inheritdoc />
    public async Task<RetailOrderDto?> GetCanLeaveStockByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    )
    {
        RetailOrderSummary? view = await _context
            .RetailOrderSummary.IgnoreAutoIncludes()
            .FirstOrDefaultAsync(x => x.RetailOrder.Number == number, cancellationToken);
        if (view is null)
        {
            throw new UserFriendlyException($"散镜订单{number}不存在!");
        }

        if (view.RetailOrder.Status != nameof(RetailOrderStatusEnum.Delivery))
        {
            throw new UserFriendlyException($"散镜订单{number}不是待出库状态!");
        }

        return ToDto(view);
    }

    /// <inheritdoc />
    public async Task<List<RetailOrderDto>> GetListByIdsAsync(
        IEnumerable<long> ids,
        CancellationToken cancellationToken = default
    )
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        List<RetailOrderSummary> views = await _context
            .RetailOrderSummary.IgnoreAutoIncludes()
            .Where(x => idList.Contains(x.RetailOrder.Id))
            .OrderByDescending(x => x.RetailOrder.CreationTime)
            .ToListAsync(cancellationToken);
        return views.Select(ToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<RetailOrderDto>> GetPageAsync(
        GetPageRetailOrdersQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<RetailOrderSummary> filtered = _context.RetailOrderSummary.IgnoreAutoIncludes();
        filtered = filtered.WhereIf(
            !query.Number.IsNullOrWhiteSpace(),
            x => x.RetailOrder.Number.Contains(query.Number!)
        );
        if (!query.Group.IsNullOrWhiteSpace())
        {
            filtered = filtered.Where(x => x.RetailOrder.CompanyId != SmdCompanyId);
            filtered = string.Equals(
                query.Group,
                nameof(CompanyGroupEnum.Other),
                StringComparison.Ordinal
            )
                ? filtered.Where(x =>
                    x.Company.Group != null
                    && x.Company.Group != nameof(CompanyGroupEnum.Overseas)
                    && x.Company.Group != nameof(CompanyGroupEnum.Sea)
                )
                : filtered.Where(x => x.Company.Group == query.Group);
        }

        filtered = filtered.WhereIf(
            !query.OutArea.IsNullOrWhiteSpace(),
            x => x.RetailOrder.OutArea == query.OutArea
        );
        filtered = filtered.WhereIf(
            !query.CustomerOrderNumber.IsNullOrWhiteSpace(),
            x => x.RetailOrder.CustomerOrderNumber.Contains(query.CustomerOrderNumber!)
        );
        filtered = filtered.WhereIf(
            !query.CustomerPONumber.IsNullOrWhiteSpace(),
            x => x.RetailOrder.CustomerPONumber!.Contains(query.CustomerPONumber!)
        );
        filtered = filtered.WhereIf(
            !query.DocumentaryBarCode.IsNullOrWhiteSpace(),
            x => x.RetailOrder.DocumentaryBarCode!.Contains(query.DocumentaryBarCode!)
        );
        filtered = filtered.WhereIf(
            query.StoreId is not null,
            x => x.RetailOrder.StoreId == query.StoreId
        );
        filtered = filtered.WhereIf(
            !query.StoreCityCode.IsNullOrWhiteSpace(),
            x => x.Store.CityCode == query.StoreCityCode
        );
        filtered = filtered.WhereIf(
            query.CompanyId is not null,
            x => x.RetailOrder.CompanyId == query.CompanyId
        );
        filtered = filtered.WhereIf(
            !query.Coating.IsNullOrWhiteSpace(),
            x => x.RetailOrder.Process.Coating == query.Coating
        );
        filtered = filtered.WhereIf(
            query.IsPrinted is not null,
            x => x.RetailOrder.IsPrinted == query.IsPrinted
        );
        filtered = filtered.WhereIf(
            !query.Status.IsNullOrWhiteSpace(),
            x => x.RetailOrder.Status == query.Status
        );
        filtered = filtered.WhereIf(
            query.Status.IsNullOrWhiteSpace(),
            x => x.RetailOrder.Status != nameof(RetailOrderStatusEnum.Canceled)
        );
        filtered = filtered.WhereIf(
            !query.Creator.IsNullOrWhiteSpace(),
            x => x.RetailOrder.Creator.Contains(query.Creator!)
        );
        filtered = filtered.WhereIf(
            query.CreationTimeStart is not null,
            x => x.RetailOrder.CreationTime >= query.CreationTimeStart
        );
        filtered = filtered.WhereIf(
            query.CreationTimeEnd is not null,
            x => x.RetailOrder.CreationTime <= query.CreationTimeEnd
        );
        filtered = filtered.WhereIf(
            query.FinishedTimeStart is not null,
            x => x.RetailOrder.FinishedTime >= query.FinishedTimeStart
        );
        filtered = filtered.WhereIf(
            query.FinishedTimeEnd is not null,
            x => x.RetailOrder.FinishedTime <= query.FinishedTimeEnd
        );
        filtered = filtered.WhereIf(
            query.NotInIds.Count > 0,
            x => !query.NotInIds.Contains(x.RetailOrder.Id)
        );

        IQueryable<RetailOrderItemSummary> itemQueryable = _context.RetailOrderItemSummary;
        if (HasEyeFilter(query, EyeTypeR))
        {
            IQueryable<long> matchedR = BuildEyeQueryable(itemQueryable, query, EyeTypeR)
                .Select(x => x.RetailOrderItem.RetailOrderId);
            filtered = filtered.Where(x => matchedR.Contains(x.RetailOrder.Id));
        }

        if (HasEyeFilter(query, EyeTypeL))
        {
            IQueryable<long> matchedL = BuildEyeQueryable(itemQueryable, query, EyeTypeL)
                .Select(x => x.RetailOrderItem.RetailOrderId);
            filtered = filtered.Where(x => matchedL.Contains(x.RetailOrder.Id));
        }

        IQueryable<RetailOrderTracking> trackingQueryable = _context.RetailOrderTracking;
        if (!query.Reason.IsNullOrWhiteSpace())
        {
            IQueryable<LatestTrackingRow> latestQueryable = trackingQueryable
                .GroupBy(x => x.RetailOrderId)
                .Select(g => new LatestTrackingRow
                {
                    RetailOrderId = g.Key,
                    CreationTime = g.Max(x => x.CreationTime),
                });
            IQueryable<long> reasonMatched =
                from tracking in trackingQueryable
                join latest in latestQueryable
                    on new { tracking.RetailOrderId, tracking.CreationTime } equals new
                    {
                        latest.RetailOrderId,
                        latest.CreationTime,
                    }
                where tracking.Reason == query.Reason
                select tracking.RetailOrderId;
            filtered = filtered.Where(x => reasonMatched.Contains(x.RetailOrder.Id));
        }

        filtered = filtered.WhereIf(
            query.NoInputWorkStepId is not null,
            x =>
                !trackingQueryable.Any(t =>
                    t.RetailOrderId == x.RetailOrder.Id
                    && t.WorkStepId == query.NoInputWorkStepId.GetValueOrDefault()
                )
        );

        filtered = filtered.WhereIf(
            query.InputWorkStepId is not null,
            x =>
                trackingQueryable.Any(t =>
                    t.RetailOrderId == x.RetailOrder.Id
                    && t.WorkStepId == query.InputWorkStepId.GetValueOrDefault()
                )
        );

        IQueryable<LeaveStockBatch> batchQueryable = _context.LeaveStockBatch;
        string relationType = nameof(BusinessOrderTypeEnum.RetailOrder);
        filtered = filtered
            .WhereIf(
                query.IsBilling == true,
                x =>
                    batchQueryable.Any(b =>
                        b.RelationId == x.RetailOrder.Id
                        && b.RelationType == relationType
                        && b.Status == nameof(LeaveStockBatchStatusEnum.BillIssued)
                    )
            )
            .WhereIf(
                query.IsBilling == false,
                x =>
                    batchQueryable.Any(b =>
                        b.RelationId == x.RetailOrder.Id
                        && b.RelationType == relationType
                        && (
                            b.Status == nameof(LeaveStockBatchStatusEnum.Pending)
                            || b.Status == nameof(LeaveStockBatchStatusEnum.Finished)
                        )
                    )
            );

        int totalCount = await filtered.CountAsync(cancellationToken);
        List<RetailOrderSummary> views = await filtered
            .OrderByDescending(x => x.RetailOrder.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);
        List<RetailOrderDto> list = views.Select(ToDto).ToList();
        return new PagedResultDto<RetailOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<EveryDayOrderQtyDto>> GetEveryDayQtyAsync(
        CancellationToken cancellationToken = default
    )
    {
        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(1);
        IQueryable<RetailOrder> orderQueryable = _context.RetailOrder.IgnoreAutoIncludes();
        IQueryable<Company> companyQueryable = _context.Company;

        double overseas = await SumQtyByGroupAsync(
            orderQueryable,
            companyQueryable,
            nameof(CompanyGroupEnum.Overseas),
            start,
            end,
            cancellationToken
        );
        double sea = await SumQtyByGroupAsync(
            orderQueryable,
            companyQueryable,
            nameof(CompanyGroupEnum.Sea),
            start,
            end,
            cancellationToken
        );
        double other = await SumQtyExcludeGroupsAsync(
            orderQueryable,
            companyQueryable,
            [nameof(CompanyGroupEnum.Overseas), nameof(CompanyGroupEnum.Sea)],
            start,
            end,
            cancellationToken
        );
        double smd = await SumQtyByCompanyAsync(
            orderQueryable,
            SmdCompanyId,
            start,
            end,
            cancellationToken
        );
        double domestic = await SumQtyByGroupAsync(
            orderQueryable,
            companyQueryable,
            nameof(CompanyGroupEnum.Domestic),
            start,
            end,
            cancellationToken
        );
        string smdName =
            await companyQueryable
                .Where(x => x.Id == SmdCompanyId)
                .Select(x => x.Code)
                .FirstOrDefaultAsync(cancellationToken)
            ?? string.Empty;

        return
        [
            new EveryDayOrderQtyDto
            {
                Name = "海外",
                Group = nameof(CompanyGroupEnum.Overseas),
                Value = overseas,
            },
            new EveryDayOrderQtyDto
            {
                Name = "东南亚",
                Group = nameof(CompanyGroupEnum.Sea),
                Value = sea,
            },
            new EveryDayOrderQtyDto
            {
                Name = "其他分工厂",
                Group = nameof(CompanyGroupEnum.Other),
                Value = other,
            },
            new EveryDayOrderQtyDto
            {
                Name = smdName,
                CompanyId = SmdCompanyId,
                Value = smd,
            },
            new EveryDayOrderQtyDto
            {
                Name = "国内",
                Group = nameof(CompanyGroupEnum.Domestic),
                Value = domestic,
            },
        ];
    }

    /// <summary>
    /// 按公司组别统计来单量(排除 SMD 公司)
    /// </summary>
    private static async Task<double> SumQtyByGroupAsync(
        IQueryable<RetailOrder> orderQueryable,
        IQueryable<Company> companyQueryable,
        string groupName,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken
    )
    {
        double? value = await (
            from order in orderQueryable
            join company in companyQueryable on order.CompanyId equals company.Id
            where
                order.CreationTime >= start
                && order.CreationTime <= end
                && company.Group == groupName
                && company.Id != SmdCompanyId
            select (double?)order.Qty
        ).SumAsync(cancellationToken);
        return value ?? 0;
    }

    /// <summary>
    /// 排除指定组别与 SMD 公司后的来单量
    /// </summary>
    private static async Task<double> SumQtyExcludeGroupsAsync(
        IQueryable<RetailOrder> orderQueryable,
        IQueryable<Company> companyQueryable,
        IReadOnlyCollection<string> excludeGroups,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken
    )
    {
        List<string> groups = excludeGroups.ToList();
        double? value = await (
            from order in orderQueryable
            join company in companyQueryable on order.CompanyId equals company.Id
            where
                order.CreationTime >= start
                && order.CreationTime <= end
                && company.Id != SmdCompanyId
                && company.Group != null
                && !groups.Contains(company.Group)
            select (double?)order.Qty
        ).SumAsync(cancellationToken);
        return value ?? 0;
    }

    /// <summary>
    /// 按公司Id统计来单量
    /// </summary>
    private static async Task<double> SumQtyByCompanyAsync(
        IQueryable<RetailOrder> orderQueryable,
        long companyId,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken
    )
    {
        double? value = await orderQueryable
            .Where(x =>
                x.CreationTime >= start && x.CreationTime <= end && x.CompanyId == companyId
            )
            .Select(x => (double?)x.Qty)
            .SumAsync(cancellationToken);
        return value ?? 0;
    }

    /// <summary>
    /// 判断查询条件里是否有指定眼别的过滤项
    /// </summary>
    private static bool HasEyeFilter(GetPageRetailOrdersQuery query, string eyeType)
    {
        return eyeType == EyeTypeR
            ? !query.SalesSpuCodeR.IsNullOrWhiteSpace()
                || !query.CustomerSpuCodeR.IsNullOrWhiteSpace()
                || !query.CustomerSpuBagNumberR.IsNullOrWhiteSpace()
                || query.SpuIdR is not null
                || query.SupplierIdR is not null
                || query.WarehouseIdR is not null
            : !query.SalesSpuCodeL.IsNullOrWhiteSpace()
                || !query.CustomerSpuCodeL.IsNullOrWhiteSpace()
                || !query.CustomerSpuBagNumberL.IsNullOrWhiteSpace()
                || query.SpuIdL is not null
                || query.SupplierIdL is not null
                || query.WarehouseIdL is not null;
    }

    /// <summary>
    /// 按眼别组装明细过滤条件
    /// </summary>
    private static IQueryable<RetailOrderItemSummary> BuildEyeQueryable(
        IQueryable<RetailOrderItemSummary> itemQueryable,
        GetPageRetailOrdersQuery query,
        string eyeType
    )
    {
        IQueryable<RetailOrderItemSummary> eyeQueryable = itemQueryable.Where(x =>
            x.RetailOrderItem.EyeType == eyeType
        );
        if (eyeType == EyeTypeR)
        {
            eyeQueryable = eyeQueryable.WhereIf(
                !query.SalesSpuCodeR.IsNullOrWhiteSpace(),
                x => x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCodeR
            );
            eyeQueryable = eyeQueryable.WhereIf(
                !query.CustomerSpuCodeR.IsNullOrWhiteSpace(),
                x => x.CustomerSpu != null && x.CustomerSpu.Code!.Contains(query.CustomerSpuCodeR!)
            );
            eyeQueryable = eyeQueryable.WhereIf(
                !query.CustomerSpuBagNumberR.IsNullOrWhiteSpace(),
                x =>
                    x.CustomerSpu != null
                    && x.CustomerSpu.BagNumber!.Contains(query.CustomerSpuBagNumberR!)
            );
            eyeQueryable = eyeQueryable.WhereIf(
                query.SpuIdR is not null,
                x => x.RetailOrderItem.SpuId == query.SpuIdR
            );
            eyeQueryable = eyeQueryable.WhereIf(
                query.SupplierIdR is not null,
                x => x.SpuSummary.Spu.SupplierId == query.SupplierIdR
            );
            eyeQueryable = eyeQueryable.WhereIf(
                query.WarehouseIdR is not null,
                x => x.RetailOrderItem.WarehouseId == query.WarehouseIdR
            );
            return eyeQueryable;
        }

        eyeQueryable = eyeQueryable.WhereIf(
            !query.SalesSpuCodeL.IsNullOrWhiteSpace(),
            x => x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCodeL
        );
        eyeQueryable = eyeQueryable.WhereIf(
            !query.CustomerSpuCodeL.IsNullOrWhiteSpace(),
            x => x.CustomerSpu != null && x.CustomerSpu.Code!.Contains(query.CustomerSpuCodeL!)
        );
        eyeQueryable = eyeQueryable.WhereIf(
            !query.CustomerSpuBagNumberL.IsNullOrWhiteSpace(),
            x =>
                x.CustomerSpu != null
                && x.CustomerSpu.BagNumber!.Contains(query.CustomerSpuBagNumberL!)
        );
        eyeQueryable = eyeQueryable.WhereIf(
            query.SpuIdL is not null,
            x => x.RetailOrderItem.SpuId == query.SpuIdL
        );
        eyeQueryable = eyeQueryable.WhereIf(
            query.SupplierIdL is not null,
            x => x.SpuSummary.Spu.SupplierId == query.SupplierIdL
        );
        eyeQueryable = eyeQueryable.WhereIf(
            query.WarehouseIdL is not null,
            x => x.RetailOrderItem.WarehouseId == query.WarehouseIdL
        );
        return eyeQueryable;
    }

    /// <summary>
    /// 视图行转 DTO(左右眼明细/跟踪/审计日志由视图直接带出)
    /// </summary>
    private static RetailOrderDto ToDto(RetailOrderSummary view)
    {
        RetailOrder order = view.RetailOrder;
        ProcessVO? process = order.Process;
        var dto = new RetailOrderDto()
        {
            Id = order.Id,
            Number = order.Number,
            OutArea = order.OutArea,
            SequenceNumber = order.SequenceNumber,
            HkNumber = order.HkNumber,
            CustomerOrderNumber = order.CustomerOrderNumber,
            CustomerPONumber = order.CustomerPONumber,
            DocumentaryBarCode = order.DocumentaryBarCode,
            OutGood = order.OutGood,
            OutGoodTime = order.OutGoodTime,
            Material = order.Material,
            StoreId = order.StoreId,
            StoreCode = view.Store == null ? string.Empty : view.Store.Code,
            StoreName = view.Store == null ? string.Empty : view.Store.Name,
            StoreCityCode = view.Store == null ? string.Empty : view.Store.CityCode ?? string.Empty,
            CompanyId = order.CompanyId,
            CompanyCode = view.Company == null ? string.Empty : view.Company.Code,
            CompanyName = view.Company == null ? string.Empty : view.Company.Name,
            Coating = process == null ? null : process.Coating,
            TintingColor = process == null ? null : process.TintingColor,
            Mirror = process == null ? null : process.Mirror,
            TintingCode = process == null ? null : process.TintingCode,
            TintingName = process == null ? null : process.TintingName,
            Uv = process == null ? null : process.Uv,
            Hard = process == null ? null : process.Hard,
            Polish = process == null ? null : process.Polish,
            Auro = process == null ? null : process.Auro,
            Edge = process == null ? null : process.Edge,
            SuperHole = process == null ? null : process.SuperHole,
            Special = process == null ? null : process.Special,
            SpecialCode = process == null ? null : process.SpecialCode,
            ZuanKong = process == null ? null : process.ZuanKong,
            Frame = process == null ? null : process.Frame,
            Status = order.Status,
            IsPrinted = order.IsPrinted,
            PrinterId = order.PrinterId,
            Printer = order.Printer,
            PrintedTime = order.PrintedTime,
            CheckerId = order.CheckerId,
            Checker = order.Checker,
            CheckedTime = order.CheckedTime,
            FinisherId = order.FinisherId,
            Finisher = order.Finisher,
            FinishedTime = order.FinishedTime,
            CancelerId = order.CancelerId,
            Canceler = order.Canceler,
            CanceledTime = order.CanceledTime,
            Remark = order.Remark,
            CreationTime = order.CreationTime,
            Creator = order.Creator,
            LastModificationTime = order.LastModificationTime,
            LastModifier = order.LastModifier,
        };

        ApplyRightEye(dto, view.RetailOrderItemViewR);
        ApplyLeftEye(dto, view.RetailOrderItemViewL);
        dto.RetailOrderTrackings = view
            .RetailOrderTrackingSummarys.OrderBy(x => x.RetailOrderTracking.CreationTime)
            .Select(ToTrackingDto)
            .ToList();
        dto.AuditLogs = view
            .AuditLogs.OrderByDescending(x => x.CreationTime)
            .Select(x => x.Adapt<AuditLogDto>())
            .ToList();
        return dto;
    }

    /// <summary>
    /// 跟踪视图行转 DTO
    /// </summary>
    private static RetailOrderTrackingDto ToTrackingDto(RetailOrderTrackingMainSummary trackingView)
    {
        RetailOrderTracking tracking = trackingView.RetailOrderTracking;
        return new RetailOrderTrackingDto
        {
            Id = tracking.Id,
            OutDepartmentId = tracking.OutDepartmentId,
            OutDepartmentName =
                trackingView.OutDepartment == null ? null : trackingView.OutDepartment.Name,
            InDepartmentId = tracking.InDepartmentId,
            InDepartmentName =
                trackingView.InDepartment == null ? null : trackingView.InDepartment.Name,
            WorkStepId = tracking.WorkStepId,
            WorkStepName =
                trackingView.RetailOrderWorkStep == null
                    ? null
                    : trackingView.RetailOrderWorkStep.Name,
            Reason = tracking.Reason,
            CreationTime = tracking.CreationTime,
            EmployeeId = tracking.EmployeeId,
            EmployeeName = trackingView.Employee == null ? null : trackingView.Employee.Name,
        };
    }

    /// <summary>
    /// 右眼明细填充
    /// </summary>
    private static void ApplyRightEye(RetailOrderDto dto, RetailOrderItemSummary itemView)
    {
        RetailOrderItem item = itemView.RetailOrderItem;
        Spu? spu = itemView.SpuSummary == null ? null : itemView.SpuSummary.Spu;
        dto.RetailOrderItemIdR = item.Id;
        dto.SalesSpuIdR = item.SalesSpuId;
        dto.SalesSpuCodeR = itemView.SalesSpu == null ? string.Empty : itemView.SalesSpu.Code;
        dto.SalesSpuNameR = itemView.SalesSpu == null ? string.Empty : itemView.SalesSpu.Name;
        dto.SalesSpuDescriptionR = itemView.SalesSpu == null ? null : itemView.SalesSpu.Description;
        dto.SalesSpuPacketInfoR =
            itemView.SalesSpu == null ? null : itemView.SalesSpu.RetailOrderPacketInfo;
        dto.CustomerSpuIdR = item.CustomerSpuId;
        dto.CustomerSpuCodeR = itemView.CustomerSpu == null ? null : itemView.CustomerSpu.Code;
        dto.CustomerSpuBagNumberR =
            itemView.CustomerSpu == null ? null : itemView.CustomerSpu.BagNumber;
        dto.BrandIdR = spu == null ? null : spu.BrandId;
        dto.BrandCodeR =
            itemView.SpuSummary == null || itemView.SpuSummary.SpuBrand == null
                ? null
                : itemView.SpuSummary.SpuBrand.Code;
        dto.BrandNameR =
            itemView.SpuSummary == null || itemView.SpuSummary.SpuBrand == null
                ? null
                : itemView.SpuSummary.SpuBrand.Name;
        dto.SpuIdR = item.SpuId;
        dto.SpuCodeR = spu == null ? string.Empty : spu.Code;
        dto.SpuNameR = spu == null ? string.Empty : spu.Name;
        dto.SpuDescriptionR = spu == null ? null : spu.Description;
        dto.SupplierIdR =
            itemView.SpuSummary == null || itemView.SpuSummary.Supplier == null
                ? null
                : itemView.SpuSummary.Supplier.Id;
        dto.SupplierCodeR =
            itemView.SpuSummary == null || itemView.SpuSummary.Supplier == null
                ? string.Empty
                : itemView.SpuSummary.Supplier.Code;
        dto.SupplierNameR =
            itemView.SpuSummary == null || itemView.SpuSummary.Supplier == null
                ? string.Empty
                : itemView.SpuSummary.Supplier.Name;
        dto.SupplierNumberR =
            itemView.SpuSummary == null || itemView.SpuSummary.Supplier == null
                ? null
                : itemView.SpuSummary.Supplier.Number;
        dto.WarehouseIdR = item.WarehouseId;
        dto.WarehouseCodeR = itemView.Warehouse == null ? string.Empty : itemView.Warehouse.Code;
        dto.WarehouseNameR = itemView.Warehouse == null ? string.Empty : itemView.Warehouse.Name;
        dto.SphR = item.Sph;
        dto.CylR = item.Cyl;
        dto.AddR = item.Add;
        dto.DiameterR = item.Diameter;
        dto.AxisR = item.Axis;
        dto.PdR = item.Pd;
        dto.PhR = item.Ph;
        dto.BaseR = item.Base;
        dto.CenterThicknessR = item.CenterThickness;
        dto.KnifeSideR = item.KnifeSide;
        dto.DecenterR = item.Decenter;
        dto.PrismR = item.Prism;
        dto.ShelfR = GetShelf(spu, "Shelf1");
        dto.QtyR = item.Qty;
        dto.LeaveStockQtyR = item.LeaveStockQty;
    }

    /// <summary>
    /// 左眼明细填充
    /// </summary>
    private static void ApplyLeftEye(RetailOrderDto dto, RetailOrderItemSummary itemView)
    {
        RetailOrderItem item = itemView.RetailOrderItem;
        Spu? spu = itemView.SpuSummary == null ? null : itemView.SpuSummary.Spu;
        dto.RetailOrderItemIdL = item.Id;
        dto.SalesSpuIdL = item.SalesSpuId;
        dto.SalesSpuCodeL = itemView.SalesSpu == null ? string.Empty : itemView.SalesSpu.Code;
        dto.SalesSpuNameL = itemView.SalesSpu == null ? string.Empty : itemView.SalesSpu.Name;
        dto.SalesSpuDescriptionL = itemView.SalesSpu == null ? null : itemView.SalesSpu.Description;
        dto.SalesSpuPacketInfoL =
            itemView.SalesSpu == null ? null : itemView.SalesSpu.RetailOrderPacketInfo;
        dto.CustomerSpuIdL = item.CustomerSpuId;
        dto.CustomerSpuCodeL = itemView.CustomerSpu == null ? null : itemView.CustomerSpu.Code;
        dto.CustomerSpuBagNumberL =
            itemView.CustomerSpu == null ? null : itemView.CustomerSpu.BagNumber;
        dto.BrandIdL = spu == null ? null : spu.BrandId;
        dto.BrandCodeL =
            itemView.SpuSummary == null || itemView.SpuSummary.SpuBrand == null
                ? null
                : itemView.SpuSummary.SpuBrand.Code;
        dto.BrandNameL =
            itemView.SpuSummary == null || itemView.SpuSummary.SpuBrand == null
                ? null
                : itemView.SpuSummary.SpuBrand.Name;
        dto.SpuIdL = item.SpuId;
        dto.SpuCodeL = spu == null ? string.Empty : spu.Code;
        dto.SpuNameL = spu == null ? string.Empty : spu.Name;
        dto.SpuDescriptionL = spu == null ? null : spu.Description;
        dto.SupplierIdL =
            itemView.SpuSummary == null || itemView.SpuSummary.Supplier == null
                ? null
                : itemView.SpuSummary.Supplier.Id;
        dto.SupplierCodeL =
            itemView.SpuSummary == null || itemView.SpuSummary.Supplier == null
                ? string.Empty
                : itemView.SpuSummary.Supplier.Code;
        dto.SupplierNameL =
            itemView.SpuSummary == null || itemView.SpuSummary.Supplier == null
                ? string.Empty
                : itemView.SpuSummary.Supplier.Name;
        dto.SupplierNumberL =
            itemView.SpuSummary == null || itemView.SpuSummary.Supplier == null
                ? null
                : itemView.SpuSummary.Supplier.Number;
        dto.WarehouseIdL = item.WarehouseId;
        dto.WarehouseCodeL = itemView.Warehouse == null ? string.Empty : itemView.Warehouse.Code;
        dto.WarehouseNameL = itemView.Warehouse == null ? string.Empty : itemView.Warehouse.Name;
        dto.SphL = item.Sph;
        dto.CylL = item.Cyl;
        dto.AddL = item.Add;
        dto.DiameterL = item.Diameter;
        dto.AxisL = item.Axis;
        dto.PdL = item.Pd;
        dto.PhL = item.Ph;
        dto.BaseL = item.Base;
        dto.CenterThicknessL = item.CenterThickness;
        dto.KnifeSideL = item.KnifeSide;
        dto.DecenterL = item.Decenter;
        dto.PrismL = item.Prism;
        dto.ShelfL = GetShelf(spu, "Shelf2");
        dto.QtyL = item.Qty;
        dto.LeaveStockQtyL = item.LeaveStockQty;
    }

    /// <summary>
    /// 从产品属性里取镜架位(Java 侧 JSON_VALUE(Attributes, '$.Shelf1' / '$.Shelf2'))
    /// </summary>
    private static string? GetShelf(Spu? spu, string key)
    {
        if (spu?.Attributes == null)
        {
            return null;
        }

        return spu.Attributes.TryGetValue(key, out object? value) ? value?.ToString() : null;
    }

    /// <summary>
    /// 最新跟踪时间行
    /// </summary>
    private sealed class LatestTrackingRow
    {
        /// <summary>
        /// 散镜订单Id
        /// </summary>
        public long RetailOrderId { get; set; }

        /// <summary>
        /// 最新创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
