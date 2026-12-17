/* =====================================================================
   10 / 202612170000 把模型要求非 NULL 的 37 个 Id 列设为 NOT NULL
   说明: 依据 ModelSnapshot 与 sys.columns 对比: 模型要求非 NULL 但数据库 is_nullable=1 的 Id 列。
         已逐列查询 COUNT(*) WHERE [列] IS NULL = 0, 不需要 UPDATE 回填。
   幂等: 列已经是 NOT NULL 时跳过。
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AttributeItem]') AND name = N'AttributeId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[AttributeItem] WHERE [AttributeId] IS NULL)
        THROW 51001, N'10: AttributeItem.AttributeId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[AttributeItem] ALTER COLUMN [AttributeId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL AttributeItem.AttributeId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AttributeValidateRule]') AND name = N'AttributeId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[AttributeValidateRule] WHERE [AttributeId] IS NULL)
        THROW 51001, N'10: AttributeValidateRule.AttributeId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[AttributeValidateRule] ALTER COLUMN [AttributeId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL AttributeValidateRule.AttributeId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[BulkOrderItemRange]') AND name = N'BulkOrderItemId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[BulkOrderItemRange] WHERE [BulkOrderItemId] IS NULL)
        THROW 51001, N'10: BulkOrderItemRange.BulkOrderItemId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[BulkOrderItemRange] ALTER COLUMN [BulkOrderItemId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL BulkOrderItemRange.BulkOrderItemId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[CompanyContact]') AND name = N'CompanyId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[CompanyContact] WHERE [CompanyId] IS NULL)
        THROW 51001, N'10: CompanyContact.CompanyId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[CompanyContact] ALTER COLUMN [CompanyId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL CompanyContact.CompanyId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[DictionaryItem]') AND name = N'DictionaryId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[DictionaryItem] WHERE [DictionaryId] IS NULL)
        THROW 51001, N'10: DictionaryItem.DictionaryId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[DictionaryItem] ALTER COLUMN [DictionaryId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL DictionaryItem.DictionaryId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[EmailAttachment]') AND name = N'EmailId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[EmailAttachment] WHERE [EmailId] IS NULL)
        THROW 51001, N'10: EmailAttachment.EmailId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[EmailAttachment] ALTER COLUMN [EmailId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL EmailAttachment.EmailId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[EnterStockOrderItem]') AND name = N'EnterStockOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[EnterStockOrderItem] WHERE [EnterStockOrderId] IS NULL)
        THROW 51001, N'10: EnterStockOrderItem.EnterStockOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[EnterStockOrderItem] ALTER COLUMN [EnterStockOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL EnterStockOrderItem.EnterStockOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[EnterStockOrderRelation]') AND name = N'EnterStockOrderItemId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[EnterStockOrderRelation] WHERE [EnterStockOrderItemId] IS NULL)
        THROW 51001, N'10: EnterStockOrderRelation.EnterStockOrderItemId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[EnterStockOrderRelation] ALTER COLUMN [EnterStockOrderItemId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL EnterStockOrderRelation.EnterStockOrderItemId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[ExpressOrderItem]') AND name = N'ExpressOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[ExpressOrderItem] WHERE [ExpressOrderId] IS NULL)
        THROW 51001, N'10: ExpressOrderItem.ExpressOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[ExpressOrderItem] ALTER COLUMN [ExpressOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL ExpressOrderItem.ExpressOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[ExternalLeaveStockOrderTracking]') AND name = N'ExternalLeaveStockOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[ExternalLeaveStockOrderTracking] WHERE [ExternalLeaveStockOrderId] IS NULL)
        THROW 51001, N'10: ExternalLeaveStockOrderTracking.ExternalLeaveStockOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[ExternalLeaveStockOrderTracking] ALTER COLUMN [ExternalLeaveStockOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL ExternalLeaveStockOrderTracking.ExternalLeaveStockOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[InventoryOrderItem]') AND name = N'InventoryOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[InventoryOrderItem] WHERE [InventoryOrderId] IS NULL)
        THROW 51001, N'10: InventoryOrderItem.InventoryOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[InventoryOrderItem] ALTER COLUMN [InventoryOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL InventoryOrderItem.InventoryOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[LeaveStockBatchItem]') AND name = N'LeaveStockBatchId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[LeaveStockBatchItem] WHERE [LeaveStockBatchId] IS NULL)
        THROW 51001, N'10: LeaveStockBatchItem.LeaveStockBatchId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[LeaveStockBatchItem] ALTER COLUMN [LeaveStockBatchId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL LeaveStockBatchItem.LeaveStockBatchId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[LeaveStockBatchTracking]') AND name = N'LeaveStockBatchId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[LeaveStockBatchTracking] WHERE [LeaveStockBatchId] IS NULL)
        THROW 51001, N'10: LeaveStockBatchTracking.LeaveStockBatchId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[LeaveStockBatchTracking] ALTER COLUMN [LeaveStockBatchId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL LeaveStockBatchTracking.LeaveStockBatchId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[LeaveStockBatchWorkStep]') AND name = N'LeaveStockBatchId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[LeaveStockBatchWorkStep] WHERE [LeaveStockBatchId] IS NULL)
        THROW 51001, N'10: LeaveStockBatchWorkStep.LeaveStockBatchId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[LeaveStockBatchWorkStep] ALTER COLUMN [LeaveStockBatchId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL LeaveStockBatchWorkStep.LeaveStockBatchId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[LeaveStockOrderItem]') AND name = N'LeaveStockOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[LeaveStockOrderItem] WHERE [LeaveStockOrderId] IS NULL)
        THROW 51001, N'10: LeaveStockOrderItem.LeaveStockOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[LeaveStockOrderItem] ALTER COLUMN [LeaveStockOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL LeaveStockOrderItem.LeaveStockOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[LeaveStockOrderRelation]') AND name = N'LeaveStockOrderItemId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[LeaveStockOrderRelation] WHERE [LeaveStockOrderItemId] IS NULL)
        THROW 51001, N'10: LeaveStockOrderRelation.LeaveStockOrderItemId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[LeaveStockOrderRelation] ALTER COLUMN [LeaveStockOrderItemId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL LeaveStockOrderRelation.LeaveStockOrderItemId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[LeaveStockPlanItem]') AND name = N'LeaveStockPlanId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[LeaveStockPlanItem] WHERE [LeaveStockPlanId] IS NULL)
        THROW 51001, N'10: LeaveStockPlanItem.LeaveStockPlanId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[LeaveStockPlanItem] ALTER COLUMN [LeaveStockPlanId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL LeaveStockPlanItem.LeaveStockPlanId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[LeaveWarehouseOrderItem]') AND name = N'LeaveWarehouseOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[LeaveWarehouseOrderItem] WHERE [LeaveWarehouseOrderId] IS NULL)
        THROW 51001, N'10: LeaveWarehouseOrderItem.LeaveWarehouseOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[LeaveWarehouseOrderItem] ALTER COLUMN [LeaveWarehouseOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL LeaveWarehouseOrderItem.LeaveWarehouseOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OrderEventItem]') AND name = N'OrderEventId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[OrderEventItem] WHERE [OrderEventId] IS NULL)
        THROW 51001, N'10: OrderEventItem.OrderEventId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[OrderEventItem] ALTER COLUMN [OrderEventId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL OrderEventItem.OrderEventId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OrderEventItem_Company]') AND name = N'OrderEventItemId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[OrderEventItem_Company] WHERE [OrderEventItemId] IS NULL)
        THROW 51001, N'10: OrderEventItem_Company.OrderEventItemId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[OrderEventItem_Company] ALTER COLUMN [OrderEventItemId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL OrderEventItem_Company.OrderEventItemId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OrderEvent_Department]') AND name = N'OrderEventId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[OrderEvent_Department] WHERE [OrderEventId] IS NULL)
        THROW 51001, N'10: OrderEvent_Department.OrderEventId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[OrderEvent_Department] ALTER COLUMN [OrderEventId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL OrderEvent_Department.OrderEventId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Post_Role]') AND name = N'PostId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[Post_Role] WHERE [PostId] IS NULL)
        THROW 51001, N'10: Post_Role.PostId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[Post_Role] ALTER COLUMN [PostId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL Post_Role.PostId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[PurchaseBatchItem]') AND name = N'PurchaseBatchId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[PurchaseBatchItem] WHERE [PurchaseBatchId] IS NULL)
        THROW 51001, N'10: PurchaseBatchItem.PurchaseBatchId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[PurchaseBatchItem] ALTER COLUMN [PurchaseBatchId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL PurchaseBatchItem.PurchaseBatchId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[PurchaseOrderItem]') AND name = N'PurchaseOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[PurchaseOrderItem] WHERE [PurchaseOrderId] IS NULL)
        THROW 51001, N'10: PurchaseOrderItem.PurchaseOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[PurchaseOrderItem] ALTER COLUMN [PurchaseOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL PurchaseOrderItem.PurchaseOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[PurchaseOrderRelation]') AND name = N'PurchaseOrderItemId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[PurchaseOrderRelation] WHERE [PurchaseOrderItemId] IS NULL)
        THROW 51001, N'10: PurchaseOrderRelation.PurchaseOrderItemId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[PurchaseOrderRelation] ALTER COLUMN [PurchaseOrderItemId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL PurchaseOrderRelation.PurchaseOrderItemId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[PurchasePlanItem]') AND name = N'PurchasePlanId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[PurchasePlanItem] WHERE [PurchasePlanId] IS NULL)
        THROW 51001, N'10: PurchasePlanItem.PurchasePlanId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[PurchasePlanItem] ALTER COLUMN [PurchasePlanId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL PurchasePlanItem.PurchasePlanId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[PurchaseRequisitionOrderItem]') AND name = N'PurchaseRequisitionOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[PurchaseRequisitionOrderItem] WHERE [PurchaseRequisitionOrderId] IS NULL)
        THROW 51001, N'10: PurchaseRequisitionOrderItem.PurchaseRequisitionOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[PurchaseRequisitionOrderItem] ALTER COLUMN [PurchaseRequisitionOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL PurchaseRequisitionOrderItem.PurchaseRequisitionOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RetailOrderItem]') AND name = N'RetailOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[RetailOrderItem] WHERE [RetailOrderId] IS NULL)
        THROW 51001, N'10: RetailOrderItem.RetailOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[RetailOrderItem] ALTER COLUMN [RetailOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL RetailOrderItem.RetailOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RetailOrderTracking]') AND name = N'RetailOrderId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[RetailOrderTracking] WHERE [RetailOrderId] IS NULL)
        THROW 51001, N'10: RetailOrderTracking.RetailOrderId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[RetailOrderTracking] ALTER COLUMN [RetailOrderId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL RetailOrderTracking.RetailOrderId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RoutingStep]') AND name = N'RoutingId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[RoutingStep] WHERE [RoutingId] IS NULL)
        THROW 51001, N'10: RoutingStep.RoutingId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[RoutingStep] ALTER COLUMN [RoutingId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL RoutingStep.RoutingId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SalesSpuAssignItem]') AND name = N'SalesSpuId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[SalesSpuAssignItem] WHERE [SalesSpuId] IS NULL)
        THROW 51001, N'10: SalesSpuAssignItem.SalesSpuId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[SalesSpuAssignItem] ALTER COLUMN [SalesSpuId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL SalesSpuAssignItem.SalesSpuId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SalesSpuRouting]') AND name = N'SalesSpuId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[SalesSpuRouting] WHERE [SalesSpuId] IS NULL)
        THROW 51001, N'10: SalesSpuRouting.SalesSpuId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[SalesSpuRouting] ALTER COLUMN [SalesSpuId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL SalesSpuRouting.SalesSpuId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SalesSpuWorkStep]') AND name = N'SalesSpuId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[SalesSpuWorkStep] WHERE [SalesSpuId] IS NULL)
        THROW 51001, N'10: SalesSpuWorkStep.SalesSpuId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[SalesSpuWorkStep] ALTER COLUMN [SalesSpuId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL SalesSpuWorkStep.SalesSpuId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[StoreContact]') AND name = N'StoreId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[StoreContact] WHERE [StoreId] IS NULL)
        THROW 51001, N'10: StoreContact.StoreId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[StoreContact] ALTER COLUMN [StoreId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL StoreContact.StoreId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[User_Post]') AND name = N'UserId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[User_Post] WHERE [UserId] IS NULL)
        THROW 51001, N'10: User_Post.UserId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[User_Post] ALTER COLUMN [UserId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL User_Post.UserId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[User_Role]') AND name = N'UserId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[User_Role] WHERE [UserId] IS NULL)
        THROW 51001, N'10: User_Role.UserId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[User_Role] ALTER COLUMN [UserId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL User_Role.UserId';
END;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[WorkLog]') AND name = N'WorkId' AND is_nullable = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[WorkLog] WHERE [WorkId] IS NULL)
        THROW 51001, N'10: WorkLog.WorkId 仍有 NULL 值，请先处理后再运行。', 1;
    ALTER TABLE [dbo].[WorkLog] ALTER COLUMN [WorkId] bigint NOT NULL;
    PRINT N'10: 已设 NOT NULL WorkLog.WorkId';
END;

COMMIT TRANSACTION;
PRINT N'10: 37 个 Id 列已全部设为 NOT NULL。';
