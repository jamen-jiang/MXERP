namespace MXERP.Common.Consts;

/// <summary>
/// 实体名常量: 与 Java 侧 <c>EntityConst</c> 一一对应
/// <para>值必须与 Java 完全一致(数据库/缓存/分布式锁的键都靠它), 只有成员名从 SCREAMING_CASE 改成 PascalCase。</para>
/// <para>主要用途是分布式锁的键前缀: <c>[DistributedLock(EntityConst.Company, "command.Id")]</c> 等价于 Java 的
/// <c>@DistributedLock(prefix = EntityConst.COMPANY, value = "#command.id")</c>。</para>
/// </summary>
public static class EntityConst
{
    /// <summary>
    /// 批量订单
    /// </summary>
    public const string BulkOrder = "BulkOrder";

    /// <summary>
    /// 批量订单项
    /// </summary>
    public const string BulkOrderItem = "BulkOrderItem";

    /// <summary>
    /// 散镜订单
    /// </summary>
    public const string RetailOrder = "RetailOrder";

    /// <summary>
    /// 出库批次
    /// </summary>
    public const string LeaveStockBatch = "LeaveStockBatch";

    /// <summary>
    /// 采购批次
    /// </summary>
    public const string PurchaseBatch = "PurchaseBatch";

    /// <summary>
    /// 出库单
    /// </summary>
    public const string LeaveStockOrder = "LeaveStockOrder";

    /// <summary>
    /// 入库单
    /// </summary>
    public const string EnterStockOrder = "EnterStockOrder";

    /// <summary>
    /// 库存
    /// </summary>
    public const string Stock = "Stock";

    /// <summary>
    /// 应用
    /// </summary>
    public const string App = "App";

    /// <summary>
    /// 附件
    /// </summary>
    public const string Attachment = "Attachment";

    /// <summary>
    /// 属性
    /// </summary>
    public const string Attribute = "Attribute";

    /// <summary>
    /// 属性项
    /// </summary>
    public const string AttributeItem = "AttributeItem";

    /// <summary>
    /// 属性校验规则
    /// </summary>
    public const string AttributeValidateRule = "AttributeValidateRule";

    /// <summary>
    /// 审计日志
    /// </summary>
    public const string AuditLog = "AuditLog";

    /// <summary>
    /// 品牌
    /// </summary>
    public const string Brand = "Brand";

    /// <summary>
    /// 批量订单分配
    /// </summary>
    public const string BulkOrderAssign = "BulkOrderAssign";

    /// <summary>
    /// 批量订单项范围
    /// </summary>
    public const string BulkOrderItemRange = "BulkOrderItemRange";

    /// <summary>
    /// 命令日志
    /// </summary>
    public const string CommandLog = "CommandLog";

    /// <summary>
    /// 公司
    /// </summary>
    public const string Company = "Company";

    /// <summary>
    /// 公司联系人
    /// </summary>
    public const string CompanyContact = "CompanyContact";

    /// <summary>
    /// 货币
    /// </summary>
    public const string Currency = "Currency";

    /// <summary>
    /// 客户
    /// </summary>
    public const string Customer = "Customer";

    /// <summary>
    /// 客户分组
    /// </summary>
    public const string CustomerGroup = "CustomerGroup";

    /// <summary>
    /// 客户地址
    /// </summary>
    public const string CustomerAddress = "CustomerAddress";

    /// <summary>
    /// 客户发票抬头号码
    /// </summary>
    public const string CustomerInvoiceTitleNumber = "CustomerInvoiceTitleNumber";

    /// <summary>
    /// 客户镜片
    /// </summary>
    public const string CustomerLens = "CustomerLens";

    /// <summary>
    /// 客户SPU
    /// </summary>
    public const string CustomerSpu = "CustomerSpu";

    /// <summary>
    /// 部门
    /// </summary>
    public const string Department = "Department";

    /// <summary>
    /// 直径
    /// </summary>
    public const string Diameter = "Diameter";

    /// <summary>
    /// 字典
    /// </summary>
    public const string Dictionary = "Dictionary";

    /// <summary>
    /// 字典项
    /// </summary>
    public const string DictionaryItem = "DictionaryItem";

    /// <summary>
    /// 邮件
    /// </summary>
    public const string Email = "Email";

    /// <summary>
    /// 邮件附件
    /// </summary>
    public const string EmailAttachment = "EmailAttachment";

    /// <summary>
    /// 员工
    /// </summary>
    public const string Employee = "Employee";

