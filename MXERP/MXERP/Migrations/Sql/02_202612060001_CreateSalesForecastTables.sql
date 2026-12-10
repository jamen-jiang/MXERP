/* =====================================================================
   02 / 202612060001 新建销售预测/半成品采购申请/成品备货申请表
   执行顺序: 02
   幂等: 表已存在则跳过建表, 索引已存在则跳过建索引
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'[SalesForecast]', N'U') IS NULL
BEGIN
    CREATE TABLE [SalesForecast] (
        [Id] bigint IDENTITY(1,1) NOT NULL CONSTRAINT [PK_SalesForecast] PRIMARY KEY,
        [Number] nvarchar(30) NOT NULL,
        [LaunchDate] datetime2 NOT NULL,
        [CustomerId] bigint NOT NULL,
        [ProjectName] nvarchar(200) NULL,
        [SalesRegion] nvarchar(200) NOT NULL,
        [Salesperson] nvarchar(50) NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [CreatorId] bigint NOT NULL,
        [Creator] nvarchar(50) NOT NULL,
        [CreationTime] datetime2 NOT NULL,
        [LastModifierId] bigint NULL,
        [LastModifier] nvarchar(50) NULL,
        [LastModificationTime] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_SalesForecast_IsDeleted] DEFAULT (0)
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SalesForecast_LaunchDate' AND [object_id] = OBJECT_ID(N'[SalesForecast]'))
    CREATE INDEX [IX_SalesForecast_LaunchDate] ON [SalesForecast] ([LaunchDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SalesForecast_Status' AND [object_id] = OBJECT_ID(N'[SalesForecast]'))
    CREATE INDEX [IX_SalesForecast_Status] ON [SalesForecast] ([Status]);

IF OBJECT_ID(N'[SalesForecastItem]', N'U') IS NULL
BEGIN
    CREATE TABLE [SalesForecastItem] (
        [Id] bigint IDENTITY(1,1) NOT NULL CONSTRAINT [PK_SalesForecastItem] PRIMARY KEY,
        [SalesForecastId] bigint NOT NULL,
        [SalesCode] nvarchar(100) NOT NULL,
        [SalesName] nvarchar(200) NOT NULL,
        [BrandCode] nvarchar(50) NOT NULL,
        [Type] nvarchar(50) NOT NULL,
        [Month1Qty] float NOT NULL,
        [Month2Qty] float NOT NULL,
        [Month3Qty] float NOT NULL,
        [Month4Qty] float NOT NULL,
        [Month5Qty] float NOT NULL,
        [Month6Qty] float NOT NULL,
        [CreatorId] bigint NOT NULL,
        [Creator] nvarchar(50) NOT NULL,
        [CreationTime] datetime2 NOT NULL,
        [LastModifierId] bigint NULL,
        [LastModifier] nvarchar(50) NULL,
        [LastModificationTime] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_SalesForecastItem_IsDeleted] DEFAULT (0),
        CONSTRAINT [FK_SalesForecastItem_SalesForecast] FOREIGN KEY ([SalesForecastId]) REFERENCES [SalesForecast] ([Id]) ON DELETE CASCADE
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SalesForecastItem_SalesForecastId' AND [object_id] = OBJECT_ID(N'[SalesForecastItem]'))
    CREATE INDEX [IX_SalesForecastItem_SalesForecastId] ON [SalesForecastItem] ([SalesForecastId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SalesForecastItem_SalesCode' AND [object_id] = OBJECT_ID(N'[SalesForecastItem]'))
    CREATE INDEX [IX_SalesForecastItem_SalesCode] ON [SalesForecastItem] ([SalesCode]);

IF OBJECT_ID(N'[SemiProductRequisition]', N'U') IS NULL
BEGIN
    CREATE TABLE [SemiProductRequisition] (
        [Id] bigint IDENTITY(1,1) NOT NULL CONSTRAINT [PK_SemiProductRequisition] PRIMARY KEY,
        [Number] nvarchar(30) NOT NULL,
        [SalesForecastId] bigint NOT NULL,
        [CustomerId] bigint NOT NULL,
        [Applicant] nvarchar(50) NOT NULL,
        [ApplicationRegion] nvarchar(200) NOT NULL,
        [StorageRegion] nvarchar(50) NOT NULL,
        [RequestDeliveryDate] datetime2 NOT NULL,
        [ApplicationReason] nvarchar(1000) NULL,
        [Remark] nvarchar(500) NULL,
        [Status] nvarchar(50) NOT NULL,
        [CreatorId] bigint NOT NULL,
        [Creator] nvarchar(50) NOT NULL,
        [CreationTime] datetime2 NOT NULL,
        [LastModifierId] bigint NULL,
        [LastModifier] nvarchar(50) NULL,
        [LastModificationTime] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_SemiProductRequisition_IsDeleted] DEFAULT (0)
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SemiProductRequisition_SalesForecastId' AND [object_id] = OBJECT_ID(N'[SemiProductRequisition]'))
    CREATE INDEX [IX_SemiProductRequisition_SalesForecastId] ON [SemiProductRequisition] ([SalesForecastId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SemiProductRequisition_StorageRegion' AND [object_id] = OBJECT_ID(N'[SemiProductRequisition]'))
    CREATE INDEX [IX_SemiProductRequisition_StorageRegion] ON [SemiProductRequisition] ([StorageRegion]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SemiProductRequisition_Status' AND [object_id] = OBJECT_ID(N'[SemiProductRequisition]'))
    CREATE INDEX [IX_SemiProductRequisition_Status] ON [SemiProductRequisition] ([Status]);

IF OBJECT_ID(N'[SemiProductRequisitionItem]', N'U') IS NULL
BEGIN
    CREATE TABLE [SemiProductRequisitionItem] (
        [Id] bigint IDENTITY(1,1) NOT NULL CONSTRAINT [PK_SemiProductRequisitionItem] PRIMARY KEY,
        [SemiProductRequisitionId] bigint NOT NULL,
        [SpuCode] nvarchar(100) NOT NULL,
        [Diameter] int NOT NULL,
        [Base] int NOT NULL,
        [SupplierId] bigint NOT NULL,
        [Forecast] float NOT NULL,
        [RequisitionNumber] nvarchar(50) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [CreatorId] bigint NOT NULL,
        [Creator] nvarchar(50) NOT NULL,
        [CreationTime] datetime2 NOT NULL,
        [LastModifierId] bigint NULL,
        [LastModifier] nvarchar(50) NULL,
        [LastModificationTime] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_SemiProductRequisitionItem_IsDeleted] DEFAULT (0),
        CONSTRAINT [FK_SemiProductRequisitionItem_SemiProductRequisition] FOREIGN KEY ([SemiProductRequisitionId]) REFERENCES [SemiProductRequisition] ([Id]) ON DELETE CASCADE
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SemiProductRequisitionItem_SemiProductRequisitionId' AND [object_id] = OBJECT_ID(N'[SemiProductRequisitionItem]'))
    CREATE INDEX [IX_SemiProductRequisitionItem_SemiProductRequisitionId] ON [SemiProductRequisitionItem] ([SemiProductRequisitionId]);

IF OBJECT_ID(N'[EndProductRequisition]', N'U') IS NULL
BEGIN
    CREATE TABLE [EndProductRequisition] (
        [Id] bigint IDENTITY(1,1) NOT NULL CONSTRAINT [PK_EndProductRequisition] PRIMARY KEY,
        [Number] nvarchar(30) NOT NULL,
        [ApplicationDepartment] nvarchar(200) NOT NULL,
        [CustomerId] bigint NOT NULL,
        [Applicant] nvarchar(50) NOT NULL,
        [StorageRegion] nvarchar(50) NOT NULL,
        [ApplicationReason] nvarchar(1000) NOT NULL,
        [Package] nvarchar(100) NOT NULL,
        [Engraving] nvarchar(100) NOT NULL,
        [RequestDeliveryDate] datetime2 NOT NULL,
        [LaunchDate] datetime2 NOT NULL,
        [Remark] nvarchar(500) NULL,
        [Status] nvarchar(50) NOT NULL,
        [CreatorId] bigint NOT NULL,
        [Creator] nvarchar(50) NOT NULL,
        [CreationTime] datetime2 NOT NULL,
        [LastModifierId] bigint NULL,
        [LastModifier] nvarchar(50) NULL,
        [LastModificationTime] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_EndProductRequisition_IsDeleted] DEFAULT (0)
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_EndProductRequisition_StorageRegion' AND [object_id] = OBJECT_ID(N'[EndProductRequisition]'))
    CREATE INDEX [IX_EndProductRequisition_StorageRegion] ON [EndProductRequisition] ([StorageRegion]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_EndProductRequisition_Status' AND [object_id] = OBJECT_ID(N'[EndProductRequisition]'))
    CREATE INDEX [IX_EndProductRequisition_Status] ON [EndProductRequisition] ([Status]);

IF OBJECT_ID(N'[EndProductRequisitionItem]', N'U') IS NULL
BEGIN
    CREATE TABLE [EndProductRequisitionItem] (
        [Id] bigint IDENTITY(1,1) NOT NULL CONSTRAINT [PK_EndProductRequisitionItem] PRIMARY KEY,
        [EndProductRequisitionId] bigint NOT NULL,
        [SpuCode] nvarchar(100) NOT NULL,
        [Description] nvarchar(200) NOT NULL,
        [Month1Qty] float NOT NULL,
        [Month2Qty] float NOT NULL,
        [Month3Qty] float NOT NULL,
        [Month4Qty] float NOT NULL,
        [Month5Qty] float NOT NULL,
        [Month6Qty] float NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [MinSph] int NOT NULL,
        [MaxSph] int NOT NULL,
        [MinCyl] int NOT NULL,
        [MaxCyl] int NOT NULL,
        [CreatorId] bigint NOT NULL,
        [Creator] nvarchar(50) NOT NULL,
        [CreationTime] datetime2 NOT NULL,
        [LastModifierId] bigint NULL,
        [LastModifier] nvarchar(50) NULL,
        [LastModificationTime] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_EndProductRequisitionItem_IsDeleted] DEFAULT (0),
        CONSTRAINT [FK_EndProductRequisitionItem_EndProductRequisition] FOREIGN KEY ([EndProductRequisitionId]) REFERENCES [EndProductRequisition] ([Id]) ON DELETE CASCADE
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_EndProductRequisitionItem_EndProductRequisitionId' AND [object_id] = OBJECT_ID(N'[EndProductRequisitionItem]'))
    CREATE INDEX [IX_EndProductRequisitionItem_EndProductRequisitionId] ON [EndProductRequisitionItem] ([EndProductRequisitionId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_EndProductRequisitionItem_SpuCode' AND [object_id] = OBJECT_ID(N'[EndProductRequisitionItem]'))
    CREATE INDEX [IX_EndProductRequisitionItem_SpuCode] ON [EndProductRequisitionItem] ([SpuCode]);
