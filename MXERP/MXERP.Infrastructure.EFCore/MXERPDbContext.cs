using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MXERP.Domain.Apps;
using MXERP.Domain.Attachments;
using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.Attributes;
using MXERP.Domain.AuditLogs;
using MXERP.Domain.Brands;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.CommandLogs;
using MXERP.Domain.Companies;
using MXERP.Domain.Currencies;
using MXERP.Domain.CustomerInvoiceTitleNumbers;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Departments;
using MXERP.Domain.Diameters;
using MXERP.Domain.Dictionaries;
using MXERP.Domain.Emails;
using MXERP.Domain.Employees;
using MXERP.Domain.EndProductCodeConfigs;
using MXERP.Domain.EnterStockOrders;
using MXERP.Domain.ExpressOrders;
using MXERP.Domain.ExternalLeaveStockOrders;
using MXERP.Domain.ExternalOrderLogs;
using MXERP.Domain.ExternalRetailOrderTrackings;
using MXERP.Domain.InventoryOrders;
using MXERP.Domain.Jobs;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveStockOrders;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.LeaveWarehouseOrders;
using MXERP.Domain.OperationLogs;
using MXERP.Domain.OrderEvents;
using MXERP.Domain.PackingSlips;
using MXERP.Domain.Positions;
using MXERP.Domain.Posts;
using MXERP.Domain.Privileges;
using MXERP.Domain.Processes;
using MXERP.Domain.PurchaseBatches;
using MXERP.Domain.PurchaseOrders;
using MXERP.Domain.PurchasePlans;
using MXERP.Domain.PurchaseRequisitionOrders;
using MXERP.Domain.Ranks;
using MXERP.Domain.RetailOrders;
using MXERP.Domain.RetailOrderWorkSteps;
using MXERP.Domain.Roles;
using MXERP.Domain.Routings;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpuOtherAssignItems;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.SerialNumbers;
using MXERP.Domain.SemiProductRequisitions;
using MXERP.Domain.SignInLogs;
using MXERP.Domain.Skus;
using MXERP.Domain.SpuBrands;
using MXERP.Domain.SpuCompanies;
using MXERP.Domain.Spus;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Domain.Stocks;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.SystemLogs;
using MXERP.Domain.TaxRates;
using MXERP.Domain.TripleInvoices;
using MXERP.Domain.Units;
using MXERP.Domain.Users;
using MXERP.Domain.Warehouses;
using MXERP.Domain.Works;
using MXERP.Domain.WorkSteps;
using MXERP.Infrastructure.EFCore.Configurations;
using Snow.EntityFrameworkCore;
using AttributeEntity = MXERP.Domain.Attributes.Attribute;

namespace MXERP.Infrastructure.EFCore;