    /// <summary>
    /// 入库单项
    /// </summary>
    public const string EnterStockOrderItem = "EnterStockOrderItem";

    /// <summary>
    /// 入库单关系
    /// </summary>
    public const string EnterStockOrderRelation = "EnterStockOrderRelation";

    /// <summary>
    /// 错误事件
    /// </summary>
    public const string ErrorEvent = "ErrorEvent";

    /// <summary>
    /// 错误事件-部门
    /// </summary>
    public const string ErrorEventDepartment = "ErrorEvent_Department";

    /// <summary>
    /// 错误事件-组织
    /// </summary>
    public const string ErrorEventOrganization = "ErrorEvent_Organization";

    /// <summary>
    /// 快递订单
    /// </summary>
    public const string ExpressOrder = "ExpressOrder";

    /// <summary>
    /// 快递订单项
    /// </summary>
    public const string ExpressOrderItem = "ExpressOrderItem";

    /// <summary>
    /// 外部出库单
    /// </summary>
    public const string ExternalLeaveStockOrder = "ExternalLeaveStockOrder";

    /// <summary>
    /// 外部出库单跟踪
    /// </summary>
    public const string ExternalLeaveStockOrderTracking = "ExternalLeaveStockOrderTracking";

    /// <summary>
    /// 外部订单日志
    /// </summary>
    public const string ExternalOrderLog = "ExternalOrderLog";

    /// <summary>
    /// 外部零售订单跟踪
    /// </summary>
    public const string ExternalRetailOrderTracking = "ExternalRetailOrderTracking";

    /// <summary>
    /// FTP文件
    /// </summary>
    public const string FtpFile = "FtpFile";

    /// <summary>
    /// 国际化
    /// </summary>
    public const string I18n = "I18n";

    /// <summary>
    /// 盘点单
    /// </summary>
    public const string InventoryOrder = "InventoryOrder";

    /// <summary>
    /// 盘点单项
    /// </summary>
    public const string InventoryOrderItem = "InventoryOrderItem";

    /// <summary>
    /// 发票
    /// </summary>
    public const string Invoice = "Invoice";

    /// <summary>
    /// 发票项
    /// </summary>
    public const string InvoiceItem = "InvoiceItem";

    /// <summary>
    /// 任务
    /// </summary>
    public const string Job = "Job";

    /// <summary>
    /// 出库批次项
    /// </summary>
    public const string LeaveStockBatchItem = "LeaveStockBatchItem";

    /// <summary>
    /// 出库批次跟踪
    /// </summary>
    public const string LeaveStockBatchTracking = "LeaveStockBatchTracking";

    /// <summary>
    /// 出库批次工作步骤
    /// </summary>
    public const string LeaveStockBatchWorkStep = "LeaveStockBatchWorkStep";

    /// <summary>
    /// 出库单项
    /// </summary>
    public const string LeaveStockOrderItem = "LeaveStockOrderItem";

    /// <summary>
    /// 出库单项临时
    /// </summary>
    public const string LeaveStockOrderItemTemp = "LeaveStockOrderItemTemp";

    /// <summary>
    /// 出库单关系
    /// </summary>
    public const string LeaveStockOrderRelation = "LeaveStockOrderRelation";

    /// <summary>
    /// 出库单临时
    /// </summary>
    public const string LeaveStockOrderTemp = "LeaveStockOrderTemp";

    /// <summary>
    /// 出库计划
    /// </summary>
    public const string LeaveStockPlan = "LeaveStockPlan";

    /// <summary>
    /// 出库计划项
    /// </summary>
    public const string LeaveStockPlanItem = "LeaveStockPlanItem";

    /// <summary>
    /// 出库仓储单
    /// </summary>
    public const string LeaveWarehouseOrder = "LeaveWarehouseOrder";

    /// <summary>
    /// 出库仓储单项
    /// </summary>
    public const string LeaveWarehouseOrderItem = "LeaveWarehouseOrderItem";

    /// <summary>
    /// 出库仓储单项临时
    /// </summary>
    public const string LeaveWarehouseOrderItemTemp = "LeaveWarehouseOrderItemTemp";

    /// <summary>
    /// 出库仓储单临时
    /// </summary>
    public const string LeaveWarehouseOrderTemp = "LeaveWarehouseOrderTemp";

    /// <summary>
    /// 矩阵配置
    /// </summary>
    public const string MatrixConfig = "MatrixConfig";

