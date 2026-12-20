#nullable enable
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Summarys;
using Snow.Domain.Entities;

namespace MXERP.Infrastructure.EFCore;

/// <summary>
/// 只读 DbContext: 复用 <see cref="MXERPDbContext"/> 的模型与连接配置, 但禁止保存更改;
/// 所有查询由 <see cref="MXERPNoLockInterceptor"/> 自动追加 NOLOCK。
/// <para>视图查询从旧 QueryableProviderBase 迁移。</para>
/// </summary>
public sealed class MXERPReadOnlyDbContext : MXERPDbContext
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="options">EF Core 选项</param>
    public MXERPReadOnlyDbContext(DbContextOptions<MXERPReadOnlyDbContext> options)
        : base(options) { }

    /// <inheritdoc />
    public override int SaveChanges()
    {
        throw new InvalidOperationException("只读上下文不允许保存更改。");
    }

    /// <inheritdoc />
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        throw new InvalidOperationException("只读上下文不允许保存更改。");
    }

    /// <inheritdoc />
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException("只读上下文不允许保存更改。");
    }

    /// <inheritdoc />
    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default
    )
    {
        throw new InvalidOperationException("只读上下文不允许保存更改。");
    }

    #region 成品代码配置视图
    /// <summary>
    /// 成品代码配置视图
    /// </summary>
    public IQueryable<EndProductCodeConfigSummary> EndProductCodeConfigSummary
    {
        get
        {
            return from a in EndProductCodeConfig
                from b in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                select new EndProductCodeConfigSummary { EndProductCodeConfig = a, Spu = b };
        }
    }
    #endregion

    #region 产品视图
    /// <summary>
    /// 产品视图
    /// </summary>
    public IQueryable<SpuSummary> SpuSummary
    {
        get
        {
            return from a in Spu
                from b in Supplier.Where(x => x.Id == a.SupplierId).DefaultIfEmpty()
                from c in SpuBrand.Where(x => x.Id == a.BrandId).DefaultIfEmpty()
                from d in Currency.Where(x => x.Id == a.CurrencyId).DefaultIfEmpty()
                from e in Unit.Where(x => x.Id == a.UnitId).DefaultIfEmpty()
                from f in TaxRate.Where(x => x.Id == a.TaxRateId).DefaultIfEmpty()
                select new SpuSummary
                {
                    Spu = a,
                    Supplier = b,
                    SpuBrand = c,
                    Currency = d,
                    Unit = e,
                    TaxRate = f,
                    AttachmentIds = Attachment
                        .Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.Spu.ToString()
                            && x.OwnerId == a.Id
                        )
                        .Select(s => s.Id)
                        .ToList(),
                    Companies = (
                        from g in SpuCompany
                        from h in Company.Where(x => x.Id == g.CompanyId).DefaultIfEmpty()
                        where g.SpuId == a.Id
                        select h
                    ).ToList(),
                };
        }
    }
    #endregion

    #region Sku视图
    /// <summary>
    /// Sku视图
    /// </summary>
    public IQueryable<SkuSummary> SkuSummary
    {
        get
        {
            return from a in Sku
                join b in Spu on a.SpuId equals b.Id
                join c in Supplier on b.SupplierId equals c.Id
                from d in SpuBrand.Where(x => x.Id == b.BrandId).DefaultIfEmpty()
                from e in Currency
                    .Where(x => a.CurrencyId.HasValue ? x.Id == a.CurrencyId : x.Id == b.CurrencyId)
                    .DefaultIfEmpty()
                from f in Unit.Where(x => a.UnitId.HasValue ? x.Id == a.UnitId : x.Id == b.UnitId)
                    .DefaultIfEmpty()
                from g in TaxRate
                    .Where(x => a.TaxRateId.HasValue ? x.Id == a.TaxRateId : x.Id == b.TaxRateId)
                    .DefaultIfEmpty()
                select new SkuSummary
                {
                    Sku = a,
                    Spu = b,
                    Supplier = c,
                    SpuBrand = d,
                    Currency = e,
                    Unit = f,
                    TaxRate = g,
                };
        }
    }
    #endregion

    #region Sku库存视图
    /// <summary>
    /// Sku库存视图
    /// </summary>
    public IQueryable<StockSummary> StockSummary
    {
        get
        {
            return from a in Stock
                from b in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new StockSummary
                {
                    Stock = a,
                    SkuSummary = b,
                    Warehouse = c,
                    SpuCode = b == null || b.Spu == null ? null : b.Spu.Code,
                    WarehouseCode = c == null ? null : c.Code,
                    DegreesType =
                        Convert.ToInt32(
                            JsonFunctions.JsonValue(
                                EF.Property<string>(a, nameof(a.SpecAttributes)),
                                "$.Sph"
                            )
                        ) > 0
                            ? DegreesTypeText.ZhengSan
                            : DegreesTypeText.FuSan,
                };
        }
    }
    #endregion

    #region 产品库存视图
    /// <summary>
    /// 产品Sku库存视图
    /// </summary>
    public IQueryable<SpuStockSummary> SpuStockSummary
    {
        get
        {
            return from a in SpuStockView
                from b in SpuSummary.Where(x => x.Spu.Id == a.SpuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new SpuStockSummary
                {
                    SpuStockView = a,
                    SpuSummary = b,
                    Warehouse = c,
                };
        }
    }
    #endregion

    #region 成品库存视图
    /// <summary>
    /// 成品库存视图
    /// </summary>
    public IQueryable<EndProductSpuStockSummary> EndProductSpuStockSummary
    {
        get
        {
            var query =
                from a in Stock
                    .Where(x => x.ProductType == ProductTypeEnum.EndProduct.ToString())
                    .GroupBy(x => new
                    {
                        DegreesType = Convert.ToInt32(
                            JsonFunctions.JsonValue(
                                EF.Property<string>(x, nameof(x.SpecAttributes)),
                                "$.Sph"
                            )
                        ) > 0
                            ? DegreesTypeText.ZhengSan
                            : DegreesTypeText.FuSan,
                        SpuId = x.SpuId,
                        WarehouseId = x.WarehouseId,
                    })
                    .Select(s => new
                    {
                        s.Key.DegreesType,
                        s.Key.SpuId,
                        s.Key.WarehouseId,
                        Qty = s.Sum(sum => sum.Qty),
                        FreezeQty = s.Sum(sum => sum.FreezeQty),
                        UpperLimitQty = s.Sum(sum => sum.UpperLimitQty),
                        LowerLimitQty = s.Sum(sum => sum.LowerLimitQty),
                    })
                from b in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from c in Supplier.Where(x => x.Id == b.SupplierId).DefaultIfEmpty()
                from d in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new EndProductSpuStockSummary
                {
                    DegreesType = a.DegreesType,
                    SpuId = a.SpuId,
                    WarehouseId = a.WarehouseId,
                    Qty = a.Qty,
                    FreezeQty = a.FreezeQty,
                    UpperLimitQty = a.UpperLimitQty,
                    LowerLimitQty = a.LowerLimitQty,
                    Spu = b,
                    Supplier = c,
                    Warehouse = d,
                };
            return query;
        }
    }
    #endregion

    #region 销售产品视图
    /// <summary>
    /// 销售产品视图
    /// </summary>
    public IQueryable<SalesSpuSummary> SalesSpuSummary
    {
        get
        {
            return from a in SalesSpu
                from b in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                select new SalesSpuSummary()
                {
                    SalesSpu = a,
                    CustomerGroup = b,
                    AttachmentIds = Attachment
                        .Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.SalesLens.ToString()
                            && x.OwnerId == a.Id
                        )
                        .Select(s => s.Id)
                        .ToList(),
                    MarkingAttachmentIds = Attachment
                        .Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.SalesLensMarking.ToString()
                            && x.OwnerId == a.Id
                        )
                        .Select(s => s.Id)
                        .ToList(),
                    SalesSpuAssignItemSummarys = SalesSpuAssignItemSummary
                        .Where(x => x.SalesSpuAssignItem.SalesSpuId == a.Id)
                        .ToList(),
                    SalesSpuWorkStepSummarys = SalesSpuWorkStepSummary
                        .Where(x => x.SalesSpuWorkStep.SalesSpuId == a.Id)
                        .ToList(),
                };
        }
    }
    #endregion

    #region 销售产品分配项视图
    /// <summary>
    /// 销售产品分配项视图
    /// </summary>
    public IQueryable<SalesSpuAssignItemSummary> SalesSpuAssignItemSummary
    {
        get
        {
            return from a in SalesSpuAssignItem
                from b in SpuSummary.Where(x => x.Spu.Id == a.SpuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new SalesSpuAssignItemSummary
                {
                    SalesSpuAssignItem = a,
                    SpuSummary = b,
                    Warehouse = c,
                };
        }
    }
    #endregion

    #region 销售产品工序视图
    /// <summary>
    /// 销售产品工序视图
    /// </summary>
    public IQueryable<SalesSpuWorkStepSummary> SalesSpuWorkStepSummary
    {
        get
        {
            return from a in SalesSpuWorkStep
                from b in WorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                select new SalesSpuWorkStepSummary { SalesSpuWorkStep = a, WorkStep = b };
        }
    }
    #endregion

    #region 销售产品路线视图
    /// <summary>
    /// 销售产品路线视图
    /// </summary>
    public IQueryable<SalesSpuRoutingSummary> SalesSpuRoutingSummary
    {
        get
        {
            return from a in SalesSpuRouting
                from b in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from c in Routing.Where(x => x.Id == a.RoutingId).DefaultIfEmpty()
                select new SalesSpuRoutingSummary
                {
                    SalesSpuRouting = a,
                    Spu = b,
                    Routing = c,
                };
        }
    }
    #endregion

    #region 销售产品具体信息视图
    /// <summary>
    /// 销售产品具体视图
    /// </summary>
    public IQueryable<SalesSpuSpecificInfoSummary> SalesSpuSpecificInfoSummary
    {
        get
        {
            return from a in SalesSpu
                from b in a.SalesSpuAssignItems.DefaultIfEmpty()
                from c in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                from d in SpuSummary.Where(x => x.Spu.Id == b.SpuId).DefaultIfEmpty()
                from e in Warehouse.Where(x => x.Id == b.WarehouseId).DefaultIfEmpty()
                select new SalesSpuSpecificInfoSummary()
                {
                    SalesSpu = a,
                    SalesSpuAssignItem = b,
                    CustomerGroup = c,
                    SpuSummary = d,
                    Warehouse = e,
                    SalesSpuWorkStepSummarys = SalesSpuWorkStepSummary
                        .Where(x => x.SalesSpuWorkStep.SalesSpuId == a.Id)
                        .ToList(),
                };
        }
    }
    #endregion

    #region 销售Sku视图
    /// <summary>
    /// 销售Sku视图
    /// </summary>
    public IQueryable<SalesSkuSummary> SalesSkuSummary
    {
        get
        {
            return from a in SalesSku
                from b in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                from c in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                select new SalesSkuSummary
                {
                    SalesSku = a,
                    SalesSpu = c,
                    CustomerGroup = b,
                };
        }
    }
    #endregion

    #region 销售产品物理Sku视图
    /// <summary>
    /// 销售产品物理Sku视图: 通过分配项关联, 使用 Any 避免多仓库分配产生重复行
    /// </summary>
    public IQueryable<SalesSpuSkuSummary> SalesSpuSkuSummary
    {
        get
        {
            return from a in SalesSpu
                from b in SkuSummary.Where(x =>
                    SalesSpuAssignItem.Any(item =>
                        item.SalesSpuId == a.Id && item.SpuId == x.Sku.SpuId
                    )
                )
                select new SalesSpuSkuSummary { SalesSpu = a, SkuSummary = b };
        }
    }
    #endregion

    #region 销售产品其他分配项
    /// <summary>
    /// 销售产品其他分配项
    /// </summary>
    public IQueryable<SalesSpuOtherAssignItemSummary> SalesSpuOtherAssignItemSummary
    {
        get
        {
            var query =
                from a in SalesSpuOtherAssignItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerGroup.Where(x => x.Id == b.CustomerGroupId).DefaultIfEmpty()
                from d in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from e in Supplier.Where(x => x.Id == d.SupplierId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new SalesSpuOtherAssignItemSummary
                {
                    SalesSpuOtherAssignItem = a,
                    SalesSpu = b,
                    CustomerGroup = c,
                    Spu = d,
                    Supplier = e,
                    Warehouse = f,
                };
            return query;
        }
    }
    #endregion

    #region 用户视图
    /// <summary>
    /// 用户视图
    /// </summary>
    public IQueryable<UserSummary> UserSummary
    {
        get
        {
            return from a in User
                select new UserSummary
                {
                    User = a,
                    Roles = (
                        from c in UserRole
                        from d in Role.Where(x => x.Id == c.RoleId).DefaultIfEmpty()
                        where c.UserId == a.Id && d != null
                        orderby d.CreationTime descending
                        select d
                    ).ToList(),
                    PostSummarys = (
                        from e in PostSummary
                        from f in UserPost.Where(x => x.PostId == e.Post.Id).DefaultIfEmpty()
                        where f.UserId == a.Id
                        select e
                    ).ToList(),
                };
        }
    }
    #endregion

    #region 部门视图
    /// <summary>
    /// 部门视图
    /// </summary>
    public IQueryable<DepartmentSummary> DepartmentSummary
    {
        get
        {
            return from a in Department
                from b in Department.Where(x => x.Id == a.ParentId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new DepartmentSummary
                {
                    Department = a,
                    Company = c,
                    ParentCode = b == null ? null : b.Code,
                    ParentName = b == null ? null : b.Name,
                };
        }
    }
    #endregion

    #region 岗位视图
    /// <summary>
    /// 岗位视图
    /// </summary>
    public IQueryable<PostSummary> PostSummary
    {
        get
        {
            return from a in Post
                from b in DepartmentSummary
                    .Where(x => x.Department.Id == a.DepartmentId)
                    .DefaultIfEmpty()
                from c in Rank.Where(x => x.Id == a.RankId).DefaultIfEmpty()
                select new PostSummary
                {
                    Post = a,
                    DepartmentSummary = b,
                    Rank = c,
                    Roles = (
                        from d in PostRole
                        from e in Role.Where(x => x.Id == d.RoleId).DefaultIfEmpty()
                        where d.PostId == a.Id
                        orderby e.CreationTime descending
                        select e
                    ).ToList(),
                };
        }
    }
    #endregion

    #region 公司视图
    /// <summary>
    /// 公司视图
    /// </summary>
    public IQueryable<CompanySummary> CompanySummary
    {
        get
        {
            var query =
                from a in Company
                from c in Currency.Where(x => x.Id == a.CurrencyId).DefaultIfEmpty()
                select new CompanySummary { Company = a, Currency = c };
            return query;
        }
    }
    #endregion

    #region 门店视图
    /// <summary>
    /// 门店视图
    /// </summary>
    public IQueryable<StoreSummary> StoreSummary
    {
        get
        {
            return from a in Store
                from b in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                select new StoreSummary { Store = a, CustomerGroup = b };
        }
    }
    #endregion

    #region 门店联系人
    /// <summary>
    /// 门店联系人
    /// </summary>
    public IQueryable<StoreContactSummary> StoreContactSummary
    {
        get
        {
            return from a in StoreContact
                from b in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new StoreContactSummary { StoreContact = a, Company = b };
        }
    }
    #endregion

    #region 供应商视图
    /// <summary>
    /// 产品视图
    /// </summary>
    public IQueryable<SupplierSummary> SupplierSummary
    {
        get
        {
            return from a in Supplier
                from b in TaxRate.Where(x => x.Id == a.TaxRateId).DefaultIfEmpty()
                select new SupplierSummary { Supplier = a, TaxRate = b };
        }
    }
    #endregion

    #region 客人产品视图
    /// <summary>
    /// 客人产品视图
    /// </summary>
    public IQueryable<CustomerSpuSummary> CustomerSpuSummary
    {
        get
        {
            return from a in CustomerSpu
                join b in SalesSpu on a.SalesSpuId equals b.Id into salesSpuJoin
                from b in salesSpuJoin.DefaultIfEmpty()
                join c in CustomerGroup
                    on (long?)b.CustomerGroupId equals c.Id
                    into customerGroupJoin
                from c in customerGroupJoin.DefaultIfEmpty()
                join d in Brand on a.BrandId equals d.Id into brandJoin
                from d in brandJoin.DefaultIfEmpty()
                select new CustomerSpuSummary
                {
                    CustomerSpu = a,
                    SalesSpu = b,
                    CustomerGroup = c,
                    Brand = d,
                    AttachmentIds = Attachment
                        .Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.CustomerLens.ToString()
                            && x.OwnerId == a.Id
                        )
                        .Select(s => s.Id)
                        .ToList(),
                };
        }
    }
    #endregion

    #region 员工视图
    /// <summary>
    /// 员工视图
    /// </summary>
    public IQueryable<EmployeeSummary> EmployeeSummary
    {
        get
        {
            return from a in Employee
                from b in DepartmentSummary
                    .Where(x => x.Department.Id == a.DepartmentId)
                    .DefaultIfEmpty()
                select new EmployeeSummary { Employee = a, DepartmentSummary = b };
        }
    }
    #endregion

    #region 工作步骤视图
    /// <summary>
    /// 工作步骤视图
    /// </summary>
    public IQueryable<WorkStepSummary> WorkStepSummary
    {
        get
        {
            return from a in WorkStep
                from b in WorkStep
                    .Where(x => x.DepartmentId == a.DepartmentId && x.Sequence == a.Sequence - 1)
                    .DefaultIfEmpty()
                from c in WorkStep
                    .Where(x => x.DepartmentId == a.DepartmentId && x.Sequence == a.Sequence + 1)
                    .DefaultIfEmpty()
                from d in DepartmentSummary
                    .Where(x => x.Department.Id == a.DepartmentId)
                    .DefaultIfEmpty()
                select new WorkStepSummary
                {
                    WorkStep = a,
                    PrevWorkStep = b,
                    NextWorkStep = c,
                    DepartmentSummary = d,
                };
        }
    }
    #endregion

    #region 散镜工作步骤视图
    /// <summary>
    /// 散镜工作步骤视图
    /// </summary>
    public IQueryable<RetailOrderWorkStepSummary> RetailOrderWorkStepSummary
    {
        get
        {
            return from a in RetailOrderWorkStep
                from b in RetailOrderWorkStep
                    .Where(x => x.DepartmentId == a.DepartmentId && x.Sequence == a.Sequence - 1)
                    .DefaultIfEmpty()
                from c in RetailOrderWorkStep
                    .Where(x => x.DepartmentId == a.DepartmentId && x.Sequence == a.Sequence + 1)
                    .DefaultIfEmpty()
                from d in DepartmentSummary
                    .Where(x => x.Department.Id == a.DepartmentId)
                    .DefaultIfEmpty()
                select new RetailOrderWorkStepSummary
                {
                    WorkStep = a,
                    PrevWorkStep = b,
                    NextWorkStep = c,
                    DepartmentSummary = d,
                };
        }
    }
    #endregion

    #region 批量订单视图
    /// <summary>
    /// 批量订单视图
    /// </summary>
    public IQueryable<BulkOrderSummary> BulkOrderSummary
    {
        get
        {
            var query =
                from a in BulkOrder
                from b in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from c in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                select new BulkOrderSummary
                {
                    BulkOrder = a,
                    BulkOrderItemSummarys = BulkOrderItemSummary
                        .Where(x => x.BulkOrderItem.BulkOrderId == a.Id)
                        .OrderBy(x => x.BulkOrderItem.Id)
                        .ToList(),
                    Store = b,
                    CustomerGroup = c,
                    AuditLogs = AuditLog
                        .Where(x => x.EntityType == nameof(BulkOrder) && x.EntityId == a.Id)
                        .OrderByDescending(x => x.CreationTime)
                        .ToList(),
                    PendingLeaveStockQty = LeaveStockBatch
                        .Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == a.Id
                        )
                        .SelectMany(s => s.LeaveStockBatchItems)
                        .Sum(s => s.Qty),
                    //PendingPurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                    //        && x.RelationId == a.Id
                    //    )
                    //    .Sum(s => s.Qty - s.PurchaseQty),
                    //PurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Pending.ToString()
                    //        && x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                    //        && x.RelationId == a.Id
                    //    )
                    //    .Sum(s => s.PurchaseQty),
                };
            return query;
        }
    }
    #endregion

    #region 批量订单项视图
    /// <summary>
    /// 批量订单项视图
    /// </summary>
    public IQueryable<BulkOrderItemSummary> BulkOrderItemSummary
    {
        get
        {
            var query =
                from a in BulkOrderItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == (a.CustomerSpuId ?? 0)).DefaultIfEmpty()
                from e in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == (e == null ? 0 : e.BrandId)).DefaultIfEmpty()
                from f in Supplier
                    .Where(x => x.Id == (e == null ? 0 : e.SupplierId))
                    .DefaultIfEmpty()
                from g in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new BulkOrderItemSummary
                {
                    BulkOrderItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    Spu = e,
                    Supplier = f,
                    Warehouse = g,
                    BulkOrderItemSkuSummarys = BulkOrderItemSkuSummary
                        .Where(x => x.BulkOrderItemSku.BulkOrderItemId == a.Id)
                        .OrderBy(x => x.BulkOrderItemSku.Id)
                        .ToList(),
                    AttachmentIds = Attachment
                        .Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.BulkOrderItem.ToString()
                            && x.OwnerId == a.Id
                        )
                        .OrderBy(s => s.Id)
                        .Select(s => s.Id)
                        .ToList(),
                    PendingLeaveStockQty = LeaveStockBatch
                        .Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == a.BulkOrderId
                            && x.RelationItemId == a.Id
                        )
                        .SelectMany(s => s.LeaveStockBatchItems)
                        .Where(x => x.SalesSpuId == a.SalesSpuId)
                        .Sum(s => s.Qty),
                    //PendingPurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                    //        && x.RelationId == a.BulkOrderId
                    //    )
                    //    .SelectMany(s => s.PurchaseBatchItems)
                    //    .Where(x => x.SalesSpuId == a.SalesSpuId)
                    //    .Sum(s => s.Qty - s.PurchaseQty),
                    //PurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Pending.ToString()
                    //        && x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                    //        && x.RelationId == a.BulkOrderId
                    //        && x.PurchaseBatchItems.Any(q => a.SalesSpuId == a.SalesSpuId)
                    //    )
                    //    .SelectMany(s => s.PurchaseBatchItems)
                    //    .Where(x => x.SalesSpuId == a.SalesSpuId)
                    //    .Sum(s => s.PurchaseQty),
                };
            return query;
        }
    }
    #endregion

    #region 批量订单项Sku视图
    /// <summary>
    /// 批量订单项Sku视图
    /// </summary>
    public IQueryable<BulkOrderItemSkuSummary> BulkOrderItemSkuSummary
    {
        get
        {
            var query =
                from a in BulkOrderItemSalesSku
                from b in BulkOrderItem.Where(x => x.Id == a.BulkOrderItemId).DefaultIfEmpty()
                from d in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                select new BulkOrderItemSkuSummary
                {
                    BulkOrderItemSku = a,
                    SalesSpu = d,
                    BulkOrderId = b == null ? 0 : b.BulkOrderId,
                    PendingLeaveStockQty = LeaveStockBatch
                        .Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == b.BulkOrderId
                        )
                        .SelectMany(s => s.LeaveStockBatchItems)
                        .Where(x => x.RelationItemId == a.Id)
                        .Sum(s => s.Qty),
                    //PendingPurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                    //        && x.RelationId == b.BulkOrderId
                    //        && x.RelationItemId == b.Id
                    //    )
                    //    .SelectMany(s => s.PurchaseBatchItems)
                    //    .Where(x => x.RelationItemId == a.Id)
                    //    .Sum(s => s.Qty - s.PurchaseQty),
                    //PurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Pending.ToString()
                    //        && x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                    //        && x.RelationId == b.BulkOrderId
                    //        && x.RelationItemId == b.Id
                    //    )
                    //    .SelectMany(s => s.PurchaseBatchItems)
                    //    .Where(x => x.RelationItemId == a.Id)
                    //    .Sum(s => s.PurchaseQty),
                };
            return query;
        }
    }
    #endregion

    #region 批量订单分配视图
    /// <summary>
    /// 批量订单分配视图
    /// </summary>
    public IQueryable<BulkOrderAssignSummary> BulkOrderAssignSummary
    {
        get
        {
            var query =
                from a in BulkOrderItem
                select new BulkOrderAssignSummary
                {
                    BulkOrderId = a.BulkOrderId,
                    BulkOrderItemId = a.Id,
                    LeaveStockPlan = LeaveStockPlan
                        .Where(x =>
                            x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == a.BulkOrderId
                            && x.RelationItemId == a.Id
                        )
                        .FirstOrDefault(),
                    PurchasePlan = PurchasePlan
                        .Where(x =>
                            x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == a.BulkOrderId
                            && x.RelationItemId == a.Id
                        )
                        .FirstOrDefault(),
                };
            return query;
        }
    }
    #endregion

    #region 批量订单项查询视图
    /// <summary>
    /// 独立批量订单项查询视图，包含列表筛选与展示所需的直接关联及 SKU。
    /// 分页投影忽略 SKU 后由查询服务按页批量加载，附件始终由查询服务批量加载。
    /// </summary>
    public IQueryable<BulkOrderItemExpandedSummary> BulkOrderItemExpandedSummary
    {
        get
        {
            return from item in BulkOrderItem
                join bulkOrder in BulkOrder on item.BulkOrderId equals bulkOrder.Id
                from store in Store.Where(x => x.Id == bulkOrder.StoreId).DefaultIfEmpty()
                from customerGroup in CustomerGroup
                    .Where(x => x.Id == bulkOrder.CustomerGroupId)
                    .DefaultIfEmpty()
                from salesSpu in SalesSpu.Where(x => x.Id == item.SalesSpuId).DefaultIfEmpty()
                from customerSpu in CustomerSpu
                    .Where(x => x.Id == (item.CustomerSpuId ?? 0))
                    .DefaultIfEmpty()
                from spu in Spu.Where(x => x.Id == item.SpuId).DefaultIfEmpty()
                from brand in Brand
                    .Where(x => x.Id == (spu == null ? 0 : spu.BrandId))
                    .DefaultIfEmpty()
                from supplier in Supplier
                    .Where(x => x.Id == (spu == null ? 0 : spu.SupplierId))
                    .DefaultIfEmpty()
                from warehouse in Warehouse.Where(x => x.Id == item.WarehouseId).DefaultIfEmpty()
                select new BulkOrderItemExpandedSummary
                {
                    BulkOrderItem = item,
                    BulkOrder = bulkOrder,
                    Store = store,
                    CustomerGroup = customerGroup,
                    SalesSpu = salesSpu,
                    CustomerSpu = customerSpu,
                    Spu = spu,
                    Brand = brand,
                    Supplier = supplier,
                    Warehouse = warehouse,
                    BulkOrderItemSkuSummarys = BulkOrderItemSkuSummary
                        .Where(x => x.BulkOrderItemSku.BulkOrderItemId == item.Id)
                        .ToList(),
                    PendingLeaveStockQty = LeaveStockBatch
                        .Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == item.BulkOrderId
                            && x.RelationItemId == item.Id
                        )
                        .SelectMany(s => s.LeaveStockBatchItems)
                        .Where(x => x.SalesSpuId == item.SalesSpuId)
                        .Sum(s => s.Qty),
                };
        }
    }
    #endregion

    #region 出库计划视图
    /// <summary>
    /// 出库计划视图
    /// </summary>
    public IQueryable<LeaveStockPlanSummary> LeaveStockPlanSummary
    {
        get
        {
            var query =
                from a in LeaveStockPlan
                from b in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from e in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                select new LeaveStockPlanSummary
                {
                    LeaveStockPlan = a,
                    Department = b,
                    Store = c,
                    Company = d,
                    CustomerGroup = e,
                    LeaveStockPlanItemSummarys = LeaveStockPlanItemSummary
                        .Where(x => x.LeaveStockPlanItem.LeaveStockPlanId == a.Id)
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from LeaveStockPlanItem in LeaveStockPlanItem.Where(x =>
                            x.LeaveStockPlanId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == LeaveStockPlanItem.SpuId)
                        from Warehouse in Warehouse.Where(x =>
                            x.Id == LeaveStockPlanItem.WarehouseId
                        )
                        group new { Spu, Warehouse } by new
                        {
                            SpuCode = Spu.Code,
                            WarehouseCode = Warehouse.Code,
                        } into gg
                        select gg.Key.SpuCode + "|" + gg.Key.WarehouseCode
                    ),
                };
            return query;
        }
    }
    #endregion

    #region 出库批次产品视图
    /// <summary>
    /// 出库批次产品视图
    /// </summary>
    public IQueryable<LeaveStockBatchSpuSummary> LeaveStockBatchSpuSummary
    {
        get
        {
            var query =
                from a in LeaveStockBatchItem
                    .GroupBy(s => new
                    {
                        s.LeaveStockBatchId,
                        s.SalesSpuId,
                        s.CustomerSpuId,
                        s.SpuId,
                        s.WarehouseId,
                    })
                    .Select(s => new
                    {
                        LeaveStockBatchId = s.Key.LeaveStockBatchId,
                        SalesSpuId = s.Key.SalesSpuId,
                        CustomerSpuId = s.Key.CustomerSpuId,
                        SpuId = s.Key.SpuId,
                        WarehouseId = s.Key.WarehouseId,
                        Qty = s.Sum(sum => sum.Qty),
                        LeaveStockQty = s.Sum(sum => sum.LeaveStockQty),
                        BillingQty = s.Sum(sum => sum.BillingQty),
                    })
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from f in Supplier.Where(x => x.Id == e.SupplierId).DefaultIfEmpty()
                from g in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new LeaveStockBatchSpuSummary
                {
                    LeaveStockBatchId = a.LeaveStockBatchId,
                    SalesSpuId = a.SalesSpuId,
                    CustomerSpuId = a.CustomerSpuId,
                    SpuId = a.SpuId,
                    WarehouseId = a.WarehouseId,
                    Qty = a.Qty,
                    LeaveStockQty = a.LeaveStockQty,
                    BillingQty = a.BillingQty,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    Spu = e,
                    Supplier = f,
                    Warehouse = g,
                };
            return query;
        }
    }
    #endregion

    #region 出库计划项视图
    /// <summary>
    /// 出库计划项视图
    /// </summary>
    public IQueryable<LeaveStockPlanItemSummary> LeaveStockPlanItemSummary
    {
        get
        {
            var query =
                from a in LeaveStockPlanItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new LeaveStockPlanItemSummary
                {
                    LeaveStockPlanItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    SkuSummary = e,
                    Warehouse = f,
                };
            return query;
        }
    }
    #endregion

    #region 出库批次视图
    /// <summary>
    /// 出库批次视图
    /// </summary>
    public IQueryable<LeaveStockBatchSummary> LeaveStockBatchSummary
    {
        get
        {
            var query =
                from a in LeaveStockBatch
                from b in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from e in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                select new LeaveStockBatchSummary
                {
                    LeaveStockBatch = a,
                    Department = b,
                    Store = c,
                    Company = d,
                    CustomerGroup = e,
                    LeaveStockBatchSpuSummarys = LeaveStockBatchSpuSummary
                        .Where(x => x.LeaveStockBatchId == a.Id)
                        .ToList(),
                    LeaveStockBatchItemSummarys = LeaveStockBatchItemSummary
                        .Where(x => x.LeaveStockBatchItem.LeaveStockBatchId == a.Id)
                        .ToList(),
                    LeaveStockBatchWorkStepSummarys = LeaveStockBatchWorkStepSummary
                        .Where(x => x.LeaveStockBatchWorkStep.LeaveStockBatchId == a.Id)
                        .ToList(),
                    LeaveStockBatchTrackingSummarys = LeaveStockBatchTrackingSummary
                        .Where(x => x.LeaveStockBatchTracking.LeaveStockBatchId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog
                        .Where(x => x.EntityType == nameof(LeaveStockBatch) && x.EntityId == a.Id)
                        .ToList(),
                };
            return query;
        }
    }
    #endregion

    #region 出库批次项视图
    /// <summary>
    /// 出库批次项视图
    /// </summary>
    public IQueryable<LeaveStockBatchItemSummary> LeaveStockBatchItemSummary
    {
        get
        {
            var query =
                from a in LeaveStockBatchItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new LeaveStockBatchItemSummary
                {
                    LeaveStockBatchItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    SkuSummary = e,
                    Warehouse = f,
                };
            return query;
        }
    }
    #endregion

    #region 出库批次工序视图
    /// <summary>
    /// 出库批次工序视图
    /// </summary>
    public IQueryable<LeaveStockBatchWorkStepSummary> LeaveStockBatchWorkStepSummary
    {
        get
        {
            var query =
                from a in LeaveStockBatchWorkStep
                from b in WorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                select new LeaveStockBatchWorkStepSummary
                {
                    LeaveStockBatchWorkStep = a,
                    WorkStep = b,
                };
            return query;
        }
    }
    #endregion

    #region 出库批次开单视图
    /// <summary>
    /// 出库批次开单视图
    /// </summary>
    public IQueryable<LeaveStockBatchBillSummary> LeaveStockBatchBillSummary
    {
        get
        {
            return from a in LeaveStockBatchItem
                    .GroupBy(g => new
                    {
                        g.LeaveStockBatchId,
                        g.SalesSpuId,
                        g.CustomerSpuId,
                        g.SpuId,
                    })
                    .Select(s => new
                    {
                        s.Key.LeaveStockBatchId,
                        s.Key.SalesSpuId,
                        s.Key.CustomerSpuId,
                        s.Key.SpuId,
                        Qty = s.Sum(sum => sum.LeaveStockQty - sum.BillingQty),
                    })
                from b in LeaveStockBatch.Where(x => x.Id == a.LeaveStockBatchId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == b.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == b.CompanyId).DefaultIfEmpty()
                from i in CustomerGroup.Where(x => x.Id == b.CustomerGroupId).DefaultIfEmpty()
                from e in DepartmentSummary
                    .Where(x => x.Department.Id == b.DepartmentId)
                    .DefaultIfEmpty()
                from f in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from g in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from h in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                where b.Status == LeaveStockBatchStatusEnum.Finished.ToString()
                select new LeaveStockBatchBillSummary
                {
                    Key =
                        a.LeaveStockBatchId.ToString()
                        + "|"
                        + a.SalesSpuId.ToString()
                        + "|"
                        + a.SpuId.ToString(),
                    LeaveStockBatchId = a.LeaveStockBatchId,
                    SalesSpuId = a.SalesSpuId,
                    CustomerSpuId = a.CustomerSpuId,
                    SpuId = a.SpuId,
                    Qty = a.Qty,
                    LeaveStockBatch = b,
                    Store = c,
                    Company = d,
                    CustomerGroup = i,
                    DepartmentSummary = e,
                    SalesSpu = f,
                    CustomerSpu = h,
                    Spu = g,
                };
        }
    }
    #endregion

    #region 出库批次项查询视图
    /// <summary>
    /// 出库批次项查询视图
    /// </summary>
    public IQueryable<LeaveStockBatchItemExpandedSummary> LeaveStockBatchItemExpandedSummary
    {
        get
        {
            var query =
                from a in LeaveStockBatchItem
                    .GroupBy(g => new
                    {
                        g.LeaveStockBatchId,
                        g.SalesSpuId,
                        g.CustomerSpuId,
                        g.SpuId,
                        g.WarehouseId,
                    })
                    .Select(s => new
                    {
                        s.Key.LeaveStockBatchId,
                        s.Key.SalesSpuId,
                        s.Key.CustomerSpuId,
                        s.Key.SpuId,
                        s.Key.WarehouseId,
                        Qty = s.Sum(sum => sum.Qty),
                        LeaveStockQty = s.Sum(sum => sum.LeaveStockQty),
                        BillingQty = s.Sum(sum => sum.BillingQty),
                    })
                from b in LeaveStockBatch.Where(x => x.Id == a.LeaveStockBatchId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == b.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == b.CompanyId).DefaultIfEmpty()
                from e in DepartmentSummary
                    .Where(x => x.Department.Id == b.DepartmentId)
                    .DefaultIfEmpty()
                from f in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from g in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from h in Brand.Where(x => x.Id == g.BrandId).DefaultIfEmpty()
                from i in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from j in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new LeaveStockBatchItemExpandedSummary
                {
                    LeaveStockBatchId = a.LeaveStockBatchId,
                    SalesSpuId = a.SalesSpuId,
                    CustomerSpuId = a.CustomerSpuId,
                    SpuId = a.SpuId,
                    WarehouseId = a.WarehouseId,
                    Qty = a.Qty,
                    LeaveStockQty = a.LeaveStockQty,
                    BillingQty = a.BillingQty,
                    LeaveStockBatch = b,
                    Store = c,
                    Company = d,
                    DepartmentSummary = e,
                    SalesSpu = f,
                    CustomerSpu = g,
                    Spu = i,
                    Warehouse = j,
                };
            return query;
        }
    }
    #endregion

    #region 出库批次跟踪
    /// <summary>
    /// 出库批次跟踪
    /// </summary>
    public IQueryable<LeaveStockBatchTrackingSummary> LeaveStockBatchTrackingSummary
    {
        get
        {
            return from a in LeaveStockBatchTracking
                from b in WorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from c in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from d in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new LeaveStockBatchTrackingSummary
                {
                    LeaveStockBatchTracking = a,
                    WorkStep = b,
                    Employee = c,
                    OutDepartment = d,
                    InDepartment = e,
                };
        }
    }
    #endregion

    #region 采购计划视图
    /// <summary>
    /// 采购计划视图
    /// </summary>
    public IQueryable<PurchasePlanSummary> PurchasePlanSummary
    {
        get
        {
            var query =
                from a in PurchasePlan
                from b in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from e in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                select new PurchasePlanSummary
                {
                    PurchasePlan = a,
                    Department = b,
                    Store = c,
                    Company = d,
                    CustomerGroup = e,
                    PurchasePlanItemSummarys = PurchasePlanItemSummary
                        .Where(x => x.PurchasePlanItem.PurchasePlanId == a.Id)
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from PurchasePlanItem in PurchasePlanItem.Where(x =>
                            x.PurchasePlanId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == PurchasePlanItem.SpuId)
                        from Warehouse in Warehouse.Where(x => x.Id == PurchasePlanItem.WarehouseId)
                        group new { Spu, Warehouse } by new
                        {
                            SpuCode = Spu.Code,
                            SpuName = Spu.Name,
                            WarehouseCode = Warehouse.Code,
                        } into gg
                        select gg.Key.SpuCode + "|" + gg.Key.SpuName + "|" + gg.Key.WarehouseCode
                    ),
                };
            return query;
        }
    }
    #endregion

    #region 采购计划项视图
    /// <summary>
    /// 采购计划项视图
    /// </summary>
    public IQueryable<PurchasePlanItemSummary> PurchasePlanItemSummary
    {
        get
        {
            var query =
                from a in PurchasePlanItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new PurchasePlanItemSummary
                {
                    PurchasePlanItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    SkuSummary = e,
                    Warehouse = f,
                };
            return query;
        }
    }
    #endregion

    #region 采购批次视图
    /// <summary>
    /// 采购批次视图
    /// </summary>
    public IQueryable<PurchaseBatchSummary> PurchaseBatchSummary
    {
        get
        {
            var query =
                from a in PurchaseBatch
                from b in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from e in LeaveStockBatch
                    .Where(x =>
                        a.RelationType == BusinessOrderTypeEnum.LeaveStockBatch.ToString()
                        && x.Id == a.RelationId
                    )
                    .DefaultIfEmpty()
                from f in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                select new PurchaseBatchSummary
                {
                    PurchaseBatch = a,
                    Department = b,
                    Store = c,
                    Company = d,
                    CustomerGroup = f,
                    PurchaseBatchItemSummarys = PurchaseBatchItemSummary
                        .Where(x => x.PurchaseBatchItem.PurchaseBatchId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog
                        .Where(x => x.EntityType == nameof(PurchaseBatch) && x.EntityId == a.Id)
                        .ToList(),
                    PurchaseBatchItemSummary = PurchaseBatchItemSummary
                        .Where(x =>
                            x.PurchaseBatchItem.PurchaseBatchId == a.Id
                            && x.PurchaseBatchItem.SalesSpuId != null
                        )
                        .OrderBy(x => x.PurchaseBatchItem.Id)
                        .FirstOrDefault(),
                    SkuItems = string.Join(
                        " , ",
                        from PurchaseBatchItem in PurchaseBatchItem.Where(x =>
                            x.PurchaseBatchId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == PurchaseBatchItem.SpuId)
                        from Warehouse in Warehouse.Where(x =>
                            x.Id == PurchaseBatchItem.WarehouseId
                        )
                        group new { Spu, Warehouse } by new
                        {
                            SpuCode = Spu.Code,
                            SpuName = Spu.Name,
                            WarehouseCode = Warehouse.Code,
                        } into gg
                        select gg.Key.SpuCode + "|" + gg.Key.SpuName + "|" + gg.Key.WarehouseCode
                    ),
                    RelationId = e != null ? e.RelationId : a.RelationId,
                    RelationItemId = e != null ? e.RelationItemId : a.RelationItemId,
                    PendingLeaveStockQty = LeaveStockBatch
                        .Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.PurchaseBatchId == a.Id
                        )
                        .Sum(s => s.Qty),
                };
            return query;
        }
    }
    #endregion

    #region 采购批次项视图
    /// <summary>
    /// 采购批次项视图
    /// </summary>
    public IQueryable<PurchaseBatchItemSummary> PurchaseBatchItemSummary
    {
        get
        {
            var query =
                from a in PurchaseBatchItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new PurchaseBatchItemSummary
                {
                    PurchaseBatchItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    SkuSummary = e,
                    Warehouse = f,
                    PendingLeaveStockQty = LeaveStockBatch
                        .Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.PurchaseBatchId == a.PurchaseBatchId
                        )
                        .SelectMany(s => s.LeaveStockBatchItems)
                        .Where(x => x.PurchaseBatchItemId == a.Id)
                        .Sum(s => s.Qty),
                };
            return query;
        }
    }
    #endregion

    #region 散镜订单视图
    /// <summary>
    /// 散镜订单视图
    /// </summary>
    public IQueryable<RetailOrderSummary> RetailOrderSummary
    {
        get
        {
            var query =
                from a in RetailOrder
                join b in Store on a.StoreId equals b.Id
                from c in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                join r in RetailOrderItemSummary
                    on new { RetailOrderId = a.Id, EyeType = EyeTypeEnum.R.ToString() } equals new
                    {
                        r.RetailOrderItem.RetailOrderId,
                        r.RetailOrderItem.EyeType,
                    }
                join l in RetailOrderItemSummary
                    on new { RetailOrderId = a.Id, EyeType = EyeTypeEnum.L.ToString() } equals new
                    {
                        l.RetailOrderItem.RetailOrderId,
                        l.RetailOrderItem.EyeType,
                    }
                select new RetailOrderSummary
                {
                    RetailOrder = a,
                    Store = b,
                    CustomerGroup = c,
                    RetailOrderItemSummaryR = r,
                    RetailOrderItemSummaryL = l,
                    RetailOrderTrackingSummarys = RetailOrderTrackingMainSummary
                        .Where(x => x.RetailOrderTracking.RetailOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog
                        .Where(x => x.EntityType == nameof(RetailOrder) && x.EntityId == a.Id)
                        .ToList(),
                };
            return query;
        }
    }
    #endregion

    #region 散镜订单项视图
    /// <summary>
    /// 散镜订单项视图
    /// </summary>
    public IQueryable<RetailOrderItemSummary> RetailOrderItemSummary
    {
        get
        {
            var query =
                from RetailOrderItem in RetailOrderItem
                join SalesSpu in SalesSpu on RetailOrderItem.SalesSpuId equals SalesSpu.Id
                join SpuSummary in SpuSummary on RetailOrderItem.SpuId equals SpuSummary.Spu.Id
                join Warehouse in Warehouse on RetailOrderItem.WarehouseId equals Warehouse.Id
                from CustomerSpu in CustomerSpu
                    .Where(x => x.Id == RetailOrderItem.CustomerSpuId)
                    .DefaultIfEmpty()
                from Brand in Brand.Where(x => x.Id == CustomerSpu.BrandId).DefaultIfEmpty()
                select new RetailOrderItemSummary
                {
                    RetailOrderItem = RetailOrderItem,
                    SalesSpu = SalesSpu,
                    CustomerSpu = CustomerSpu,
                    Brand = Brand,
                    SpuSummary = SpuSummary,
                    Warehouse = Warehouse,
                    Shelf1 = JsonFunctions.JsonValue(
                        EF.Property<string>(SpuSummary.Spu, "Attributes"),
                        "$.Shelf1"
                    ),
                    Shelf2 = JsonFunctions.JsonValue(
                        EF.Property<string>(SpuSummary.Spu, "Attributes"),
                        "$.Shelf2"
                    ),
                };
            return query;
        }
    }
    #endregion

    #region 散镜订单跟踪记录
    /// <summary>
    /// 散镜订单跟踪记录
    /// </summary>
    public IQueryable<RetailOrderTrackingSummary> RetailOrderTrackingSummary
    {
        get
        {
            return from a in RetailOrderTracking
                join b in RetailOrderSummary on a.RetailOrderId equals b.RetailOrder.Id
                from c in RetailOrderWorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from d in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from f in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new RetailOrderTrackingSummary
                {
                    RetailOrderTracking = a,
                    RetailOrderSummary = b,
                    RetailOrderWorkStep = c,
                    Employee = d,
                    OutDepartment = e,
                    InDepartment = f,
                };
        }
    }
    #endregion

    #region 散镜订单跟踪记录
    /// <summary>
    /// 散镜订单跟踪记录
    /// </summary>
    public IQueryable<RetailOrderTrackingMainSummary> RetailOrderTrackingMainSummary
    {
        get
        {
            return from a in RetailOrderTracking
                from c in RetailOrderWorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from d in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from f in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new RetailOrderTrackingMainSummary
                {
                    RetailOrderTracking = a,
                    RetailOrderWorkStep = c,
                    Employee = d,
                    OutDepartment = e,
                    InDepartment = f,
                };
        }
    }
    #endregion

    #region 外部散镜订单跟踪记录
    /// <summary>
    /// 外部散镜订单跟踪记录
    /// </summary>
    public IQueryable<ExternalRetailOrderTrackingSummary> ExternalRetailOrderTrackingSummary
    {
        get
        {
            return from a in ExternalRetailOrderTracking
                from b in RetailOrderWorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from c in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from d in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new ExternalRetailOrderTrackingSummary
                {
                    ExternalRetailOrderTracking = a,
                    RetailOrderWorkStep = b,
                    Employee = c,
                    OutDepartment = d,
                    InDepartment = e,
                };
        }
    }
    #endregion

    #region 出库单视图
    /// <summary>
    /// 出库单视图
    /// </summary>
    public IQueryable<LeaveStockOrderSummary> LeaveStockOrderSummary
    {
        get
        {
            var query =
                from a in LeaveStockOrder
                select new LeaveStockOrderSummary
                {
                    LeaveStockOrder = a,
                    LeaveStockOrderItemSummarys = LeaveStockOrderItemSummary
                        .Where(x => x.LeaveStockOrderItem.LeaveStockOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog
                        .Where(x => x.EntityType == nameof(LeaveStockOrder) && x.EntityId == a.Id)
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from LeaveStockOrderItem in LeaveStockOrderItem.Where(x =>
                            x.LeaveStockOrderId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == LeaveStockOrderItem.SpuId)
                            .DefaultIfEmpty()
                        from Warehouse in Warehouse
                            .Where(x => x.Id == LeaveStockOrderItem.WarehouseId)
                            .DefaultIfEmpty()
                        group new { Spu, Warehouse } by new
                        {
                            SpuCode = Spu.Code,
                            WarehouseCode = Warehouse.Code,
                        } into gg
                        select gg.Key.SpuCode + "|" + gg.Key.WarehouseCode
                    ),
                };
            return query;
        }
    }
    #endregion

    #region 出库单项视图
    /// <summary>
    /// 出库单项视图
    /// </summary>
    public IQueryable<LeaveStockOrderItemSummary> LeaveStockOrderItemSummary
    {
        get
        {
            var query =
                from a in LeaveStockOrderItem
                from b in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new LeaveStockOrderItemSummary
                {
                    LeaveStockOrderItem = a,
                    SkuSummary = b,
                    Warehouse = c,
                };
            return query;
        }
    }
    #endregion

    #region 入库单视图
    /// <summary>
    /// 入库单视图
    /// </summary>
    public IQueryable<EnterStockOrderSummary> EnterStockOrderSummary
    {
        get
        {
            var query =
                from a in EnterStockOrder
                select new EnterStockOrderSummary
                {
                    EnterStockOrder = a,
                    EnterStockOrderItemSummarys = EnterStockOrderItemSummary
                        .Where(x => x.EnterStockOrderItem.EnterStockOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog
                        .Where(x => x.EntityType == nameof(EnterStockOrder) && x.EntityId == a.Id)
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from EnterStockOrderItem in EnterStockOrderItem.Where(x =>
                            x.EnterStockOrderId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == EnterStockOrderItem.SpuId)
                        from Warehouse in Warehouse.Where(x =>
                            x.Id == EnterStockOrderItem.WarehouseId
                        )
                        group new { Spu, Warehouse } by new
                        {
                            SpuCode = Spu.Code,
                            WarehouseCode = Warehouse.Code,
                        } into gg
                        select gg.Key.SpuCode + "|" + gg.Key.WarehouseCode
                    ),
                };
            return query;
        }
    }
    #endregion

    #region 入库单项视图
    /// <summary>
    /// 入库单项视图
    /// </summary>
    public IQueryable<EnterStockOrderItemSummary> EnterStockOrderItemSummary
    {
        get
        {
            var query =
                from a in EnterStockOrderItem
                from b in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new EnterStockOrderItemSummary()
                {
                    EnterStockOrderItem = a,
                    SkuSummary = b,
                    Warehouse = c,
                };
            return query;
        }
    }
    #endregion

    #region 盘点单视图
    /// <summary>
    /// 盘点单视图
    /// </summary>
    public IQueryable<InventoryOrderSummary> InventoryOrderSummary
    {
        get
        {
            var query =
                from a in InventoryOrder
                select new InventoryOrderSummary
                {
                    InventoryOrder = a,
                    InventoryOrderItemSummarys = InventoryOrderItemSummary
                        .Where(x => x.InventoryOrderItem.InventoryOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog
                        .Where(x => x.EntityType == nameof(InventoryOrder) && x.EntityId == a.Id)
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from InventoryOrderItem in InventoryOrderItem.Where(x =>
                            x.InventoryOrderId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == InventoryOrderItem.SpuId)
                        from Warehouse in Warehouse.Where(x =>
                            x.Id == InventoryOrderItem.WarehouseId
                        )
                        group new { Spu, Warehouse } by new
                        {
                            SpuCode = Spu.Code,
                            WarehouseCode = Warehouse.Code,
                        } into gg
                        select gg.Key.SpuCode + "|" + gg.Key.WarehouseCode
                    ),
                };
            return query;
        }
    }
    #endregion

    #region 盘点单项视图
    /// <summary>
    /// 盘点单项视图
    /// </summary>
    public IQueryable<InventoryOrderItemSummary> InventoryOrderItemSummary
    {
        get
        {
            var query =
                from a in InventoryOrderItem
                from b in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new InventoryOrderItemSummary()
                {
                    InventoryOrderItem = a,
                    SkuSummary = b,
                    Warehouse = c,
                };
            return query;
        }
    }
    #endregion

    #region 采购单视图
    /// <summary>
    /// 采购单视图
    /// </summary>
    public IQueryable<PurchaseOrderSummary> PurchaseOrderSummary
    {
        get
        {
            var query =
                from a in PurchaseOrder
                from b in Position.Where(x => x.Id == a.PositionId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from d in Supplier.Where(x => x.Id == a.SupplierId).DefaultIfEmpty()
                select new PurchaseOrderSummary
                {
                    PurchaseOrder = a,
                    Position = b,
                    Company = c,
                    Supplier = d,
                    PurchaseOrderItemSummarys = PurchaseOrderItemSummary
                        .Where(x => x.PurchaseOrderItem.PurchaseOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog
                        .Where(x => x.EntityType == nameof(PurchaseOrder) && x.EntityId == a.Id)
                        .ToList(),
                    PositionCode =
                        a.ProductType == ProductTypeEnum.EndProduct.ToString() ? b.EndProductCode
                        : a.ProductType == ProductTypeEnum.SemiProduct.ToString()
                            ? b.SemiProductCode
                        : null,
                    CurrentSeq =
                        PurchaseOrder
                            .Where(x =>
                                x.CompanyId == a.CompanyId
                                && x.ProductType == a.ProductType
                                && x.CreationTime.Year == a.CreationTime.Year
                                && x.CreationTime.Month == a.CreationTime.Month
                                && string.Compare(a.Number, x.Number) > 0
                                && x.Status != PurchaseOrderStatusEnum.Canceled.ToString()
                            )
                            .Count() + 1,
                    SkuItems = string.Join(
                        " , ",
                        from PurchaseOrderItem in PurchaseOrderItem.Where(x =>
                            x.PurchaseOrderId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == PurchaseOrderItem.SpuId)
                        from Warehouse in Warehouse.Where(x =>
                            x.Id == PurchaseOrderItem.WarehouseId
                        )
                        group new { Spu, Warehouse } by new
                        {
                            SpuCode = Spu.Code,
                            WarehouseCode = Warehouse.Code,
                        } into gg
                        select gg.Key.SpuCode + "|" + gg.Key.WarehouseCode
                    ),
                    RelationNumber = PurchaseOrderItem.Any(item =>
                        item.PurchaseOrderId == a.Id && item.PurchaseOrderRelations.Any()
                    )
                        ? string.Join(
                            " , ",
                            (
                                from item in PurchaseOrderItem
                                where item.PurchaseOrderId == a.Id
                                from relation in PurchaseOrderRelation
                                where relation.PurchaseOrderItemId == item.Id
                                select relation.RelationNumber
                            ).Distinct()
                        )
                        : null,
                };
            return query;
        }
    }
    #endregion

    #region 采购单项视图
    /// <summary>
    /// 采购单项视图
    /// </summary>
    public IQueryable<PurchaseOrderItemSummary> PurchaseOrderItemSummary
    {
        get
        {
            var query =
                from a in PurchaseOrderItem
                from b in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new PurchaseOrderItemSummary
                {
                    PurchaseOrderItem = a,
                    SkuSummary = b,
                    Warehouse = c,
                };
            return query;
        }
    }
    #endregion

    #region 申购单视图
    /// <summary>
    /// 申购单视图
    /// </summary>
    public IQueryable<PurchaseRequisitionOrderSummary> PurchaseRequisitionOrderSummary
    {
        get
        {
            var query =
                from a in PurchaseRequisitionOrder
                from b in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from d in Work.Where(x =>
                        x.BusinessType == WorkBusinessTypeEnum.PurchaseRequisitionOrder.ToString()
                        && x.BusinessId == a.Id
                    )
                    .DefaultIfEmpty()
                select new PurchaseRequisitionOrderSummary
                {
                    PurchaseRequisitionOrder = a,
                    Department = b,
                    Company = c,
                    Work = d,
                    PurchaseRequisitionOrderItemSummarys = PurchaseRequisitionOrderItemSummary
                        .Where(x =>
                            x.PurchaseRequisitionOrderItem.PurchaseRequisitionOrderId == a.Id
                        )
                        .ToList(),
                    AuditLogs = AuditLog
                        .Where(x =>
                            x.EntityType == nameof(PurchaseRequisitionOrder) && x.EntityId == a.Id
                        )
                        .ToList(),
                    CurrentSeq =
                        PurchaseRequisitionOrder
                            .Where(x =>
                                x.DepartmentId == a.DepartmentId
                                && x.CreationTime.Year == a.CreationTime.Year
                                && x.CreationTime.Month == a.CreationTime.Month
                                && string.Compare(a.Number, x.Number) > 0
                                && x.Status
                                    != PurchaseRequisitionOrderStatusEnum.Canceled.ToString()
                            )
                            .Count() + 1,
                    PendingLeaveStockQty = LeaveStockBatch
                        .Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType
                                == BusinessOrderTypeEnum.PurchaseRequisitionOrder.ToString()
                            && x.RelationId == a.Id
                        )
                        .SelectMany(s => s.LeaveStockBatchItems)
                        .Sum(s => s.Qty),
                    //PendingPurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType
                    //            == BusinessOrderTypeEnum.PurchaseRequisitionOrder.ToString()
                    //        && x.RelationId == a.Id
                    //    )
                    //    .Sum(s => s.Qty - s.PurchaseQty),
                    //PurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Pending.ToString()
                    //        && x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType
                    //            == BusinessOrderTypeEnum.PurchaseRequisitionOrder.ToString()
                    //        && x.RelationId == a.Id
                    //    )
                    //    .Sum(s => s.PurchaseQty),
                };
            return query;
        }
    }
    #endregion

    #region 申购单项视图
    /// <summary>
    /// 申购单项视图
    /// </summary>
    public IQueryable<PurchaseRequisitionOrderItemSummary> PurchaseRequisitionOrderItemSummary
    {
        get
        {
            var query =
                from a in PurchaseRequisitionOrderItem
                from b in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                select new PurchaseRequisitionOrderItemSummary
                {
                    PurchaseRequisitionOrderItem = a,
                    SkuSummary = b,
                    PendingLeaveStockQty = LeaveStockBatch
                        .Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType
                                == BusinessOrderTypeEnum.PurchaseRequisitionOrder.ToString()
                            && x.RelationId == a.PurchaseRequisitionOrderId
                        )
                        .SelectMany(s => s.LeaveStockBatchItems)
                        .Where(x => x.RelationItemId == a.Id)
                        .Sum(s => s.Qty),
                    //PendingPurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType
                    //            == BusinessOrderTypeEnum.PurchaseRequisitionOrder.ToString()
                    //        && x.RelationId == a.PurchaseRequisitionOrderId
                    //    )
                    //    .SelectMany(s => s.PurchaseBatchItems)
                    //    .Where(x => x.RelationItemId == a.Id)
                    //    .Sum(s => s.Qty - s.PurchaseQty),
                    //PurchaseQty = PurchaseBatch
                    //    .Where(x =>
                    //        x.Status != PurchaseBatchStatusEnum.Pending.ToString()
                    //        && x.Status != PurchaseBatchStatusEnum.Canceled.ToString()
                    //        && x.RelationType
                    //            == BusinessOrderTypeEnum.PurchaseRequisitionOrder.ToString()
                    //        && x.RelationId == a.PurchaseRequisitionOrderId
                    //    )
                    //    .SelectMany(s => s.PurchaseBatchItems)
                    //    .Where(x => x.RelationItemId == a.Id)
                    //    .Sum(s => s.PurchaseQty),
                };
            return query;
        }
    }
    #endregion

    #region 出仓单视图
    /// <summary>
    /// 出仓单视图
    /// </summary>
    public IQueryable<LeaveWarehouseOrderSummary> LeaveWarehouseOrderSummary
    {
        get
        {
            return from a in LeaveWarehouseOrder
                from b in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.SendCompanyId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.DeliveryCompanyId).DefaultIfEmpty()
                select new LeaveWarehouseOrderSummary
                {
                    LeaveWarehouseOrder = a,
                    CustomerGroup = b,
                    SendCompany = c,
                    DeliveryCompany = d,
                    LeaveWarehouseOrderItemSummarys = LeaveWarehouseOrderItemSummary
                        .Where(x => x.LeaveWarehouseOrderItem.LeaveWarehouseOrderId == a.Id)
                        .ToList(),
                    //CurrentSeq =
                    //    LeaveWarehouseOrder
                    //        .Where(x =>
                    //            x.ProductType == a.ProductType
                    //            && x.Type == a.Type
                    //            && x.CreationTime.Year == a.CreationTime.Year
                    //            && x.CreationTime.Month == a.CreationTime.Month
                    //            && string.Compare(a.Number, x.Number) > 0
                    //        )
                    //        .Count() + 1,
                };
        }
    }
    #endregion

    #region 出仓单项视图
    /// <summary>
    /// 出仓单项视图
    /// </summary>
    public IQueryable<LeaveWarehouseOrderItemSummary> LeaveWarehouseOrderItemSummary
    {
        get
        {
            return from a in LeaveWarehouseOrderItem
                from b in LeaveStockBatch.Where(x => x.Id == a.LeaveStockBatchId).DefaultIfEmpty()
                from c in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from d in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from e in Company.Where(x => x.Id == b.CompanyId).DefaultIfEmpty()
                from f in Currency.Where(x => x.Id == e.CurrencyId).DefaultIfEmpty()
                select new LeaveWarehouseOrderItemSummary
                {
                    LeaveWarehouseOrderItem = a,
                    LeaveStockBatch = b,
                    SalesSpu = c,
                    Spu = d,
                    Company = e,
                    Currency = f,
                };
        }
    }
    #endregion

    #region 出仓单项查询视图
    /// <summary>
    /// 出仓单项查询视图
    /// </summary>
    public IQueryable<LeaveWarehouseOrderItemExpandedSummary> LeaveWarehouseOrderItemExpandedSummary
    {
        get
        {
            return from a in LeaveWarehouseOrderItem
                from b in LeaveStockBatch.Where(x => x.Id == a.LeaveStockBatchId).DefaultIfEmpty()
                from c in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from d in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from e in LeaveWarehouseOrder
                    .Where(x => x.Id == a.LeaveWarehouseOrderId)
                    .DefaultIfEmpty()
                from f in CustomerGroup.Where(x => x.Id == e.CustomerGroupId).DefaultIfEmpty()
                from g in Company.Where(x => x.Id == e.SendCompanyId).DefaultIfEmpty()
                from h in Company.Where(x => x.Id == e.DeliveryCompanyId).DefaultIfEmpty()
                from i in Company.Where(x => x.Id == b.CompanyId).DefaultIfEmpty()
                from j in Currency.Where(x => x.Id == i.CurrencyId).DefaultIfEmpty()
                select new LeaveWarehouseOrderItemExpandedSummary
                {
                    LeaveWarehouseOrderItem = a,
                    LeaveStockBatch = b,
                    SalesSpu = c,
                    Spu = d,
                    LeaveWarehouseOrder = e,
                    CustomerGroup = f,
                    SendCompany = g,
                    DeliveryCompany = h,
                    Currency = j,
                };
        }
    }
    #endregion

    #region 外部出库单视图
    /// <summary>
    /// 外部出库单视图
    /// </summary>
    public IQueryable<ExternalLeaveStockOrderSummary> ExternalLeaveStockOrderSummary
    {
        get
        {
            var query =
                from a in ExternalLeaveStockOrder
                from b in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from c in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                from d in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from e in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from f in Supplier.Where(x => x.Id == e.SupplierId).DefaultIfEmpty()
                select new ExternalLeaveStockOrderSummary
                {
                    Id = a.Id,
                    Number = a.Number,
                    ProductType = a.ProductType,
                    StoreId = a.StoreId,
                    StoreCode = b == null ? null : b.Code,
                    StoreName = b == null ? null : b.Name,
                    CustomerGroupId = a.CustomerGroupId,
                    CustomerGroupCode = c == null ? null : c.Code,
                    CustomerGroupName = c == null ? null : c.Name,
                    CustomerOrderNumber = a.CustomerOrderNumber,
                    CustomerPONumber = a.CustomerPONumber,
                    SalesSpuId = a.SalesSpuId,
                    SalesSpuCode = d == null ? a.SalesSpuCode : d.Code,
                    SalesSpuName = d == null ? null : d.Name,
                    SalesSpuDescription = d == null ? null : d.Description,
                    SalesSpuPacketInfo = d == null ? null : d.BulkOrderPacketInfo,
                    SpuId = a.SpuId,
                    SpuCode = e == null ? null : e.Code,
                    SpuName = e == null ? null : e.Name,
                    SpuDescription = e == null ? null : e.Description,
                    SupplierId = f == null ? null : f.Id,
                    SupplierCode = f == null ? null : f.Code,
                    SupplierName = f == null ? null : f.Name,
                    SupplierNumber = f == null ? null : f.Number,
                    OrderOn = a.OrderOn,
                    DeliveryOn = a.DeliveryOn,
                    OrderQty = a.OrderQty,
                    Qty = a.Qty,
                    Status = a.Status,
                    SongCangKu = a.SongCangKu,
                    FaLiao = a.FaLiao,
                    KouZhang = a.KouZhang,
                    SongBaoZhuang = a.SongBaoZhuang,
                    Etc = a.Etc,
                    DaMai = a.DaMai,
                    HuangYou = a.HuangYou,
                    DaYinTiaoMa = a.DaYinTiaoMa,
                    HuanJingDai = a.HuanJingDai,
                    TieBeiTie = a.TieBeiTie,
                    DaBao = a.DaBao,
                    ZhuangXiangMingXi = a.ZhuangXiangMingXi,
                    ChuHuoJianCha = a.ChuHuoJianCha,
                    FengXiang = a.FengXiang,
                    Remark = a.Remark,
                    IsPrinted = a.IsPrinted,
                    PrinterId = a.PrinterId,
                    Printer = a.Printer,
                    PrintedTime = a.PrintedTime,
                    FinisherId = a.FinisherId,
                    Finisher = a.Finisher,
                    FinishedTime = a.FinishedTime,
                    CancelerId = a.CancelerId,
                    Canceler = a.Canceler,
                    CanceledTime = a.CanceledTime,
                    CreatorId = a.CreatorId,
                    Creator = a.Creator,
                    CreationTime = a.CreationTime,
                    LastModifierId = a.LastModifierId,
                    LastModifier = a.LastModifier,
                    LastModificationTime = a.LastModificationTime,
                };
            return query;
        }
    }
    #endregion

    #region 外部出库单跟踪记录
    /// <summary>
    /// 外部出库单跟踪记录
    /// </summary>
    public IQueryable<ExternalLeaveStockOrderTrackingSummary> ExternalLeaveStockOrderTrackingSummary
    {
        get
        {
            return from a in ExternalLeaveStockOrderTracking
                from b in WorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from c in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from d in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new ExternalLeaveStockOrderTrackingSummary
                {
                    ExternalLeaveStockOrderTracking = a,
                    WorkStep = b,
                    Employee = c,
                    OutDepartment = d,
                    InDepartment = e,
                };
        }
    }
    #endregion

    #region 出入库记录视图
    /// <summary>
    /// 出入库记录项视图
    /// </summary>
    public IQueryable<StockActionLogSummary> StockActionLogSummary
    {
        get
        {
            var query =
                from a in StockActionLogView
                from b in SkuSummary.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                from d in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from e in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                select new StockActionLogSummary
                {
                    StockActionLogView = a,
                    SkuSummary = b,
                    Warehouse = c,
                    Store = d,
                    CustomerGroup = e,
                };

            return query;
        }
    }
    #endregion

    #region 产品出入库记录视图
    /// <summary>
    /// 产品出入库记录项视图
    /// </summary>
    public IQueryable<SpuStockActionLogSummary> SpuStockActionLogSummary
    {
        get
        {
            var query =
                from a in SpuStockActionLogView
                from b in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from c in Supplier.Where(x => x.Id == b.SupplierId).DefaultIfEmpty()
                from d in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                from e in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from f in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                select new SpuStockActionLogSummary
                {
                    SpuStockActionLogView = a,
                    Store = e,
                    CustomerGroup = f,
                    Spu = b,
                    Supplier = c,
                    Warehouse = d,
                };

            return query;
        }
    }

    #endregion

    #region 三联发票视图
    /// <summary>
    /// 三联发票视图
    /// </summary>
    public IQueryable<TripleInvoiceSummary> TripleInvoiceSummary
    {
        get
        {
            var query =
                from a in TripleInvoice
                from b in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from c in CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
                from d in SalesSpu.Where(x => x.Id == a.SalesSpuIdR).DefaultIfEmpty()
                from e in CustomerSpu.Where(x => x.Id == a.CustomerSpuIdR).DefaultIfEmpty()
                from f in Brand.Where(x => x.Id == e.BrandId).DefaultIfEmpty()
                from g in Spu.Where(x => x.Id == a.SpuIdR).DefaultIfEmpty()
                from h in Supplier.Where(x => x.Id == g.SupplierId).DefaultIfEmpty()
                from i in Warehouse.Where(x => x.Id == a.WarehouseIdR).DefaultIfEmpty()
                from j in SalesSpu.Where(x => x.Id == a.SalesSpuIdL).DefaultIfEmpty()
                from k in CustomerSpu.Where(x => x.Id == a.CustomerSpuIdL).DefaultIfEmpty()
                from l in Brand.Where(x => x.Id == k.BrandId).DefaultIfEmpty()
                from m in Spu.Where(x => x.Id == a.SpuIdL).DefaultIfEmpty()
                from n in Supplier.Where(x => x.Id == m.SupplierId).DefaultIfEmpty()
                from o in Warehouse.Where(x => x.Id == a.WarehouseIdL).DefaultIfEmpty()
                select new TripleInvoiceSummary
                {
                    TripleInvoice = a,
                    Store = b,
                    CustomerGroup = c,
                    SalesSpuR = d,
                    CustomerSpuR = e,
                    BrandR = f,
                    SpuR = g,
                    SupplierR = h,
                    WarehouseR = i,
                    SalesSpuL = j,
                    CustomerSpuL = k,
                    BrandL = l,
                    SpuL = m,
                    SupplierL = n,
                    WarehouseL = o,
                };
            return query;
        }
    }
    #endregion

    #region 装箱单视图
    /// <summary>
    /// 装箱单视图
    /// </summary>
    public IQueryable<PackingSlipSummary> PackingSlipSummary
    {
        get
        {
            return from a in PackingSlip
                from b in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                select new PackingSlipSummary { PackingSlip = a, Store = b };
        }
    }
    #endregion

    #region 订单事件视图
    /// <summary>
    /// 订单事件视图
    /// </summary>
    public IQueryable<OrderEventSummary> OrderEventSummary
    {
        get
        {
            var query =
                from a in OrderEvent
                select new OrderEventSummary
                {
                    OrderEvent = a,
                    Departments = DepartmentSummary
                        .Where(x =>
                            a.OrderEventDepartments.Select(s => s.DepartmentId)
                                .Contains(x.Department.Id)
                        )
                        .ToList(),
                    OrderEventItemSummarys = OrderEventItemSummary
                        .Where(x => x.OrderEventItem.OrderEventId == a.Id)
                        .ToList(),
                };
            return query;
        }
    }
    #endregion

    #region 订单事件项视图
    /// <summary>
    /// 订单事件项视图
    /// </summary>
    public IQueryable<OrderEventItemSummary> OrderEventItemSummary
    {
        get
        {
            var query =
                from a in OrderEventItem
                select new OrderEventItemSummary
                {
                    OrderEventItem = a,
                    Companies = CompanySummary
                        .Where(x =>
                            a.OrderEventItemCompanys.Select(s => s.CustomerGroupId)
                                .Contains(x.Company.Id)
                        )
                        .ToList(),
                };
            return query;
        }
    }
    #endregion

    #region 命令日志视图
    /// <summary>
    /// 命令日志视图
    /// </summary>
    public IQueryable<CommandLogSummary> CommandLogSummary
    {
        get
        {
            var query =
                from a in CommandLog
                from b in OperationLog.Where(x => x.TraceId == a.TraceId).DefaultIfEmpty()
                select new CommandLogSummary { CommandLog = a, OperationLog = b };
            return query;
        }
    }
    #endregion

    #region 错误事件视图
    /// <summary>
    /// 错误事件视图
    /// </summary>
    public IQueryable<ErrorEventSummary> ErrorEventSummary
    {
        get
        {
            return from a in Set<ErrorEvent>()
                select new ErrorEventSummary
                {
                    ErrorEvent = a,
                    Departments = Department
                        .Where(x =>
                            a.ErrorEvent_Departments.Select(s => s.DepartmentId).Contains(x.Id)
                        )
                        .ToList(),
                };
        }
    }
    #endregion

    #region 快递单项视图
    /// <summary>
    /// 快递单项视图
    /// </summary>
    public IQueryable<ExpressOrderItemSummary> ExpressOrderItemSummary
    {
        get
        {
            return from a in ExpressOrder
                from b in a.ExpressOrderItems.DefaultIfEmpty()
                select new ExpressOrderItemSummary { ExpressOrderItem = b, ExpressOrder = a };
        }
    }
    #endregion

    #region 通知事件视图
    /// <summary>
    /// 通知事件视图
    /// </summary>
    public IQueryable<NotificationEventSummary> NotificationEventSummary
    {
        get
        {
            return from a in Set<NotificationEvent>()
                select new NotificationEventSummary
                {
                    NotificationEvent = a,
                    Departments = Department
                        .Where(x =>
                            a.NotificationEvent_Departments.Select(s => s.DepartmentId)
                                .Contains(x.Id)
                        )
                        .ToList(),
                };
        }
    }
    #endregion


    #region 销售预估视图
    /// <summary>
    /// 销售预估视图
    /// </summary>
    public IQueryable<SalesForecastSummary> SalesForecastSummary
    {
        get
        {
            var query =
                from a in SalesForecast
                from b in CustomerGroup.Where(x => x.Id == a.CustomerId).DefaultIfEmpty()
                from c in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                select new SalesForecastSummary
                {
                    SalesForecast = a,
                    CustomerGroup = b,
                    Department = c,
                    SalesForecastItemSummarys = SalesForecastItemSummary
                        .Where(x =>
                            x.SalesForecastItem.SalesForecastId == a.Id
                            && !x.SalesForecastItem.IsDeleted
                        )
                        .OrderBy(x => x.SalesForecastItem.Id)
                        .ToList(),
                };
            return query;
        }
    }
    #endregion

    #region 销售预估产品行视图
    /// <summary>
    /// 销售预估产品行视图
    /// </summary>
    public IQueryable<SalesForecastItemSummary> SalesForecastItemSummary
    {
        get
        {
            return from a in SalesForecastItem
                select new SalesForecastItemSummary { SalesForecastItem = a };
        }
    }
    #endregion

    #region 半成品备货申请视图
    /// <summary>
    /// 半成品备货申请视图
    /// </summary>
    public IQueryable<SemiProductRequisitionSummary> SemiProductRequisitionSummary
    {
        get
        {
            var query =
                from a in SemiProductRequisition
                from b in CustomerGroup.Where(x => x.Id == a.CustomerId).DefaultIfEmpty()
                from c in Department.Where(x => x.Id == a.ApplicationDepartmentId).DefaultIfEmpty()
                from d in SalesForecast.Where(x => x.Id == a.SalesForecastId).DefaultIfEmpty()
                select new SemiProductRequisitionSummary
                {
                    SemiProductRequisition = a,
                    CustomerGroup = b,
                    Department = c,
                    SalesForecast = d,
                    SemiProductRequisitionItemSummarys = SemiProductRequisitionItemSummary
                        .Where(x =>
                            x.SemiProductRequisitionItem.SemiProductRequisitionId == a.Id
                            && !x.SemiProductRequisitionItem.IsDeleted
                        )
                        .OrderBy(x => x.SemiProductRequisitionItem.Id)
                        .ToList(),
                };
            return query;
        }
    }
    #endregion

    #region 半成品备货申请明细行视图
    /// <summary>
    /// 半成品备货申请明细行视图
    /// </summary>
    public IQueryable<SemiProductRequisitionItemSummary> SemiProductRequisitionItemSummary
    {
        get
        {
            return from a in SemiProductRequisitionItem
                select new SemiProductRequisitionItemSummary
                {
                    SemiProductRequisitionItem = a,
                    SemiProductRequisitionItemSkuSummarys = SemiProductRequisitionItemSkuSummary
                        .Where(x =>
                            x.SemiProductRequisitionItemSku.SemiProductRequisitionItemId == a.Id
                            && !x.SemiProductRequisitionItemSku.IsDeleted
                        )
                        .OrderBy(x => x.SemiProductRequisitionItemSku.Id)
                        .ToList(),
                };
        }
    }
    #endregion

    #region 半成品备货申请规格行视图
    /// <summary>
    /// 半成品备货申请规格行视图
    /// </summary>
    public IQueryable<SemiProductRequisitionItemSkuSummary> SemiProductRequisitionItemSkuSummary
    {
        get
        {
            return from a in Set<SemiProductRequisitionItemSku>()
                from b in Supplier.Where(x => x.Id == a.SupplierId).DefaultIfEmpty()
                select new SemiProductRequisitionItemSkuSummary
                {
                    SemiProductRequisitionItemSku = a,
                    Supplier = b,
                };
        }
    }
    #endregion

    #region 成品备货申请视图
    /// <summary>
    /// 成品备货申请视图
    /// </summary>
    public IQueryable<EndProductRequisitionSummary> EndProductRequisitionSummary
    {
        get
        {
            var query =
                from a in EndProductRequisition
                from b in CustomerGroup.Where(x => x.Id == a.CustomerId).DefaultIfEmpty()
                from c in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                select new EndProductRequisitionSummary
                {
                    EndProductRequisition = a,
                    CustomerGroup = b,
                    Department = c,
                    EndProductRequisitionItemSummarys = EndProductRequisitionItemSummary
                        .Where(x =>
                            x.EndProductRequisitionItem.EndProductRequisitionId == a.Id
                            && !x.EndProductRequisitionItem.IsDeleted
                        )
                        .OrderBy(x => x.EndProductRequisitionItem.Id)
                        .ToList(),
                };
            return query;
        }
    }
    #endregion

    #region 成品备货申请明细行视图
    /// <summary>
    /// 成品备货申请明细行视图
    /// </summary>
    public IQueryable<EndProductRequisitionItemSummary> EndProductRequisitionItemSummary
    {
        get
        {
            return from a in EndProductRequisitionItem
                select new EndProductRequisitionItemSummary { EndProductRequisitionItem = a };
        }
    }
    #endregion
}