/// <summary>
/// MXERP 业务库上下文: 每个聚合根一个 DbSet, 仓储随之自动可用。
/// <para>表名/列类型/索引等细项走 Fluent 配置(见 Configurations/), 不写数据注解;
/// 审计字段与软删除过滤由 SnowDbContext 统一处理, 这里不重复。</para>
/// </summary>
[ConnectionStringName("Default")]
public class MXERPDbContext : SnowDbContext
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="options">EF Core 选项</param>
    public MXERPDbContext(DbContextOptions<MXERPDbContext> options)
        : base(options) { }

    /// <summary>
    /// 供只读上下文派生使用。
    /// </summary>
    /// <param name="options">EF Core 选项</param>
    protected MXERPDbContext(DbContextOptions options)
        : base(options) { }

    /// <summary>
    /// 品牌
    /// </summary>
    public DbSet<Brand> Brand => Set<Brand>();

    /// <summary>
    /// 货币
    /// </summary>
    public DbSet<Currency> Currency => Set<Currency>();

    /// <summary>
    /// 单位
    /// </summary>
    public DbSet<Unit> Unit => Set<Unit>();

    /// <summary>
    /// 税率
    /// </summary>
    public DbSet<TaxRate> TaxRate => Set<TaxRate>();

    /// <summary>
    /// 角色
    /// </summary>
    public DbSet<Role> Role => Set<Role>();

    /// <summary>
    /// 职位
    /// </summary>
    public DbSet<Position> Position => Set<Position>();

    /// <summary>
    /// 直径
    /// </summary>
    public DbSet<Diameter> Diameter => Set<Diameter>();

    /// <summary>
    /// 任务
    /// </summary>
    public DbSet<Job> Job => Set<Job>();

    /// <summary>
    /// 仓库
    /// </summary>
    public DbSet<Warehouse> Warehouse => Set<Warehouse>();

    /// <summary>
    /// 供应商
    /// </summary>
    public DbSet<Supplier> Supplier => Set<Supplier>();

    /// <summary>
    /// 部门
    /// </summary>
    public DbSet<Department> Department => Set<Department>();

    /// <summary>
    /// 工序
    /// </summary>
    public DbSet<WorkStep> WorkStep => Set<WorkStep>();

    /// <summary>
    /// 职级
    /// </summary>
    public DbSet<Rank> Rank => Set<Rank>();

    /// <summary>
    /// 审计日志
    /// </summary>
    public DbSet<AuditLog> AuditLog => Set<AuditLog>();

    /// <summary>
    /// 命令日志
    /// </summary>
    public DbSet<CommandLog> CommandLog => Set<CommandLog>();

    /// <summary>
    /// 操作日志
    /// </summary>
    public DbSet<OperationLog> OperationLog => Set<OperationLog>();

    /// <summary>
    /// 系统日志
    /// </summary>
    public DbSet<SystemLog> SystemLog => Set<SystemLog>();

    /// <summary>
    /// 登录日志
    /// </summary>
    public DbSet<SignInLog> SignInLog => Set<SignInLog>();

    /// <summary>
    /// 附件
    /// </summary>
    public DbSet<Attachment> Attachment => Set<Attachment>();

    /// <summary>
    /// 邮件
    /// </summary>
    public DbSet<Email> Email => Set<Email>();

    /// <summary>
    /// 邮件附件
    /// </summary>
    public DbSet<EmailAttachment> EmailAttachment => Set<EmailAttachment>();

    /// <summary>
    /// 字典
    /// </summary>
    public DbSet<Dictionary> Dictionary => Set<Dictionary>();

    /// <summary>
    /// 字典项
    /// </summary>
    public DbSet<DictionaryItem> DictionaryItem => Set<DictionaryItem>();

    /// <summary>
    /// 员工
    /// </summary>
    public DbSet<Employee> Employee => Set<Employee>();

    /// <summary>
    /// 权限
    /// </summary>
    public DbSet<Privilege> Privilege => Set<Privilege>();

    /// <summary>
    /// 应用
    /// </summary>
    public DbSet<App> App => Set<App>();

    /// <summary>
    /// 公司
    /// </summary>
    public DbSet<Company> Company => Set<Company>();

    /// <summary>
    /// 公司联系人
    /// </summary>
    public DbSet<CompanyContact> CompanyContact => Set<CompanyContact>();

    /// <summary>
    /// 门店
    /// </summary>
    public DbSet<Store> Store => Set<Store>();

    /// <summary>
    /// 门店联系人
    /// </summary>
    public DbSet<StoreContact> StoreContact => Set<StoreContact>();

    /// <summary>
    /// 岗位
    /// </summary>
    public DbSet<Post> Post => Set<Post>();

    /// <summary>
    /// 岗位角色
    /// </summary>
    public DbSet<PostRole> PostRole => Set<PostRole>();

    /// <summary>
    /// 用户
    /// </summary>
    public DbSet<User> User => Set<User>();

    /// <summary>
    /// 用户岗位
    /// </summary>
    public DbSet<UserPost> UserPost => Set<UserPost>();

    /// <summary>
    /// 用户角色
    /// </summary>
    public DbSet<UserRole> UserRole => Set<UserRole>();

    /// <summary>
    /// 属性
    /// </summary>
    public DbSet<AttributeEntity> Attribute => Set<AttributeEntity>();

    /// <summary>
    /// 属性项
    /// </summary>
    public DbSet<AttributeItem> AttributeItem => Set<AttributeItem>();

    /// <summary>
    /// 属性校验规则
    /// </summary>
    public DbSet<AttributeValidateRule> AttributeValidateRule => Set<AttributeValidateRule>();

    /// <summary>
    /// 产品
    /// </summary>
    public DbSet<Spu> Spu => Set<Spu>();

    /// <summary>
    /// SKU
    /// </summary>
    public DbSet<Sku> Sku => Set<Sku>();

    /// <summary>
    /// 销售产品
    /// </summary>
    public DbSet<SalesSpu> SalesSpu => Set<SalesSpu>();

    /// <summary>
    /// 销售产品分配项
    /// </summary>
    public DbSet<SalesSpuAssignItem> SalesSpuAssignItem => Set<SalesSpuAssignItem>();

    /// <summary>
    /// 销售产品工序
    /// </summary>
    public DbSet<SalesSpuWorkStep> SalesSpuWorkStep => Set<SalesSpuWorkStep>();

    /// <summary>
    /// 销售产品路线
    /// </summary>
    public DbSet<SalesSpuRouting> SalesSpuRouting => Set<SalesSpuRouting>();

    /// <summary>
    /// 销售SKU
    /// </summary>
    public DbSet<SalesSku> SalesSku => Set<SalesSku>();

    /// <summary>
    /// 销售产品其他分配项
    /// </summary>
    public DbSet<SalesSpuOtherAssignItem> SalesSpuOtherAssignItem =>
        Set<SalesSpuOtherAssignItem>();

    /// <summary>
    /// 产品品牌
    /// </summary>
    public DbSet<SpuBrand> SpuBrand => Set<SpuBrand>();

    /// <summary>
    /// 产品公司关联
    /// </summary>
    public DbSet<SpuCompany> SpuCompany => Set<SpuCompany>();

    /// <summary>
    /// 工艺路线
    /// </summary>
    public DbSet<Routing> Routing => Set<Routing>();

    /// <summary>
    /// 路线工序行
    /// </summary>
    public DbSet<RoutingStep> RoutingStep => Set<RoutingStep>();

    /// <summary>
    /// 流水号
    /// </summary>
    public DbSet<SerialNumber> SerialNumber => Set<SerialNumber>();

    /// <summary>
    /// 客户票号
    /// </summary>
    public DbSet<CustomerInvoiceTitleNumber> CustomerInvoiceTitleNumber =>
        Set<CustomerInvoiceTitleNumber>();

    /// <summary>
    /// 成品代码配置
    /// </summary>
    public DbSet<EndProductCodeConfig> EndProductCodeConfig => Set<EndProductCodeConfig>();

    /// <summary>
    /// 工序
    /// </summary>
    public DbSet<Process> Process => Set<Process>();

    /// <summary>
    /// 散镜订单
    /// </summary>
    public DbSet<RetailOrder> RetailOrder => Set<RetailOrder>();

    /// <summary>
    /// 散镜订单项
    /// </summary>
    public DbSet<RetailOrderItem> RetailOrderItem => Set<RetailOrderItem>();

    /// <summary>
    /// 散镜订单跟踪
    /// </summary>
    public DbSet<RetailOrderTracking> RetailOrderTracking => Set<RetailOrderTracking>();

    /// <summary>
    /// 散镜订单工作步骤
    /// </summary>
    public DbSet<RetailOrderWorkStep> RetailOrderWorkStep => Set<RetailOrderWorkStep>();

    /// <summary>
    /// 客人镜种
    /// </summary>
    public DbSet<CustomerSpu> CustomerSpu => Set<CustomerSpu>();

    /// <summary>
    /// 三联发票
    /// </summary>
    public DbSet<TripleInvoice> TripleInvoice => Set<TripleInvoice>();

    /// <summary>
    /// 出库批次
    /// </summary>
    public DbSet<LeaveStockBatch> LeaveStockBatch => Set<LeaveStockBatch>();

    /// <summary>
    /// 出库批次项
    /// </summary>
    public DbSet<LeaveStockBatchItem> LeaveStockBatchItem => Set<LeaveStockBatchItem>();

    /// <summary>
    /// 出库批次工序
    /// </summary>
    public DbSet<LeaveStockBatchWorkStep> LeaveStockBatchWorkStep =>
        Set<LeaveStockBatchWorkStep>();

    /// <summary>
    /// 出库批次跟踪
    /// </summary>
    public DbSet<LeaveStockBatchTracking> LeaveStockBatchTracking =>
        Set<LeaveStockBatchTracking>();

    /// <summary>
    /// 出库计划
    /// </summary>
    public DbSet<LeaveStockPlan> LeaveStockPlan => Set<LeaveStockPlan>();

    /// <summary>
    /// 出库计划项
    /// </summary>
    public DbSet<LeaveStockPlanItem> LeaveStockPlanItem => Set<LeaveStockPlanItem>();

    /// <summary>
    /// 库存
    /// </summary>
    public DbSet<Stock> Stock => Set<Stock>();

    /// <summary>
    /// 快递单
    /// </summary>
    public DbSet<ExpressOrder> ExpressOrder => Set<ExpressOrder>();

    /// <summary>
    /// 快递单项
    /// </summary>
    public DbSet<ExpressOrderItem> ExpressOrderItem => Set<ExpressOrderItem>();

    /// <summary>
    /// 外部订单日志
    /// </summary>
    public DbSet<ExternalOrderLog> ExternalOrderLog => Set<ExternalOrderLog>();

    /// <summary>
    /// 外部散镜订单跟踪
    /// </summary>
    public DbSet<ExternalRetailOrderTracking> ExternalRetailOrderTracking =>
        Set<ExternalRetailOrderTracking>();

    /// <summary>
    /// 采购计划
    /// </summary>
    public DbSet<PurchasePlan> PurchasePlan => Set<PurchasePlan>();

    /// <summary>
    /// 采购计划项
    /// </summary>
    public DbSet<PurchasePlanItem> PurchasePlanItem => Set<PurchasePlanItem>();

    /// <summary>
    /// 订单事件
    /// </summary>
    public DbSet<OrderEvent> OrderEvent => Set<OrderEvent>();

    /// <summary>
    /// 订单事件绑定的组织机构
    /// </summary>
    public DbSet<OrderEventDepartment> OrderEventDepartment => Set<OrderEventDepartment>();

    /// <summary>
    /// 订单事件项
    /// </summary>
    public DbSet<OrderEventItem> OrderEventItem => Set<OrderEventItem>();

    /// <summary>
    /// 订单事件项公司
    /// </summary>
    public DbSet<OrderEventItemCompany> OrderEventItemCompany => Set<OrderEventItemCompany>();

    /// <summary>
    /// 装箱单
    /// </summary>
    public DbSet<PackingSlip> PackingSlip => Set<PackingSlip>();

    /// <summary>
    /// 外部出库单
    /// </summary>
    public DbSet<ExternalLeaveStockOrder> ExternalLeaveStockOrder =>
        Set<ExternalLeaveStockOrder>();

    /// <summary>
    /// 外部出库单跟踪
    /// </summary>
    public DbSet<ExternalLeaveStockOrderTracking> ExternalLeaveStockOrderTracking =>
        Set<ExternalLeaveStockOrderTracking>();

    /// <summary>
    /// 批量订单
    /// </summary>
    public DbSet<BulkOrder> BulkOrder => Set<BulkOrder>();

    /// <summary>
    /// 批量订单项
    /// </summary>
    public DbSet<BulkOrderItem> BulkOrderItem => Set<BulkOrderItem>();

    /// <summary>
    /// 批量订单项销售SKU行
    /// </summary>
    public DbSet<BulkOrderItemSalesSku> BulkOrderItemSalesSku => Set<BulkOrderItemSalesSku>();

    /// <summary>
    /// 采购批次
    /// </summary>
    public DbSet<PurchaseBatch> PurchaseBatch => Set<PurchaseBatch>();

    /// <summary>
    /// 采购批次项
    /// </summary>
    public DbSet<PurchaseBatchItem> PurchaseBatchItem => Set<PurchaseBatchItem>();

    /// <summary>
    /// 采购单
    /// </summary>
    public DbSet<PurchaseOrder> PurchaseOrder => Set<PurchaseOrder>();

    /// <summary>
    /// 采购单项
    /// </summary>
    public DbSet<PurchaseOrderItem> PurchaseOrderItem => Set<PurchaseOrderItem>();

    /// <summary>
    /// 采购单关联表
    /// </summary>
    public DbSet<PurchaseOrderRelation> PurchaseOrderRelation => Set<PurchaseOrderRelation>();

    /// <summary>
    /// 盘点单
    /// </summary>
    public DbSet<InventoryOrder> InventoryOrder => Set<InventoryOrder>();

    /// <summary>
    /// 盘点单项
    /// </summary>
    public DbSet<InventoryOrderItem> InventoryOrderItem => Set<InventoryOrderItem>();

    /// <summary>
    /// 申购单
    /// </summary>
    public DbSet<PurchaseRequisitionOrder> PurchaseRequisitionOrder =>
        Set<PurchaseRequisitionOrder>();

    /// <summary>
    /// 申购单项
    /// </summary>
    public DbSet<PurchaseRequisitionOrderItem> PurchaseRequisitionOrderItem =>
        Set<PurchaseRequisitionOrderItem>();

    /// <summary>
    /// 工作
    /// </summary>
    public DbSet<Work> Work => Set<Work>();

    /// <summary>
    /// 工作日志
    /// </summary>
    public DbSet<WorkLog> WorkLog => Set<WorkLog>();

    /// <summary>
    /// 出仓单
    /// </summary>
    public DbSet<LeaveWarehouseOrder> LeaveWarehouseOrder => Set<LeaveWarehouseOrder>();

    /// <summary>
    /// 出仓单项
    /// </summary>
    public DbSet<LeaveWarehouseOrderItem> LeaveWarehouseOrderItem =>
        Set<LeaveWarehouseOrderItem>();

    /// <summary>
    /// 入库单
    /// </summary>
    public DbSet<EnterStockOrder> EnterStockOrder => Set<EnterStockOrder>();

    /// <summary>
    /// 入库单项
    /// </summary>
    public DbSet<EnterStockOrderItem> EnterStockOrderItem => Set<EnterStockOrderItem>();

    /// <summary>
    /// 入库单关联
    /// </summary>
    public DbSet<EnterStockOrderRelation> EnterStockOrderRelation =>
        Set<EnterStockOrderRelation>();

    /// <summary>
    /// 出库单
    /// </summary>
    public DbSet<LeaveStockOrder> LeaveStockOrder => Set<LeaveStockOrder>();

    /// <summary>
    /// 出库单项
    /// </summary>
    public DbSet<LeaveStockOrderItem> LeaveStockOrderItem => Set<LeaveStockOrderItem>();

    /// <summary>
    /// 出库单关联
    /// </summary>
    public DbSet<LeaveStockOrderRelation> LeaveStockOrderRelation =>
        Set<LeaveStockOrderRelation>();

    /// <summary>
    /// 销售预测
    /// </summary>
    public DbSet<SalesForecast> SalesForecast => Set<SalesForecast>();

    public DbSet<SalesForecastItem> SalesForecastItem => Set<SalesForecastItem>();

    /// <summary>
    /// 半成品采购申请
    /// </summary>
    public DbSet<SemiProductRequisition> SemiProductRequisition => Set<SemiProductRequisition>();

    /// <summary>
    /// 半成品采购申请明细
    /// </summary>
    public DbSet<SemiProductRequisitionItem> SemiProductRequisitionItem => Set<SemiProductRequisitionItem>();

    /// <summary>
    /// 成品备货申请
    /// </summary>
    public DbSet<EndProductRequisition> EndProductRequisition => Set<EndProductRequisition>();

    /// <summary>
    /// 成品备货申请明细
    /// </summary>
    public DbSet<EndProductRequisitionItem> EndProductRequisitionItem => Set<EndProductRequisitionItem>();

    // 视图(SpuStockView / StockActionLogView / SpuStockActionLogView)刻意不写成 DbSet:
    // Snow 的 SnowEntityFrameworkCoreModule 会为每个 DbSet 实体自动登记 IRepository<TEntity>,
    // 而仓储约束是 where TEntity : class, IEntity; 视图没有唯一键也没有 Id 列, 不能当实体,
    // 所以只在 OnModelCreating 里通过配置注册进模型, 查询时用 Set<TView>() 取。

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 注册 JsonFunctions.JsonValue -> SQL Server JSON_VALUE。
        modelBuilder
            .HasDbFunction(() => JsonFunctions.JsonValue(default(string)!, default(string)!))
            .HasTranslation(args => new SqlFunctionExpression(
                "JSON_VALUE",
                [args[0], args[1]],
                true,
                [true, true],
                typeof(string),
                null
            ));

        // 属性字典/关键属性统一按 JSON 列映射(见 SortedDictionaryJsonExtensions/SpecAttributeVOJsonExtensions),
        // 不应作为实体或复杂类型参与约定发现。
        modelBuilder.Ignore(typeof(SortedDictionary<string, object>));
        modelBuilder.Ignore(typeof(SpecAttributeVO));
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MXERPDbContext).Assembly);

        // 实体配置已按模块拆到 MXERP.Infrastructure 的对应目录(与查询服务同址)。本项目被
        // MXERP.Infrastructure 引用, 不能反向引用它的类型, 因此按程序集名加载后再扫描一遍。
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("MXERP.Infrastructure"));

        // 审计列口径统一在此套用(与下面的枚举转换同址): 各实体的 Configurations 不重复声明
        AuditColumnsConfiguration.Apply(modelBuilder);

        // 枚举一律按字符串入库(与既有列类型保持一致), 无需逐个配置写 HasConversion。
        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (IMutableProperty property in entityType.GetProperties())
            {
                Type clrType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (clrType.IsEnum)
                {
                    Type converterType = typeof(EnumToStringConverter<>).MakeGenericType(clrType);
                    property.SetValueConverter(
                        (ValueConverter)Activator.CreateInstance(converterType)!
                    );
                }
            }
        }

        base.OnModelCreating(modelBuilder);
    }
}