    /// <summary>
    /// 矩阵维度
    /// </summary>
    public const string MatrixDimension = "MatrixDimension";

    /// <summary>
    /// 矩阵维度项
    /// </summary>
    public const string MatrixDimensionItem = "MatrixDimensionItem";

    /// <summary>
    /// 通知
    /// </summary>
    public const string Notification = "Notification";

    /// <summary>
    /// 通知事件
    /// </summary>
    public const string NotificationEvent = "NotificationEvent";

    /// <summary>
    /// 通知事件-部门
    /// </summary>
    public const string NotificationEventDepartment = "NotificationEvent_Department";

    /// <summary>
    /// 通知事件-组织
    /// </summary>
    public const string NotificationEventOrganization = "NotificationEvent_Organization";

    /// <summary>
    /// 操作日志
    /// </summary>
    public const string OperationLog = "OperationLog";

    /// <summary>
    /// 订单事件
    /// </summary>
    public const string OrderEvent = "OrderEvent";

    /// <summary>
    /// 订单事件-部门
    /// </summary>
    public const string OrderEventDepartment = "OrderEvent_Department";

    /// <summary>
    /// 订单事件项
    /// </summary>
    public const string OrderEventItem = "OrderEventItem";

    /// <summary>
    /// 订单事件项-公司
    /// </summary>
    public const string OrderEventItemCompany = "OrderEventItem_Company";

    /// <summary>
    /// 订单事件项-客户
    /// </summary>
    public const string OrderEventItemCustomer = "OrderEventItem_Customer";

    /// <summary>
    /// 组织
    /// </summary>
    public const string Organization = "Organization";

    /// <summary>
    /// 组织-角色
    /// </summary>
    public const string OrganizationRole = "Organization_Role";

    /// <summary>
    /// 装箱单
    /// </summary>
    public const string PackingSlip = "PackingSlip";

    /// <summary>
    /// 职位
    /// </summary>
    public const string Position = "Position";

    /// <summary>
    /// 岗位
    /// </summary>
    public const string Post = "Post";

    /// <summary>
    /// 岗位-角色
    /// </summary>
    public const string PostRole = "Post_Role";

    /// <summary>
    /// 权限
    /// </summary>
    public const string Privilege = "Privilege";

    /// <summary>
    /// 流程
    /// </summary>
    public const string Process = "Process";

    /// <summary>
    /// 产品
    /// </summary>
    public const string Product = "Product";

    /// <summary>
    /// 产品-客户
    /// </summary>
    public const string ProductCustomer = "Product_Customer";

    /// <summary>
    /// 采购批次项
    /// </summary>
    public const string PurchaseBatchItem = "PurchaseBatchItem";

    /// <summary>
    /// 采购订单
    /// </summary>
    public const string PurchaseOrder = "PurchaseOrder";

    /// <summary>
    /// 采购订单项
    /// </summary>
    public const string PurchaseOrderItem = "PurchaseOrderItem";

    /// <summary>
    /// 采购订单关系
    /// </summary>
    public const string PurchaseOrderRelation = "PurchaseOrderRelation";

    /// <summary>
    /// 采购计划
    /// </summary>
    public const string PurchasePlan = "PurchasePlan";

    /// <summary>
    /// 采购计划项
    /// </summary>
    public const string PurchasePlanItem = "PurchasePlanItem";

    /// <summary>
    /// 采购申请单
    /// </summary>
    public const string PurchaseRequisitionOrder = "PurchaseRequisitionOrder";

    /// <summary>
    /// 采购申请单项
    /// </summary>
    public const string PurchaseRequisitionOrderItem = "PurchaseRequisitionOrderItem";

    /// <summary>
    /// 等级
    /// </summary>
    public const string Rank = "Rank";

    /// <summary>
    /// 散镜订单-流程
    /// </summary>
    public const string RetailOrderProcess = "RetailOrder_Process";

    /// <summary>
    /// 散镜订单项
    /// </summary>
    public const string RetailOrderItem = "RetailOrderItem";

    /// <summary>
    /// 散镜订单跟踪
    /// </summary>
    public const string RetailOrderTracking = "RetailOrderTracking";

    /// <summary>
    /// 散镜订单工作步骤
    /// </summary>
    public const string RetailOrderWorkStep = "RetailOrderWorkStep";

    /// <summary>
    /// 角色
    /// </summary>
    public const string Role = "Role";

