#nullable enable
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Views;
using Snow.Domain.Entities;
using SpuStockView = MXERP.Application.Views.SpuStockView;
using StockActionLogView = MXERP.Application.Views.StockActionLogView;
using SpuStockActionLogView = MXERP.Application.Views.SpuStockActionLogView;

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
        : base(options)
    {
    }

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
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException("只读上下文不允许保存更改。");
    }

    #region 成品代码配置视图
    /// <summary>
    /// 成品代码配置视图
    /// </summary>
    public IQueryable<EndProductCodeConfigView> EndProductCodeConfigView
    {
        get
        {
            return from a in EndProductCodeConfig
                from b in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                select new EndProductCodeConfigView
                {
                    EndProductCodeConfig = a,
                    Spu = b,
                };
        }
    }
    #endregion

    #region 产品视图
    /// <summary>
    /// 产品视图
    /// </summary>
    public IQueryable<SpuView> SpuView
    {
        get
        {
            return from a in Spu
                from b in Supplier.Where(x => x.Id == a.SupplierId).DefaultIfEmpty()
                from c in SpuBrand.Where(x => x.Id == a.BrandId).DefaultIfEmpty()
                from d in Currency.Where(x => x.Id == a.CurrencyId).DefaultIfEmpty()
                from e in Unit.Where(x => x.Id == a.UnitId).DefaultIfEmpty()
                from f in TaxRate.Where(x => x.Id == a.TaxRateId).DefaultIfEmpty()
                select new SpuView
                {
                    Spu = a,
                    Supplier = b,
                    SpuBrand = c,
                    Currency = d,
                    Unit = e,
                    TaxRate = f,
                    AttachmentIds = Attachment.Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.Spu.ToString() && x.OwnerId == a.Id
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
    public IQueryable<SkuView> SkuView
    {
        get
        {
            return from a in Sku
                from b in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from c in Supplier.Where(x => x.Id == b.SupplierId).DefaultIfEmpty()
                from d in SpuBrand.Where(x => x.Id == b.BrandId).DefaultIfEmpty()
                from e in Currency.Where(x => a.CurrencyId.HasValue ? x.Id == a.CurrencyId : x.Id == b.CurrencyId)
                    .DefaultIfEmpty()
                from f in Unit.Where(x => a.UnitId.HasValue ? x.Id == a.UnitId : x.Id == b.UnitId)
                    .DefaultIfEmpty()
                from g in TaxRate.Where(x => a.TaxRateId.HasValue ? x.Id == a.TaxRateId : x.Id == b.TaxRateId)
                    .DefaultIfEmpty()
                select new SkuView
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
    public IQueryable<StockView> StockView
    {
        get
        {
            return from a in Stock
                from b in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new StockView
                {
                    Stock = a,
                    SkuView = b,
                    Warehouse = c,
                    SpuCode = b == null || b.Spu == null ? null : b.Spu.Code,
                    WarehouseCode = c == null ? null : c.Code,
                    DegreesType =
                        Convert.ToInt32(JsonFunctions.JsonValue(EF.Property<string>(a, nameof(a.SpecAttributes)), "$.Sph")) > 0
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
    public IQueryable<SpuStockView> SpuStockView
    {
        get
        {
            return from a in Stock
                    .GroupBy(s => new
                    {
                        s.ProductType,
                        s.SpuId,
                        s.WarehouseId,
                    })
                    .Select(s => new
                    {
                        ProductType = s.Key.ProductType,
                        SpuId = s.Key.SpuId,
                        WarehouseId = s.Key.WarehouseId,
                        Qty = s.Sum(sum => sum.Qty),
                        FreezeQty = s.Sum(sum => sum.FreezeQty),
                        UpperLimitQty = s.Sum(sum => sum.UpperLimitQty),
                        LowerLimitQty = s.Sum(sum => sum.LowerLimitQty),
                    })
                from b in SpuView.Where(x => x.Spu.Id == a.SpuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new SpuStockView
                {
                    ProductType = a.ProductType,
                    SpuId = a.SpuId,
                    WarehouseId = a.WarehouseId,
                    Qty = a.Qty,
                    FreezeQty = a.FreezeQty,
                    UpperLimitQty = a.UpperLimitQty,
                    LowerLimitQty = a.LowerLimitQty,
                    SpuView = b,
                    Warehouse = c,
                };
        }
    }
    #endregion

    #region 成品库存视图
    /// <summary>
    /// 成品库存视图
    /// </summary>
    public IQueryable<EndProductSpuStockView> EndProductSpuStockView
    {
        get
        {
            var query =
                from a in Stock.Where(x => x.ProductType == ProductTypeEnum.EndProduct.ToString())
                    .GroupBy(x => new
                    {
                        DegreesType = Convert.ToInt32(JsonFunctions.JsonValue(EF.Property<string>(x, nameof(x.SpecAttributes)), "$.Sph")) > 0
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
                select new EndProductSpuStockView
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
    public IQueryable<SalesSpuView> SalesSpuView
    {
        get
        {
            return from a in SalesSpu
                from b in CompanyView.Where(x => x.Company.Id == a.CompanyId).DefaultIfEmpty()
                select new SalesSpuView()
                {
                    SalesSpu = a,
                    CompanyView = b,
                    AttachmentIds = Attachment.Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.SalesLens.ToString() && x.OwnerId == a.Id
                        )
                        .Select(s => s.Id)
                        .ToList(),
                    MarkingAttachmentIds = Attachment.Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.SalesLensMarking.ToString() && x.OwnerId == a.Id
                        )
                        .Select(s => s.Id)
                        .ToList(),
                    SalesSpuAssignItemViews = SalesSpuAssignItemView
                        .Where(x => x.SalesSpuAssignItem.SalesSpuId == a.Id)
                        .ToList(),
                    SalesSpuWorkStepViews = SalesSpuWorkStepView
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
    public IQueryable<SalesSpuAssignItemView> SalesSpuAssignItemView
    {
        get
        {
            return from a in SalesSpuAssignItem
                from b in SpuView.Where(x => x.Spu.Id == a.SpuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new SalesSpuAssignItemView
                {
                    SalesSpuAssignItem = a,
                    SpuView = b,
                    Warehouse = c,
                };
        }
    }
    #endregion

    #region 销售产品工序视图
    /// <summary>
    /// 销售产品工序视图
    /// </summary>
    public IQueryable<SalesSpuWorkStepView> SalesSpuWorkStepView
    {
        get
        {
            return from a in SalesSpuWorkStep
                from b in WorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                select new SalesSpuWorkStepView { SalesSpuWorkStep = a, WorkStep = b };
        }
    }
    #endregion

    #region 销售产品路线视图
    /// <summary>
    /// 销售产品路线视图
    /// </summary>
    public IQueryable<SalesSpuRoutingView> SalesSpuRoutingView
    {
        get
        {
            return from a in SalesSpuRouting
                from b in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from c in Routing.Where(x => x.Id == a.RoutingId).DefaultIfEmpty()
                select new SalesSpuRoutingView { SalesSpuRouting = a, Spu = b, Routing = c };
        }
    }
    #endregion

    #region 销售产品具体信息视图
    /// <summary>
    /// 销售产品具体视图
    /// </summary>
    public IQueryable<SalesSpuSpecificInfoView> SalesSpuSpecificInfoView
    {
        get
        {
            return from a in SalesSpu
                from b in a.SalesSpuAssignItems.DefaultIfEmpty()
                from c in CompanyView.Where(x => x.Company.Id == a.CompanyId).DefaultIfEmpty()
                from d in SpuView.Where(x => x.Spu.Id == b.SpuId).DefaultIfEmpty()
                from e in Warehouse.Where(x => x.Id == b.WarehouseId).DefaultIfEmpty()
                select new SalesSpuSpecificInfoView()
                {
                    SalesSpu = a,
                    SalesSpuAssignItem = b,
                    CompanyView = c,
                    SpuView = d,
                    Warehouse = e,
                    SalesSpuWorkStepViews = SalesSpuWorkStepView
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
    public IQueryable<SalesSkuView> SalesSkuView
    {
        get
        {
            return from a in SalesSku
                from b in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from c in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                select new SalesSkuView
                {
                    SalesSku = a,
                    CompanyCode = b == null ? null : b.Code,
                    CompanyName = b == null ? null : b.Name,
                    SalesSpuCode = c == null ? null : c.Code,
                    SalesSpuName = c == null ? null : c.Name,
                    SalesSpuDescription = c == null ? null : c.Description,
                    SalesSpuAttributes = c == null ? null : c.Attributes,
                };
        }
    }
    #endregion

    #region 销售产品其他分配项
    /// <summary>
    /// 销售产品其他分配项
    /// </summary>
    public IQueryable<SalesSpuOtherAssignItemView> SalesSpuOtherAssignItemView
    {
        get
        {
            var query =
                from a in SalesSpuOtherAssignItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == b.CompanyId).DefaultIfEmpty()
                from d in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from e in Supplier.Where(x => x.Id == d.SupplierId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new SalesSpuOtherAssignItemView
                {
                    SalesSpuOtherAssignItem = a,
                    SalesSpu = b,
                    Company = c,
                    Spu = d,
                    Supplier = e,
                    Warehouse = f,
                };
            return query;
        }
    }
    #endregion

    #region 用户视图
    public IQueryable<UserView> UserView
    {
        get
        {
            return from a in User
                select new UserView
                {
                    User = a,
                    Roles = (
                        from c in UserRole
                        from d in Role.Where(x => x.Id == c.RoleId).DefaultIfEmpty()
                        where c.UserId == a.Id && d != null
                        orderby d.CreationTime descending
                        select d
                    ).ToList(),
                    PostViews = (
                        from e in PostView
                        from f in UserPost.Where(x => x.PostId == e.Post.Id).DefaultIfEmpty()
                        where f.UserId == a.Id
                        select e
                    ).ToList(),
                };
        }
    }
    #endregion

    #region 部门视图
    public IQueryable<DepartmentView> DepartmentView
    {
        get
        {
            return from a in Department
                from b in Department.Where(x => x.Id == a.ParentId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new DepartmentView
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
    public IQueryable<PostView> PostView
    {
        get
        {
            return from a in Post
                from b in DepartmentView.Where(x => x.Department.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Rank.Where(x => x.Id == a.RankId).DefaultIfEmpty()
                select new PostView
                {
                    Post = a,
                    DepartmentView = b,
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
    public IQueryable<CompanyView> CompanyView
    {
        get
        {
            var query =
                from a in Company
                from c in Currency.Where(x => x.Id == a.CurrencyId).DefaultIfEmpty()
                select new CompanyView { Company = a, Currency = c };
            return query;
        }
    }
    #endregion

    #region 门店视图
    /// <summary>
    /// 门店视图
    /// </summary>
    public IQueryable<StoreView> StoreView
    {
        get
        {
            return from a in Store
                from b in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new StoreView
                {
                    Store = a,
                    Company = b,
                };
        }
    }
    #endregion

    #region 门店联系人
    /// <summary>
    /// 门店联系人
    /// </summary>
    public IQueryable<StoreContactView> StoreContactView
    {
        get
        {
            return from a in StoreContact
                from b in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new StoreContactView { StoreContact = a, Company = b };
        }
    }
    #endregion

    #region 供应商视图
    /// <summary>
    /// 产品视图
    /// </summary>
    public IQueryable<SupplierView> SupplierView
    {
        get
        {
            return from a in Supplier
                from b in TaxRate.Where(x => x.Id == a.TaxRateId).DefaultIfEmpty()
                select new SupplierView { Supplier = a, TaxRate = b };
        }
    }
    #endregion

    #region 客人产品视图
    /// <summary>
    /// 客人产品视图
    /// </summary>
    public IQueryable<CustomerSpuView> CustomerSpuView
    {
        get
        {
            return from a in CustomerSpu
                join b in SalesSpu on a.SalesSpuId equals b.Id into salesSpuJoin
                from b in salesSpuJoin.DefaultIfEmpty()
                join c in Company on (long?)b.CompanyId equals c.Id into companyJoin
                from c in companyJoin.DefaultIfEmpty()
                join d in Brand on a.BrandId equals d.Id into brandJoin
                from d in brandJoin.DefaultIfEmpty()
                select new CustomerSpuView
                {
                    CustomerSpu = a,
                    SalesSpu = b,
                    Company = c,
                    Brand = d,
                    AttachmentIds = Attachment.Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.CustomerLens.ToString() && x.OwnerId == a.Id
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
    public IQueryable<EmployeeView> EmployeeView
    {
        get
        {
            return from a in Employee
                from b in DepartmentView.Where(x => x.Department.Id == a.DepartmentId).DefaultIfEmpty()
                select new EmployeeView { Employee = a, DepartmentView = b };
        }
    }
    #endregion

    #region 工作步骤视图
    /// <summary>
    /// 工作步骤视图
    /// </summary>
    public IQueryable<WorkStepView> WorkStepView
    {
        get
        {
            return from a in WorkStep
                from b in WorkStep.Where(x => x.DepartmentId == a.DepartmentId && x.Sequence == a.Sequence - 1).DefaultIfEmpty()
                from c in WorkStep.Where(x => x.DepartmentId == a.DepartmentId && x.Sequence == a.Sequence + 1).DefaultIfEmpty()
                from d in DepartmentView.Where(x => x.Department.Id == a.DepartmentId).DefaultIfEmpty()
                select new WorkStepView
                {
                    WorkStep = a,
                    PrevWorkStep = b,
                    NextWorkStep = c,
                    DepartmentView = d,
                };
        }
    }
    #endregion

    #region 散镜工作步骤视图
    /// <summary>
    /// 散镜工作步骤视图
    /// </summary>
    public IQueryable<RetailOrderWorkStepView> RetailOrderWorkStepView
    {
        get
        {
            return from a in RetailOrderWorkStep
                from b in RetailOrderWorkStep.Where(x => x.DepartmentId == a.DepartmentId && x.Sequence == a.Sequence - 1).DefaultIfEmpty()
                from c in RetailOrderWorkStep.Where(x => x.DepartmentId == a.DepartmentId && x.Sequence == a.Sequence + 1).DefaultIfEmpty()
                from d in DepartmentView.Where(x => x.Department.Id == a.DepartmentId).DefaultIfEmpty()
                select new RetailOrderWorkStepView
                {
                    WorkStep = a,
                    PrevWorkStep = b,
                    NextWorkStep = c,
                    DepartmentView = d,
                };
        }
    }
    #endregion

    #region 批量订单视图
    /// <summary>
    /// 批量订单视图
    /// </summary>
    public IQueryable<BulkOrderView> BulkOrderView
    {
        get
        {
            var query =
                from a in BulkOrder
                from b in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new BulkOrderView
                {
                    BulkOrder = a,
                    BulkOrderItemViews = BulkOrderItemView.Where(x => x.BulkOrderItem.BulkOrderId == a.Id).ToList(),
                    Store = b,
                    Company = c,
                    AuditLogs = AuditLog.Where(x =>
                            x.EntityType == nameof(BulkOrder) && x.EntityId == a.Id
                        )
                        .ToList(),
                    PendingLeaveStockQty = LeaveStockBatch.Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == a.Id
                        )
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
    public IQueryable<BulkOrderItemView> BulkOrderItemView
    {
        get
        {
            var query =
                from a in BulkOrderItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from f in Supplier.Where(x => x.Id == e.SupplierId).DefaultIfEmpty()
                from g in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new BulkOrderItemView
                {
                    BulkOrderItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    Spu = e,
                    Supplier = f,
                    Warehouse = g,
                    BulkOrderItemSkuViews = BulkOrderItemSkuView
                        .Where(x => x.BulkOrderItemSku.BulkOrderItemId == a.Id)
                        .ToList(),
                    AttachmentIds = Attachment.Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.BulkOrderItem.ToString() && x.OwnerId == a.Id
                        )
                        .Select(s => s.Id)
                        .ToList(),
                    PendingLeaveStockQty = LeaveStockBatch.Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == a.BulkOrderId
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
    public IQueryable<BulkOrderItemSkuView> BulkOrderItemSkuView
    {
        get
        {
            var query =
                from a in Set<BulkOrderItemRange>()
                from b in BulkOrderItem.Where(x => x.Id == a.BulkOrderItemId).DefaultIfEmpty()
                from c in SalesSku.Where(x => x.Id == a.SalesSkuId).DefaultIfEmpty()
                from d in SalesSpu.Where(x => x.Id == c.SalesSpuId).DefaultIfEmpty()
                select new BulkOrderItemSkuView
                {
                    BulkOrderItemSku = a,
                    SalesSku = c,
                    SalesSpu = d,
                    BulkOrderId = b.BulkOrderId,
                    PendingLeaveStockQty = LeaveStockBatch.Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == b.BulkOrderId
                            && x.RelationItemId == b.Id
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
    public IQueryable<BulkOrderAssignView> BulkOrderAssignView
    {
        get
        {
            var query =
                from a in BulkOrderItem
                select new BulkOrderAssignView
                {
                    BulkOrderId = a.BulkOrderId,
                    BulkOrderItemId = a.Id,
                    LeaveStockPlan = LeaveStockPlan.Where(x =>
                            x.RelationType == BusinessOrderTypeEnum.BulkOrder.ToString()
                            && x.RelationId == a.BulkOrderId
                            && x.RelationItemId == a.Id
                        )
                        .FirstOrDefault(),
                    PurchasePlan = PurchasePlan.Where(x =>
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
    /// 批量订单项查询视图
    /// </summary>
    public IQueryable<BulkOrderItemQueryView> BulkOrderItemQueryView
    {
        get
        {
            var query =
                from a in BulkOrderItem
                from b in SalesSpuView.Where(x => x.SalesSpu.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in SpuView.Where(x => x.Spu.Id == a.SpuId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                from g in BulkOrder.Where(x => x.Id == a.BulkOrderId).DefaultIfEmpty()
                from h in Store.Where(x => x.Id == g.StoreId).DefaultIfEmpty()
                from i in Company.Where(x => x.Id == g.CompanyId).DefaultIfEmpty()
                from j in LeaveStockPlanView
                    .Where(x =>
                        x.LeaveStockPlan.RelationId == a.BulkOrderId && x.LeaveStockPlan.RelationItemId == a.Id
                    )
                    .DefaultIfEmpty()
                from k in PurchasePlanView
                    .Where(x => x.PurchasePlan.RelationId == a.BulkOrderId && x.PurchasePlan.RelationItemId == a.Id)
                    .DefaultIfEmpty()
                select new BulkOrderItemQueryView
                {
                    BulkOrderItem = a,
                    SalesSpuView = b,
                    CustomerSpu = c,
                    Brand = d,
                    SpuView = e,
                    Warehouse = f,
                    BulkOrder = g,
                    Store = h,
                    Company = i,
                    BulkOrderItemSkuViews = BulkOrderItemSkuView
                        .Where(x => x.BulkOrderItemSku.BulkOrderItemId == a.Id)
                        .ToList(),
                    AttachmentIds = Attachment.Where(x =>
                            x.OwnerType == AttachmentOwnerTypeEnum.BulkOrderItem.ToString() && x.OwnerId == a.Id
                        )
                        .Select(s => s.Id)
                        .ToList(),
                    PendingLeaveStockQty = LeaveStockBatch.Where(x =>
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
                    //        && x.RelationItemId == a.Id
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
                    //        && x.RelationItemId == a.Id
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

    #region 出库计划视图
    /// <summary>
    /// 出库计划视图
    /// </summary>
    public IQueryable<LeaveStockPlanView> LeaveStockPlanView
    {
        get
        {
            var query =
                from a in LeaveStockPlan
                from b in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new LeaveStockPlanView
                {
                    LeaveStockPlan = a,
                    Department = b,
                    Store = c,
                    Company = d,
                    LeaveStockPlanItemViews = LeaveStockPlanItemView
                        .Where(x => x.LeaveStockPlanItem.LeaveStockPlanId == a.Id)
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from LeaveStockPlanItem in LeaveStockPlanItem.Where(x =>
                            x.LeaveStockPlanId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == LeaveStockPlanItem.SpuId)
                        from Warehouse in Warehouse.Where(x => x.Id == LeaveStockPlanItem.WarehouseId)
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

    #region 出库计划项视图
    public IQueryable<LeaveStockPlanItemView> LeaveStockPlanItemView
    {
        get
        {
            var query =
                from a in LeaveStockPlanItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new LeaveStockPlanItemView
                {
                    LeaveStockPlanItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    SkuView = e,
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
    public IQueryable<LeaveStockBatchView> LeaveStockBatchView
    {
        get
        {
            var query =
                from a in LeaveStockBatch
                from b in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new LeaveStockBatchView
                {
                    LeaveStockBatch = a,
                    Department = b,
                    Store = c,
                    Company = d,
                    LeaveStockBatchItemViews = LeaveStockBatchItemView
                        .Where(x => x.LeaveStockBatchItem.LeaveStockBatchId == a.Id)
                        .ToList(),
                    LeaveStockBatchWorkStepViews = LeaveStockBatchWorkStepView
                        .Where(x => x.LeaveStockBatchWorkStep.LeaveStockBatchId == a.Id)
                        .ToList(),
                    LeaveStockBatchTrackingViews = LeaveStockBatchTrackingView
                        .Where(x => x.LeaveStockBatchTracking.LeaveStockBatchId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog.Where(x =>
                            x.EntityType == nameof(LeaveStockBatch) && x.EntityId == a.Id
                        )
                        .ToList(),
                    LeaveStockBatchItemView = LeaveStockBatchItemView
                        .Where(x => x.LeaveStockBatchItem.LeaveStockBatchId == a.Id)
                        .First(),
                    SkuItems = string.Join(
                        " , ",
                        from LeaveStockBatchItem in LeaveStockBatchItem.Where(x =>
                            x.LeaveStockBatchId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == LeaveStockBatchItem.SpuId)
                        from Warehouse in Warehouse.Where(x => x.Id == LeaveStockBatchItem.WarehouseId)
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

    #region 出库批次项视图
    /// <summary>
    /// 出库批次项视图
    /// </summary>
    public IQueryable<LeaveStockBatchItemView> LeaveStockBatchItemView
    {
        get
        {
            var query =
                from a in LeaveStockBatchItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new LeaveStockBatchItemView
                {
                    LeaveStockBatchItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    SkuView = e,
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
    public IQueryable<LeaveStockBatchWorkStepView> LeaveStockBatchWorkStepView
    {
        get
        {
            var query =
                from a in LeaveStockBatchWorkStep
                from b in WorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                select new LeaveStockBatchWorkStepView { LeaveStockBatchWorkStep = a, WorkStep = b };
            return query;
        }
    }
    #endregion

    #region 出库批次开单视图
    /// <summary>
    /// 出库批次开单视图
    /// </summary>
    public IQueryable<LeaveStockBatchBillView> LeaveStockBatchBillView
    {
        get
        {
            return from a in LeaveStockBatchItem.GroupBy(g => new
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
                from e in DepartmentView.Where(x => x.Department.Id == b.DepartmentId).DefaultIfEmpty()
                from f in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from g in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from h in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                where b.Status == LeaveStockBatchStatusEnum.Finished.ToString()
                select new LeaveStockBatchBillView
                {
                    Key = a.LeaveStockBatchId.ToString() + "|" + a.SalesSpuId.ToString() + "|" + a.SpuId.ToString(),
                    LeaveStockBatchId = a.LeaveStockBatchId!.Value,
                    SalesSpuId = a.SalesSpuId,
                    CustomerSpuId = a.CustomerSpuId,
                    SpuId = a.SpuId,
                    Qty = a.Qty,
                    LeaveStockBatch = b,
                    Store = c,
                    Company = d,
                    DepartmentView = e,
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
    public IQueryable<LeaveStockBatchItemQueryView> LeaveStockBatchItemQueryView
    {
        get
        {
            var query =
                from a in LeaveStockBatchItem.GroupBy(g => new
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
                from e in DepartmentView.Where(x => x.Department.Id == b.DepartmentId).DefaultIfEmpty()
                from f in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from g in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from h in Brand.Where(x => x.Id == g.BrandId).DefaultIfEmpty()
                from i in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from j in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new LeaveStockBatchItemQueryView
                {
                    LeaveStockBatchId = a.LeaveStockBatchId!.Value,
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
                    DepartmentView = e,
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
    public IQueryable<LeaveStockBatchTrackingView> LeaveStockBatchTrackingView
    {
        get
        {
            return from a in LeaveStockBatchTracking
                from b in WorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from c in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from d in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new LeaveStockBatchTrackingView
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
    public IQueryable<PurchasePlanView> PurchasePlanView
    {
        get
        {
            var query =
                from a in PurchasePlan
                from b in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new PurchasePlanView
                {
                    PurchasePlan = a,
                    Department = b,
                    Store = c,
                    Company = d,
                    PurchasePlanItemViews = PurchasePlanItemView
                        .Where(x => x.PurchasePlanItem.PurchasePlanId == a.Id)
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from PurchasePlanItem in PurchasePlanItem.Where(x => x.PurchasePlanId == a.Id)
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
    public IQueryable<PurchasePlanItemView> PurchasePlanItemView
    {
        get
        {
            var query =
                from a in PurchasePlanItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new PurchasePlanItemView
                {
                    PurchasePlanItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    SkuView = e,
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
    public IQueryable<PurchaseBatchView> PurchaseBatchView
    {
        get
        {
            var query =
                from a in PurchaseBatch
                from b in Department.Where(x => x.Id == a.DepartmentId).DefaultIfEmpty()
                from c in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from e in LeaveStockBatch.Where(x =>
                        a.RelationType == BusinessOrderTypeEnum.LeaveStockBatch.ToString() && x.Id == a.RelationId
                    )
                    .DefaultIfEmpty()
                select new PurchaseBatchView
                {
                    PurchaseBatch = a,
                    Department = b,
                    Store = c,
                    Company = d,
                    PurchaseBatchItemViews = PurchaseBatchItemView
                        .Where(x => x.PurchaseBatchItem.PurchaseBatchId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog.Where(x =>
                            x.EntityType == nameof(PurchaseBatch) && x.EntityId == a.Id
                        )
                        .ToList(),
                    PurchaseBatchItemView = PurchaseBatchItemView
                        .Where(x => x.PurchaseBatchItem.PurchaseBatchId == a.Id)
                        .First(),
                    SkuItems = string.Join(
                        " , ",
                        from PurchaseBatchItem in PurchaseBatchItem.Where(x => x.PurchaseBatchId == a.Id)
                        from Spu in Spu.Where(x => x.Id == PurchaseBatchItem.SpuId)
                        from Warehouse in Warehouse.Where(x => x.Id == PurchaseBatchItem.WarehouseId)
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
                    PendingLeaveStockQty = LeaveStockBatch.Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString() && x.PurchaseBatchId == a.Id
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
    public IQueryable<PurchaseBatchItemView> PurchaseBatchItemView
    {
        get
        {
            var query =
                from a in PurchaseBatchItem
                from b in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from c in CustomerSpu.Where(x => x.Id == a.CustomerSpuId).DefaultIfEmpty()
                from d in Brand.Where(x => x.Id == c.BrandId).DefaultIfEmpty()
                from e in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from f in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new PurchaseBatchItemView
                {
                    PurchaseBatchItem = a,
                    SalesSpu = b,
                    CustomerSpu = c,
                    Brand = d,
                    SkuView = e,
                    Warehouse = f,
                    PendingLeaveStockQty = LeaveStockBatch.Where(x =>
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
    public IQueryable<RetailOrderView> RetailOrderView
    {
        get
        {
            var query =
                from a in RetailOrder
                join b in Store on a.StoreId equals b.Id
                join c in Company on a.CompanyId equals c.Id
                join r in RetailOrderItemView
                    on new { RetailOrderId = (long?)a.Id, EyeType = EyeTypeEnum.R.ToString() } equals new
                    {
                        r.RetailOrderItem.RetailOrderId,
                        r.RetailOrderItem.EyeType,
                    }
                join l in RetailOrderItemView
                    on new { RetailOrderId = (long?)a.Id, EyeType = EyeTypeEnum.L.ToString() } equals new
                    {
                        l.RetailOrderItem.RetailOrderId,
                        l.RetailOrderItem.EyeType,
                    }
                select new RetailOrderView
                {
                    RetailOrder = a,
                    Store = b,
                    Company = c,
                    RetailOrderItemViewR = r,
                    RetailOrderItemViewL = l,
                    RetailOrderTrackingViews = RetailOrderTrackingMainView
                        .Where(x => x.RetailOrderTracking.RetailOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog.Where(x =>
                            x.EntityType == nameof(RetailOrder) && x.EntityId == a.Id
                        )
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
    public IQueryable<RetailOrderItemView> RetailOrderItemView
    {
        get
        {
            var query =
                from RetailOrderItem in RetailOrderItem
                join SalesSpu in SalesSpu on RetailOrderItem.SalesSpuId equals SalesSpu.Id
                join SpuView in SpuView on RetailOrderItem.SpuId equals SpuView.Spu.Id
                join Warehouse in Warehouse on RetailOrderItem.WarehouseId equals Warehouse.Id
                from CustomerSpu in CustomerSpu.Where(x => x.Id == RetailOrderItem.CustomerSpuId)
                    .DefaultIfEmpty()
                from Brand in Brand.Where(x => x.Id == CustomerSpu.BrandId).DefaultIfEmpty()
                select new RetailOrderItemView
                {
                    RetailOrderItem = RetailOrderItem,
                    SalesSpu = SalesSpu,
                    CustomerSpu = CustomerSpu,
                    Brand = Brand,
                    SpuView = SpuView,
                    Warehouse = Warehouse,
                };
            return query;
        }
    }
    #endregion

    #region 散镜订单跟踪记录
    /// <summary>
    /// 散镜订单跟踪记录
    /// </summary>
    public IQueryable<RetailOrderTrackingView> RetailOrderTrackingView
    {
        get
        {
            return from a in RetailOrderTracking
                join b in RetailOrderView on a.RetailOrderId equals b.RetailOrder.Id
                from c in RetailOrderWorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from d in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from f in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new RetailOrderTrackingView
                {
                    RetailOrderTracking = a,
                    RetailOrderView = b,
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
    public IQueryable<RetailOrderTrackingMainView> RetailOrderTrackingMainView
    {
        get
        {
            return from a in RetailOrderTracking
                from c in RetailOrderWorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from d in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from f in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new RetailOrderTrackingMainView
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
    public IQueryable<ExternalRetailOrderTrackingView> ExternalRetailOrderTrackingView
    {
        get
        {
            return from a in ExternalRetailOrderTracking
                from b in RetailOrderWorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from c in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from d in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new ExternalRetailOrderTrackingView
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
    public IQueryable<LeaveStockOrderView> LeaveStockOrderView
    {
        get
        {
            var query =
                from a in LeaveStockOrder
                select new LeaveStockOrderView
                {
                    LeaveStockOrder = a,
                    LeaveStockOrderItemViews = LeaveStockOrderItemView
                        .Where(x => x.LeaveStockOrderItem.LeaveStockOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog.Where(x =>
                            x.EntityType == nameof(LeaveStockOrder) && x.EntityId == a.Id
                        )
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from LeaveStockOrderItem in LeaveStockOrderItem.Where(x =>
                            x.LeaveStockOrderId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == LeaveStockOrderItem.SpuId).DefaultIfEmpty()
                        from Warehouse in Warehouse.Where(x => x.Id == LeaveStockOrderItem.WarehouseId)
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
    public IQueryable<LeaveStockOrderItemView> LeaveStockOrderItemView
    {
        get
        {
            var query =
                from a in LeaveStockOrderItem
                from b in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new LeaveStockOrderItemView
                {
                    LeaveStockOrderItem = a,
                    SkuView = b,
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
    public IQueryable<EnterStockOrderView> EnterStockOrderView
    {
        get
        {
            var query =
                from a in EnterStockOrder
                select new EnterStockOrderView
                {
                    EnterStockOrder = a,
                    EnterStockOrderItemViews = EnterStockOrderItemView
                        .Where(x => x.EnterStockOrderItem.EnterStockOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog.Where(x =>
                            x.EntityType == nameof(EnterStockOrder) && x.EntityId == a.Id
                        )
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from EnterStockOrderItem in EnterStockOrderItem.Where(x =>
                            x.EnterStockOrderId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == EnterStockOrderItem.SpuId)
                        from Warehouse in Warehouse.Where(x => x.Id == EnterStockOrderItem.WarehouseId)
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
    public IQueryable<EnterStockOrderItemView> EnterStockOrderItemView
    {
        get
        {
            var query =
                from a in EnterStockOrderItem
                from b in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new EnterStockOrderItemView()
                {
                    EnterStockOrderItem = a,
                    SkuView = b,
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
    public IQueryable<InventoryOrderView> InventoryOrderView
    {
        get
        {
            var query =
                from a in InventoryOrder
                select new InventoryOrderView
                {
                    InventoryOrder = a,
                    InventoryOrderItemViews = InventoryOrderItemView
                        .Where(x => x.InventoryOrderItem.InventoryOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog.Where(x =>
                            x.EntityType == nameof(InventoryOrder) && x.EntityId == a.Id
                        )
                        .ToList(),
                    SkuItems = string.Join(
                        " , ",
                        from InventoryOrderItem in InventoryOrderItem.Where(x =>
                            x.InventoryOrderId == a.Id
                        )
                        from Spu in Spu.Where(x => x.Id == InventoryOrderItem.SpuId)
                        from Warehouse in Warehouse.Where(x => x.Id == InventoryOrderItem.WarehouseId)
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
    public IQueryable<InventoryOrderItemView> InventoryOrderItemView
    {
        get
        {
            var query =
                from a in InventoryOrderItem
                from b in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new InventoryOrderItemView()
                {
                    InventoryOrderItem = a,
                    SkuView = b,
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
    public IQueryable<PurchaseOrderView> PurchaseOrderView
    {
        get
        {
            var query =
                from a in PurchaseOrder
                from b in Position.Where(x => x.Id == a.PositionId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from d in Supplier.Where(x => x.Id == a.SupplierId).DefaultIfEmpty()
                select new PurchaseOrderView
                {
                    PurchaseOrder = a,
                    Position = b,
                    Company = c,
                    Supplier = d,
                    PurchaseOrderItemViews = PurchaseOrderItemView
                        .Where(x => x.PurchaseOrderItem.PurchaseOrderId == a.Id)
                        .ToList(),
                    AuditLogs = AuditLog.Where(x =>
                            x.EntityType == nameof(PurchaseOrder) && x.EntityId == a.Id
                        )
                        .ToList(),
                    PositionCode =
                        a.ProductType == ProductTypeEnum.EndProduct.ToString() ? b.EndProductCode
                        : a.ProductType == ProductTypeEnum.SemiProduct.ToString() ? b.SemiProductCode
                        : null,
                    CurrentSeq =
                        PurchaseOrder.Where(x =>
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
                        from PurchaseOrderItem in PurchaseOrderItem.Where(x => x.PurchaseOrderId == a.Id)
                        from Spu in Spu.Where(x => x.Id == PurchaseOrderItem.SpuId)
                        from Warehouse in Warehouse.Where(x => x.Id == PurchaseOrderItem.WarehouseId)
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

    #region 采购单项视图
    /// <summary>
    /// 采购单项视图
    /// </summary>
    public IQueryable<PurchaseOrderItemView> PurchaseOrderItemView
    {
        get
        {
            var query =
                from a in PurchaseOrderItem
                from b in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                select new PurchaseOrderItemView
                {
                    PurchaseOrderItem = a,
                    SkuView = b,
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
    public IQueryable<PurchaseRequisitionOrderView> PurchaseRequisitionOrderView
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
                select new PurchaseRequisitionOrderView
                {
                    PurchaseRequisitionOrder = a,
                    Department = b,
                    Company = c,
                    Work = d,
                    PurchaseRequisitionOrderItemViews = PurchaseRequisitionOrderItemView
                        .Where(x => x.PurchaseRequisitionOrderItem.PurchaseRequisitionOrderId == a.Id)
                        .ToList(),
                    CurrentSeq =
                        PurchaseRequisitionOrder.Where(x =>
                                x.DepartmentId == a.DepartmentId
                                && x.CreationTime.Year == a.CreationTime.Year
                                && x.CreationTime.Month == a.CreationTime.Month
                                && string.Compare(a.Number, x.Number) > 0
                                && x.Status != PurchaseRequisitionOrderStatusEnum.Canceled.ToString()
                            )
                            .Count() + 1,
                    PendingLeaveStockQty = LeaveStockBatch.Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType == BusinessOrderTypeEnum.PurchaseRequisitionOrder.ToString()
                            && x.RelationId == a.Id
                        )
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
    public IQueryable<PurchaseRequisitionOrderItemView> PurchaseRequisitionOrderItemView
    {
        get
        {
            var query =
                from a in PurchaseRequisitionOrderItem
                from b in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                select new PurchaseRequisitionOrderItemView
                {
                    PurchaseRequisitionOrderItem = a,
                    SkuView = b,
                    PendingLeaveStockQty = LeaveStockBatch.Where(x =>
                            x.Status == LeaveStockBatchStatusEnum.Pending.ToString()
                            && x.RelationType == BusinessOrderTypeEnum.PurchaseRequisitionOrder.ToString()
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
    public IQueryable<LeaveWarehouseOrderView> LeaveWarehouseOrderView
    {
        get
        {
            return from a in LeaveWarehouseOrder
                from b in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.SendCompanyId).DefaultIfEmpty()
                from d in Company.Where(x => x.Id == a.DeliveryCompanyId).DefaultIfEmpty()
                from e in Currency.Where(x => x.Id == b.CurrencyId).DefaultIfEmpty()
                select new LeaveWarehouseOrderView
                {
                    LeaveWarehouseOrder = a,
                    Company = b,
                    SendCompany = c,
                    DeliveryCompany = d,
                    Currency = e,
                    LeaveWarehouseOrderItemViews = LeaveWarehouseOrderItemView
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
    public IQueryable<LeaveWarehouseOrderItemView> LeaveWarehouseOrderItemView
    {
        get
        {
            return from a in LeaveWarehouseOrderItem
                from b in LeaveStockBatch.Where(x => x.Id == a.LeaveStockBatchId).DefaultIfEmpty()
                from c in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from d in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from e in Company.Where(x => x.Id == b.CompanyId).DefaultIfEmpty()
                from f in Currency.Where(x => x.Id == e.CurrencyId).DefaultIfEmpty()
                select new LeaveWarehouseOrderItemView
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
    public IQueryable<LeaveWarehouseOrderItemQueryView> LeaveWarehouseOrderItemQueryView
    {
        get
        {
            return from a in LeaveWarehouseOrderItem
                from b in LeaveStockBatch.Where(x => x.Id == a.LeaveStockBatchId).DefaultIfEmpty()
                from c in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from d in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from e in LeaveWarehouseOrder.Where(x => x.Id == a.LeaveWarehouseOrderId).DefaultIfEmpty()
                from f in Company.Where(x => x.Id == e.CompanyId).DefaultIfEmpty()
                from g in Company.Where(x => x.Id == e.SendCompanyId).DefaultIfEmpty()
                from h in Company.Where(x => x.Id == e.DeliveryCompanyId).DefaultIfEmpty()
                from i in Currency.Where(x => x.Id == f.CurrencyId).DefaultIfEmpty()
                select new LeaveWarehouseOrderItemQueryView
                {
                    LeaveWarehouseOrderItem = a,
                    LeaveStockBatch = b,
                    SalesSpu = c,
                    Spu = d,
                    LeaveWarehouseOrder = e,
                    Company = f,
                    SendCompany = g,
                    DeliveryCompany = h,
                    Currency = i,
                };
        }
    }
    #endregion

    #region 外部出库单视图
    /// <summary>
    /// 外部出库单视图
    /// </summary>
    public IQueryable<ExternalLeaveStockOrderView> ExternalLeaveStockOrderView
    {
        get
        {
            var query =
                from a in ExternalLeaveStockOrder
                from b in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                from d in SalesSpu.Where(x => x.Id == a.SalesSpuId).DefaultIfEmpty()
                from e in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from f in Supplier.Where(x => x.Id == e.SupplierId).DefaultIfEmpty()
                select new ExternalLeaveStockOrderView
                {
                    Id = a.Id,
                    Number = a.Number,
                    ProductType = a.ProductType,
                    StoreId = a.StoreId,
                    StoreCode = b == null ? null : b.Code,
                    StoreName = b == null ? null : b.Name,
                    CompanyId = a.CompanyId,
                    CompanyCode = c == null ? null : c.Code,
                    CompanyName = c == null ? null : c.Name,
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
    public IQueryable<ExternalLeaveStockOrderTrackingView> ExternalLeaveStockOrderTrackingView
    {
        get
        {
            return from a in ExternalLeaveStockOrderTracking
                from b in WorkStep.Where(x => x.Id == a.WorkStepId).DefaultIfEmpty()
                from c in Employee.Where(x => x.Id == a.EmployeeId).DefaultIfEmpty()
                from d in Department.Where(x => x.Id == a.OutDepartmentId).DefaultIfEmpty()
                from e in Department.Where(x => x.Id == a.InDepartmentId).DefaultIfEmpty()
                select new ExternalLeaveStockOrderTrackingView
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
    public IQueryable<StockActionLogView> StockActionLogView
    {
        get
        {
            var query1 =
                from a in LeaveStockOrder.Where(x =>
                    x.Status == LeaveStockOrderStatusEnum.Finished.ToString()
                )
                from b in a.LeaveStockOrderItems.DefaultIfEmpty()
                from c in b
                    .LeaveStockOrderRelations.Where(x =>
                        x.RelationType == BusinessOrderTypeEnum.LeaveStockBatch.ToString()
                    )
                    .DefaultIfEmpty()
                from d in LeaveStockBatch.Where(x => x.Id == c.RelationId).DefaultIfEmpty()
                select new
                {
                    a.ProductType,
                    StockActionOrderType = BusinessOrderTypeEnum.LeaveStockOrder.ToString(),
                    StockActionOrderId = a.Id,
                    StockActionOrderNumber = a.Number,
                    d.RelationType,
                    a.BusinessType,
                    d.StoreId,
                    CompanyId = (long?)d.CompanyId,
                    b.SpuId,
                    b.SkuId,
                    b.WarehouseId,
                    Qty = c != null ? c.Qty : b.Qty,
                    a.Remark,
                    a.FinisherId,
                    a.Finisher,
                    a.FinishedTime,
                    DegreesType = Convert.ToInt32(JsonFunctions.JsonValue(EF.Property<string>(b, nameof(b.SpecAttributes)), "$.Sph")) > 0
                        ? DegreesTypeText.ZhengSan
                        : DegreesTypeText.FuSan,
                };
            var query2 =
                from a in EnterStockOrder.Where(x =>
                    x.Status == EnterStockOrderStatusEnum.Finished.ToString()
                )
                from b in a.EnterStockOrderItems.DefaultIfEmpty()
                select new
                {
                    a.ProductType,
                    StockActionOrderType = BusinessOrderTypeEnum.EnterStockOrder.ToString(),
                    StockActionOrderId = a.Id,
                    StockActionOrderNumber = a.Number,
                    RelationType = (string?)null,
                    a.BusinessType,
                    StoreId = (long?)null,
                    CompanyId = (long?)null,
                    b.SpuId,
                    b.SkuId,
                    b.WarehouseId,
                    b.Qty,
                    a.Remark,
                    a.FinisherId,
                    a.Finisher,
                    a.FinishedTime,
                    DegreesType = Convert.ToInt32(JsonFunctions.JsonValue(EF.Property<string>(b, nameof(b.SpecAttributes)), "$.Sph")) > 0
                        ? DegreesTypeText.ZhengSan
                        : DegreesTypeText.FuSan,
                };

            var query =
                from a in query1.Concat(query2)
                from b in SkuView.Where(x => x.Sku.Id == a.SkuId).DefaultIfEmpty()
                from c in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                from d in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from e in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new StockActionLogView
                {
                    ProductType = a.ProductType,
                    StockActionOrderType = a.StockActionOrderType,
                    StockActionOrderId = a.StockActionOrderId,
                    StockActionOrderNumber = a.StockActionOrderNumber,
                    RelationType = a.RelationType,
                    BusinessType = a.BusinessType,
                    StoreId = a.StoreId,
                    CompanyId = a.CompanyId,
                    SpuId = a.SpuId,
                    SkuId = a.SkuId,
                    WarehouseId = a.WarehouseId,
                    Qty = a.Qty,
                    Remark = a.Remark,
                    FinishedBy = a.FinisherId,
                    FinishedByName = a.Finisher,
                    FinishedOn = a.FinishedTime,
                    DegreesType = a.DegreesType,
                    SkuView = b,
                    Warehouse = c,
                    Store = d,
                    Company = e,
                };
            return query;
        }
    }
    #endregion

    #region 产品出入库记录视图
    /// <summary>
    /// 产品出入库记录项视图
    /// </summary>
    public IQueryable<SpuStockActionLogView> SpuStockActionLogView
    {
        get
        {
            var query1 =
                from a in LeaveStockOrder.Where(x =>
                    x.Status == LeaveStockOrderStatusEnum.Finished.ToString() && x.Qty != 0
                )
                from b in a.LeaveStockOrderItems.Where(x => x.Qty != 0).DefaultIfEmpty()
                from c in b
                    .LeaveStockOrderRelations.Where(x =>
                        x.RelationType == BusinessOrderTypeEnum.LeaveStockBatch.ToString()
                    )
                    .DefaultIfEmpty()
                from d in LeaveStockBatch.Where(x => x.Id == c.RelationId).DefaultIfEmpty()
                group new { b, c } by new
                {
                    a.ProductType,
                    a.Id,
                    a.Number,
                    d.RelationType,
                    a.BusinessType,
                    d.StoreId,
                    d.CompanyId,
                    b.SpuId,
                    b.WarehouseId,
                    a.Remark,
                    a.FinisherId,
                    a.Finisher,
                    a.FinishedTime,
                } into g
                select new
                {
                    g.Key.ProductType,
                    StockActionOrderType = BusinessOrderTypeEnum.LeaveStockOrder.ToString(),
                    StockActionOrderId = g.Key.Id,
                    StockActionOrderNumber = g.Key.Number,
                    g.Key.RelationType,
                    g.Key.BusinessType,
                    g.Key.StoreId,
                    CompanyId = (long?)g.Key.CompanyId,
                    g.Key.SpuId,
                    g.Key.WarehouseId,
                    Qty = g.Sum(sum => sum.c != null ? sum.c.Qty : sum.b.Qty),
                    g.Key.Remark,
                    g.Key.FinisherId,
                    g.Key.Finisher,
                    g.Key.FinishedTime,
                };

            var query2 =
                from a in EnterStockOrder.Where(x =>
                    x.Status == EnterStockOrderStatusEnum.Finished.ToString() && x.Qty != 0
                )
                from b in a.EnterStockOrderItems.Where(x => x.Qty != 0).DefaultIfEmpty()
                group new { b } by new
                {
                    a.ProductType,
                    a.Id,
                    a.Number,
                    a.BusinessType,
                    b.SpuId,
                    b.WarehouseId,
                    a.Remark,
                    a.FinisherId,
                    a.Finisher,
                    a.FinishedTime,
                } into g
                select new
                {
                    g.Key.ProductType,
                    StockActionOrderType = BusinessOrderTypeEnum.EnterStockOrder.ToString(),
                    StockActionOrderId = g.Key.Id,
                    StockActionOrderNumber = g.Key.Number,
                    RelationType = (string?)null,
                    g.Key.BusinessType,
                    StoreId = (long?)null,
                    CompanyId = (long?)null,
                    g.Key.SpuId,
                    g.Key.WarehouseId,
                    Qty = g.Sum(sum => sum.b.Qty),
                    g.Key.Remark,
                    g.Key.FinisherId,
                    g.Key.Finisher,
                    g.Key.FinishedTime,
                };

            //var query1 =
            //    from a in LeaveStockOrder.Where(x =>
            //        x.Status == LeaveStockOrderStatusEnum.Finished.ToString()
            //        && x.BusinessType != LeaveStockBusinessTypeEnum.UnCheckLeaveStock.ToString()
            //        && x.Qty != 0
            //    )
            //    from b in (
            //        from LeaveStockOrderItem in a
            //            .LeaveStockOrderItems.Where(x => x.Qty != 0)
            //            .DefaultIfEmpty()
            //        from LeaveStockOrderRelation in LeaveStockOrderRelation
            //            .Where(x =>
            //                x.RelationType == BusinessOrderTypeEnum.LeaveStockBatch.ToString()
            //                && x.LeaveStockOrderId == LeaveStockOrderItem.LeaveStockOrderId
            //                && x.LeaveStockOrderItemId == LeaveStockOrderItem.Id
            //            )
            //            .DefaultIfEmpty()
            //        from LeaveStockBatch in LeaveStockBatch
            //            .Where(x => x.Id == LeaveStockOrderRelation.RelationId)
            //            .DefaultIfEmpty()
            //        group new { LeaveStockOrderItem, LeaveStockOrderRelation } by new
            //        {
            //            LeaveStockBatch.StoreId,
            //            LeaveStockBatch.CompanyId,
            //            LeaveStockOrderItem.SpuId,
            //            LeaveStockOrderItem.WarehouseId,
            //        } into g
            //        select new
            //        {
            //            g.Key.StoreId,
            //            g.Key.CompanyId,
            //            g.Key.SpuId,
            //            g.Key.WarehouseId,
            //            Qty = g.Sum(sum =>
            //                sum.LeaveStockOrderRelation != null
            //                    ? sum.LeaveStockOrderRelation.Qty
            //                    : sum.LeaveStockOrderItem.Qty
            //            ),
            //        }
            //    ).DefaultIfEmpty()
            //    select new
            //    {
            //        a.ProductType,
            //        StockActionOrderType = BusinessOrderTypeEnum.LeaveStockOrder.ToString(),
            //        StockActionOrderId = a.Id,
            //        StockActionOrderNumber = a.Number,
            //        a.BusinessType,
            //        b.StoreId,
            //        CompanyId = (long?)b.CompanyId,
            //        b.SpuId,
            //        b.WarehouseId,
            //        b.Qty,
            //        a.Remark,
            //        a.FinisherId,
            //        a.Finisher,
            //        a.FinishedTime,
            //    };
            //var query2 =
            //    from a in EnterStockOrder.Where(x =>
            //        x.Status == EnterStockOrderStatusEnum.Finished.ToString()
            //        && x.BusinessType != EnterStockBusinessTypeEnum.UnCheckEnterStock.ToString()
            //        && x.Qty != 0
            //    )
            //    from b in a
            //        .EnterStockOrderItems.Where(x => x.Qty != 0)
            //        .GroupBy(g => new { g.SpuId, g.WarehouseId })
            //        .Select(s => new
            //        {
            //            s.Key.SpuId,
            //            s.Key.WarehouseId,
            //            Qty = s.Sum(sum => sum.Qty),
            //        })
            //        .DefaultIfEmpty()
            //    select new
            //    {
            //        a.ProductType,
            //        StockActionOrderType = BusinessOrderTypeEnum.EnterStockOrder.ToString(),
            //        StockActionOrderId = a.Id,
            //        StockActionOrderNumber = a.Number,
            //        a.BusinessType,
            //        StoreId = (long?)null,
            //        CompanyId = (long?)null,
            //        b.SpuId,
            //        b.WarehouseId,
            //        b.Qty,
            //        a.Remark,
            //        a.FinisherId,
            //        a.Finisher,
            //        a.FinishedTime,
            //    };
            var query =
                from a in query1.Concat(query2)
                from b in Spu.Where(x => x.Id == a.SpuId).DefaultIfEmpty()
                from c in Supplier.Where(x => x.Id == b.SupplierId).DefaultIfEmpty()
                from d in Warehouse.Where(x => x.Id == a.WarehouseId).DefaultIfEmpty()
                from e in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from f in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
                select new SpuStockActionLogView
                {
                    ProductType = a.ProductType,
                    StockActionOrderType = a.StockActionOrderType,
                    StockActionOrderId = a.StockActionOrderId,
                    StockActionOrderNumber = a.StockActionOrderNumber,
                    RelationType = a.RelationType,
                    BusinessType = a.BusinessType,
                    StoreId = a.StoreId,
                    CompanyId = a.CompanyId,
                    SpuId = a.SpuId,
                    WarehouseId = a.WarehouseId,
                    Qty = a.Qty,
                    Remark = a.Remark,
                    FinishedBy = a.FinisherId,
                    FinishedByName = a.Finisher,
                    FinishedOn = a.FinishedTime,
                    Store = e,
                    Company = f,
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
    public IQueryable<TripleInvoiceView> TripleInvoiceView
    {
        get
        {
            var query =
                from a in TripleInvoice
                from b in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                from c in Company.Where(x => x.Id == a.CompanyId).DefaultIfEmpty()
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
                select new TripleInvoiceView
                {
                    TripleInvoice = a,
                    Store = b,
                    Company = c,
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
    public IQueryable<PackingSlipView> PackingSlipView
    {
        get
        {
            return from a in PackingSlip
                from b in Store.Where(x => x.Id == a.StoreId).DefaultIfEmpty()
                select new PackingSlipView { PackingSlip = a, Store = b };
        }
    }
    #endregion

    #region 订单事件视图
    /// <summary>
    /// 订单事件视图
    /// </summary>
    public IQueryable<OrderEventView> OrderEventView
    {
        get
        {
            var query =
                from a in OrderEvent
                select new OrderEventView
                {
                    OrderEvent = a,
                    Departments = DepartmentView.Where(x => a.OrderEventDepartments.Select(s => s.DepartmentId).Contains(x.Department.Id))
                        .ToList(),
                    OrderEventItemViews = OrderEventItemView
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
    public IQueryable<OrderEventItemView> OrderEventItemView
    {
        get
        {
            var query =
                from a in OrderEventItem
                select new OrderEventItemView
                {
                    OrderEventItem = a,
                    Companies = CompanyView.Where(x => a.OrderEventItemCompanys.Select(s => s.CompanyId).Contains(x.Company.Id))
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
    public IQueryable<CommandLogView> CommandLogView
    {
        get
        {
            var query =
                from a in CommandLog
                from b in OperationLog.Where(x => x.TraceId == a.TraceId).DefaultIfEmpty()
                select new CommandLogView { CommandLog = a, OperationLog = b };
            return query;
        }
    }
    #endregion

    #region 错误事件视图
    /// <summary>
    /// 错误事件视图
    /// </summary>
    public IQueryable<ErrorEventView> ErrorEventView
    {
        get
        {
            return from a in Set<ErrorEvent>()
                select new ErrorEventView
                {
                    ErrorEvent = a,
                    Departments = Department.Where(x => a.ErrorEvent_Departments.Select(s => s.DepartmentId).Contains(x.Id))
                        .ToList(),
                };
        }
    }
    #endregion

    #region 快递单项视图
    /// <summary>
    /// 快递单项视图
    /// </summary>
    public IQueryable<ExpressOrderItemView> ExpressOrderItemView
    {
        get
        {
            return from a in ExpressOrder
                from b in a.ExpressOrderItems.DefaultIfEmpty()
                select new ExpressOrderItemView { ExpressOrderItem = b, ExpressOrder = a };
        }
    }
    #endregion

    #region 通知事件视图
    /// <summary>
    /// 通知事件视图
    /// </summary>
    public IQueryable<NotificationEventView> NotificationEventView
    {
        get
        {
            return from a in Set<NotificationEvent>()
                select new NotificationEventView
                {
                    NotificationEvent = a,
                    Departments = Department.Where(x =>
                            a.NotificationEvent_Departments.Select(s => s.DepartmentId).Contains(x.Id)
                        )
                        .ToList(),
                };
        }
    }
    #endregion
}