    /// <summary>
    /// 销售镜片
    /// </summary>
    public const string SalesLens = "SalesLens";

    /// <summary>
    /// 销售镜片分配项
    /// </summary>
    public const string SalesLensAssignItem = "SalesLensAssignItem";

    /// <summary>
    /// 销售SKU
    /// </summary>
    public const string SalesSku = "SalesSku";

    /// <summary>
    /// 销售SPU
    /// </summary>
    public const string SalesSpu = "SalesSpu";

    /// <summary>
    /// 销售SPU分配项
    /// </summary>
    public const string SalesSpuAssignItem = "SalesSpuAssignItem";

    /// <summary>
    /// 销售SPU其他分配项
    /// </summary>
    public const string SalesSpuOtherAssignItem = "SalesSpuOtherAssignItem";

    /// <summary>
    /// 销售SPU工作步骤
    /// </summary>
    public const string SalesSpuWorkStep = "SalesSpuWorkStep";

    /// <summary>
    /// 序列号
    /// </summary>
    public const string SerialNumber = "SerialNumber";

    /// <summary>
    /// 签到日志
    /// </summary>
    public const string SignInLog = "SignInLog";

    /// <summary>
    /// SKU
    /// </summary>
    public const string Sku = "Sku";

    /// <summary>
    /// SKU库存
    /// </summary>
    public const string SkuStock = "SkuStock";

    /// <summary>
    /// SMD客户
    /// </summary>
    public const string SmdCustomer = "SMDCustomer";

    /// <summary>
    /// SPU
    /// </summary>
    public const string Spu = "Spu";

    /// <summary>
    /// SPU-公司
    /// </summary>
    public const string SpuCompany = "Spu_Company";

    /// <summary>
    /// SPU品牌
    /// </summary>
    public const string SpuBrand = "SpuBrand";

    /// <summary>
    /// 门店
    /// </summary>
    public const string Store = "Store";

    /// <summary>
    /// 门店联系人
    /// </summary>
    public const string StoreContact = "StoreContact";

    /// <summary>
    /// 供应商
    /// </summary>
    public const string Supplier = "Supplier";

    /// <summary>
    /// 系统日志
    /// </summary>
    public const string SystemLog = "SystemLog";

    /// <summary>
    /// 税率
    /// </summary>
    public const string TaxRate = "TaxRate";

    /// <summary>
    /// 租户
    /// </summary>
    public const string Tenant = "Tenant";

    /// <summary>
    /// 三联发票
    /// </summary>
    public const string TripleInvoice = "TripleInvoice";

    /// <summary>
    /// 三联发票临时
    /// </summary>
    public const string TripleInvoiceTemp = "TripleInvoiceTemp";

    /// <summary>
    /// 单位
    /// </summary>
    public const string Unit = "Unit";

    /// <summary>
    /// 用户
    /// </summary>
    public const string User = "User";

    /// <summary>
    /// 用户-组织
    /// </summary>
    public const string UserOrganization = "User_Organization";

    /// <summary>
    /// 用户-岗位
    /// </summary>
    public const string UserPost = "User_Post";

    /// <summary>
    /// 用户-角色
    /// </summary>
    public const string UserRole = "User_Role";

    /// <summary>
    /// 仓库
    /// </summary>
    public const string Warehouse = "Warehouse";

    /// <summary>
    /// 工作
    /// </summary>
    public const string Work = "Work";

    /// <summary>
    /// 工作日志
    /// </summary>
    public const string WorkLog = "WorkLog";

    /// <summary>
    /// 工作步骤
    /// </summary>
    public const string WorkStep = "WorkStep";

    /// <summary>
    /// 成品代码配置
    /// </summary>
    public const string EndProductCodeConfig = "EndProductCodeConfig";

    /// <summary>
    /// 工艺路线
    /// </summary>
    public const string Routing = "Routing";

    /// <summary>
    /// 工艺路线工序行
    /// </summary>
    public const string RoutingStep = "RoutingStep";

    /// <summary>
    /// 销售产品路线
    /// </summary>
    public const string SalesSpuRouting = "SalesSpuRouting";

    /// <summary>
    /// 销售预估
    /// </summary>
    public const string SalesForecast = "SalesForecast";

    /// <summary>
    /// 半成品备货申请
    /// </summary>
    public const string SemiProductRequisition = "SemiProductRequisition";

    /// <summary>
    /// 成品备货申请
    /// </summary>
    public const string EndProductRequisition = "EndProductRequisition";
}
