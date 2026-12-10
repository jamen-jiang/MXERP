/* =====================================================================
   06 / 202612100003 关键属性 JSON 键名归一: SPH/CYL -> Sph/Cyl
   执行顺序: 06(必须在 03/04/05 之后)
   背景: SpecAttributeVO 去掉了 [JsonPropertyName], 新数据按属性名写入 Sph/Cyl,
         历史数据仍是大写键。读取侧只按属性名取键, 不做大小写兼容, 所以本脚本
         必须在代码发布之前执行, 否则历史行会在动态属性过滤中静默落空。
   幂等: 表/列不存在跳过; 已归一的数据不会被重复处理。
   事务: 全程一个事务, 任何一步失败(含签名重复)整体回滚, 不会留下半成品。
   注意: AttributesSignature 里的键名同样是 Sph/Cyl(与 SpecAttributeVO.ToSignature 一致),
         重建签名时直接取 JSON 键名即可, 不需要再做大小写映射。
   注意: 本脚本同时把 Attribute 表的 Code 从 SPH/CYL 改成 Sph/Cyl —— 查询侧
         SpecAttributeJsonPath.Current(key) 是纯拼接 "$." + key, Code 必须与属性名同名。
   注意: 数据库里的视图/存储过程若把 JSON 路径写死成 '$.SPH'/'$.CYL', 本脚本会就地
         用 ALTER 改写为 '$.Sph'/'$.Cyl'(仓内没有这些对象的建脚本, 定义只存在于库里)。
   注意: 不可逆; 执行前请备份 Sku / SalesSku / Attribute 及其余含 SkuAttributes 的表。
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

DECLARE @targets TABLE ([TableName] sysname NOT NULL, [ColumnName] sysname NOT NULL);
INSERT INTO @targets ([TableName], [ColumnName]) VALUES
    (N'Sku', N'SpecAttributes'),
    (N'SalesSku', N'SpecAttributes'),
    (N'Stock', N'SkuAttributes'),
    (N'BulkOrderItemRange', N'SkuAttributes'),
    (N'EnterStockOrderItem', N'SkuAttributes'),
    (N'InventoryOrderItem', N'SkuAttributes'),
    (N'LeaveStockBatchItem', N'SkuAttributes'),
    (N'LeaveStockOrderItem', N'SkuAttributes'),
    (N'LeaveStockPlanItem', N'SkuAttributes'),
    (N'PurchaseBatchItem', N'SkuAttributes'),
    (N'PurchaseOrderItem', N'SkuAttributes'),
    (N'PurchasePlanItem', N'SkuAttributes');

DECLARE @tableName sysname;
DECLARE @columnName sysname;
DECLARE @sql nvarchar(max);
DECLARE @message nvarchar(2048);
DECLARE @badRows int;
DECLARE @affected int;
DECLARE @changedRows int = 0;
DECLARE @duplicateSamples nvarchar(400);
DECLARE @signatureDuplicates int = 0;
DECLARE @attributeConflicts int;
DECLARE @attributeRows int = 0;

BEGIN TRANSACTION;

-- 1. 归一: 每个目标列依次把 SPH/CYL 改写成 Sph/Cyl。
DECLARE targetCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT [TableName], [ColumnName]
    FROM @targets
    WHERE OBJECT_ID([TableName], N'U') IS NOT NULL
        AND COL_LENGTH([TableName], [ColumnName]) IS NOT NULL;

OPEN targetCursor;
FETCH NEXT FROM targetCursor INTO @tableName, @columnName;
WHILE @@FETCH_STATUS = 0
BEGIN
    -- 1.1 前置校验: 历史键值必须是整数, 否则归一过程会把脏值丢掉。
    SET @sql = N'SELECT @bad = COUNT(*) FROM {T} WHERE ISJSON({C}) = 1 AND ('
        + N'(JSON_VALUE({C}, ''$.SPH'') IS NOT NULL AND TRY_CONVERT(int, JSON_VALUE({C}, ''$.SPH'')) IS NULL) OR '
        + N'(JSON_VALUE({C}, ''$.CYL'') IS NOT NULL AND TRY_CONVERT(int, JSON_VALUE({C}, ''$.CYL'')) IS NULL))';
    SET @sql = REPLACE(REPLACE(@sql, N'{T}', QUOTENAME(@tableName)), N'{C}', QUOTENAME(@columnName));
    SET @badRows = 0;
    EXEC sp_executesql @sql, N'@bad int OUTPUT', @bad = @badRows OUTPUT;
    IF @badRows > 0
    BEGIN
        SET @message = @tableName + N'.' + @columnName + N' 有 ' + CONVERT(nvarchar(20), @badRows)
            + N' 行 SPH/CYL 不是整数, 请先清理后再执行本脚本';
        THROW 50003, @message, 1;
    END;

    -- 1.2 写新键: 用 TRY_CONVERT(int, ...) 保持数字类型, 不要写成字符串。
    SET @sql = N'UPDATE {T} SET {C} = JSON_MODIFY({C}, ''$.Sph'', TRY_CONVERT(int, JSON_VALUE({C}, ''$.SPH''))) '
        + N'WHERE ISJSON({C}) = 1 AND JSON_VALUE({C}, ''$.SPH'') IS NOT NULL AND JSON_VALUE({C}, ''$.Sph'') IS NULL; '
        + N'SET @rows = @@ROWCOUNT;';
    SET @sql = REPLACE(REPLACE(@sql, N'{T}', QUOTENAME(@tableName)), N'{C}', QUOTENAME(@columnName));
    SET @affected = 0;
    EXEC sp_executesql @sql, N'@rows int OUTPUT', @rows = @affected OUTPUT;
    SET @changedRows = @changedRows + @affected;

    SET @sql = N'UPDATE {T} SET {C} = JSON_MODIFY({C}, ''$.Cyl'', TRY_CONVERT(int, JSON_VALUE({C}, ''$.CYL''))) '
        + N'WHERE ISJSON({C}) = 1 AND JSON_VALUE({C}, ''$.CYL'') IS NOT NULL AND JSON_VALUE({C}, ''$.Cyl'') IS NULL; '
        + N'SET @rows = @@ROWCOUNT;';
    SET @sql = REPLACE(REPLACE(@sql, N'{T}', QUOTENAME(@tableName)), N'{C}', QUOTENAME(@columnName));
    SET @affected = 0;
    EXEC sp_executesql @sql, N'@rows int OUTPUT', @rows = @affected OUTPUT;
    SET @changedRows = @changedRows + @affected;

    -- 1.3 删旧键: JSON_MODIFY(..., NULL) 在 lax 模式下会移除该属性。
    SET @sql = N'UPDATE {T} SET {C} = JSON_MODIFY({C}, ''$.SPH'', NULL) '
        + N'WHERE ISJSON({C}) = 1 AND JSON_VALUE({C}, ''$.SPH'') IS NOT NULL;';
    SET @sql = REPLACE(REPLACE(@sql, N'{T}', QUOTENAME(@tableName)), N'{C}', QUOTENAME(@columnName));
    EXEC sp_executesql @sql;

    SET @sql = N'UPDATE {T} SET {C} = JSON_MODIFY({C}, ''$.CYL'', NULL) '
        + N'WHERE ISJSON({C}) = 1 AND JSON_VALUE({C}, ''$.CYL'') IS NOT NULL;';
    SET @sql = REPLACE(REPLACE(@sql, N'{T}', QUOTENAME(@tableName)), N'{C}', QUOTENAME(@columnName));
    EXEC sp_executesql @sql;

    FETCH NEXT FROM targetCursor INTO @tableName, @columnName;
END
CLOSE targetCursor;
DEALLOCATE targetCursor;

PRINT N'06: JSON 键归一写入行数(SPH 与 CYL 各计一次) = ' + CONVERT(nvarchar(20), @changedRows);

-- 2. 归一 Attribute.Code: SPH/CYL -> Sph/Cyl。
--    查询侧 SpecAttributeJsonPath.Current(key) 是纯拼接 "$." + key, 所以 Code 必须与
--    SpecAttributeVO 的属性名同名, 否则动态属性过滤会静默返回零结果。
IF OBJECT_ID(N'[Attribute]', N'U') IS NOT NULL
    AND COL_LENGTH(N'[Attribute]', N'Code') IS NOT NULL
BEGIN
    -- 2.1 前置校验: 同一 ProductType+Scope 下已存在目标 Code 时不能直接改, 会撞唯一索引
    --     UX_Attribute_ProductType_Scope_Code。
    --    注意: 库默认排序规则多为 CI(如 Chinese_PRC_CI_AS), 此时 'SPH' = 'Sph' 成立,
    --    所以自连接必须排除自身, 并用 CS 排序规则做真正的"已存在目标 Code"判断。
    SET @attributeConflicts = 0;
    SELECT @attributeConflicts = COUNT(*)
    FROM [Attribute] AS a
    INNER JOIN [Attribute] AS b
        ON b.[Id] <> a.[Id]
            AND b.[ProductType] = a.[ProductType]
            AND b.[Scope] = a.[Scope]
            AND b.[Code] COLLATE Latin1_General_CS_AS
                = CASE a.[Code] WHEN N'SPH' THEN N'Sph' WHEN N'CYL' THEN N'Cyl' END COLLATE Latin1_General_CS_AS
    WHERE a.[Code] COLLATE Latin1_General_CS_AS IN (N'SPH' COLLATE Latin1_General_CS_AS, N'CYL' COLLATE Latin1_General_CS_AS)
        AND a.[IsDeleted] = 0
        AND b.[IsDeleted] = 0;

    IF @attributeConflicts > 0
    BEGIN
        SET @message = N'Attribute 表同一 ProductType+Scope 下已存在 Sph/Cyl, 与待归一的 SPH/CYL 冲突 '
            + CONVERT(nvarchar(20), @attributeConflicts) + N' 处, 请先清理后再执行本脚本';
        THROW 50006, @message, 1;
    END;

    -- 2.2 归一: 只改 Code, Name/Scope/IsKey 等其余字段保持原样。
    UPDATE [Attribute] SET [Code] = N'Sph'
    WHERE [Code] COLLATE Latin1_General_CS_AS = N'SPH' COLLATE Latin1_General_CS_AS;
    SET @attributeRows = @@ROWCOUNT;
    UPDATE [Attribute] SET [Code] = N'Cyl'
    WHERE [Code] COLLATE Latin1_General_CS_AS = N'CYL' COLLATE Latin1_General_CS_AS;
    SET @attributeRows = @attributeRows + @@ROWCOUNT;

    PRINT N'06: Attribute.Code 归一写入行数 = ' + CONVERT(nvarchar(20), @attributeRows);
END;

-- 3. 重建签名: 直接取 JSON 键名, 与 SpecAttributeVO.ToSignature 保持一致。
IF OBJECT_ID(N'[Sku]', N'U') IS NOT NULL
    AND COL_LENGTH(N'[Sku]', N'SpecAttributes') IS NOT NULL
    AND COL_LENGTH(N'[Sku]', N'AttributesSignature') IS NOT NULL
BEGIN
    -- 3.1 列宽先补齐(04 未执行时列还是 200), 否则可读串会被截断。
    IF COL_LENGTH(N'[Sku]', N'AttributesSignature') < 1000
        ALTER TABLE [Sku] ALTER COLUMN [AttributesSignature] nvarchar(500) NOT NULL;

    -- 3.2 唯一索引先卸掉: 回填过程中新旧值混存, 避免中途撞唯一键。
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Sku_AttributesSignature' AND object_id = OBJECT_ID(N'[Sku]'))
        DROP INDEX [UX_Sku_AttributesSignature] ON [Sku];

    UPDATE s
    SET s.[AttributesSignature] = LTRIM(RTRIM(ISNULL(p.[Code], N''))) + ISNULL((
            SELECT N'|' + j.[key] + N'=' + j.[value]
            FROM OPENJSON(s.[SpecAttributes]) AS j
            WHERE j.[value] IS NOT NULL
            ORDER BY j.[key]
            FOR XML PATH(N''), TYPE).value(N'.', N'nvarchar(max)'), N'')
    FROM [Sku] AS s
    LEFT JOIN [Spu] AS p ON p.[Id] = s.[SpuId]
    WHERE s.[SpecAttributes] IS NOT NULL AND ISJSON(s.[SpecAttributes]) = 1;

    UPDATE s
    SET s.[AttributesSignature] = LTRIM(RTRIM(ISNULL(p.[Code], N'')))
    FROM [Sku] AS s
    LEFT JOIN [Spu] AS p ON p.[Id] = s.[SpuId]
    WHERE s.[SpecAttributes] IS NULL OR ISJSON(s.[SpecAttributes]) = 0;

    -- 3.3 建唯一索引前先查重: 归一后可能把原本不同的串合并成同一个, 直接建索引会失败并留下无索引的表。
    SELECT TOP (1) @duplicateSamples = [AttributesSignature]
    FROM (
        SELECT [AttributesSignature]
        FROM [Sku]
        WHERE [IsDeleted] = 0
        GROUP BY [AttributesSignature]
        HAVING COUNT(*) > 1
    ) AS d;
    SET @signatureDuplicates = @@ROWCOUNT;

    IF @signatureDuplicates > 0
    BEGIN
        SET @message = N'Sku.AttributesSignature 归一后存在重复值, 例如 ' + ISNULL(@duplicateSamples, N'(空)')
            + N'; 请先合并或删除重复 Sku 后重跑本脚本';
        THROW 50004, @message, 1;
    END;

    CREATE UNIQUE INDEX [UX_Sku_AttributesSignature] ON [Sku] ([AttributesSignature]) WHERE [IsDeleted] = 0;
END;

IF OBJECT_ID(N'[SalesSku]', N'U') IS NOT NULL
    AND COL_LENGTH(N'[SalesSku]', N'SpecAttributes') IS NOT NULL
    AND COL_LENGTH(N'[SalesSku]', N'AttributesSignature') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'[SalesSku]', N'AttributesSignature') < 1000
        ALTER TABLE [SalesSku] ALTER COLUMN [AttributesSignature] nvarchar(500) NOT NULL;

    IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_SalesSku_AttributesSignature' AND object_id = OBJECT_ID(N'[SalesSku]'))
        DROP INDEX [UX_SalesSku_AttributesSignature] ON [SalesSku];

    UPDATE s
    SET s.[AttributesSignature] = LTRIM(RTRIM(ISNULL(p.[Code], N''))) + ISNULL((
            SELECT N'|' + j.[key] + N'=' + j.[value]
            FROM OPENJSON(s.[SpecAttributes]) AS j
            WHERE j.[value] IS NOT NULL
            ORDER BY j.[key]
            FOR XML PATH(N''), TYPE).value(N'.', N'nvarchar(max)'), N'')
    FROM [SalesSku] AS s
    LEFT JOIN [SalesSpu] AS p ON p.[Id] = s.[SalesSpuId]
    WHERE s.[SpecAttributes] IS NOT NULL AND ISJSON(s.[SpecAttributes]) = 1;

    UPDATE s
    SET s.[AttributesSignature] = LTRIM(RTRIM(ISNULL(p.[Code], N'')))
    FROM [SalesSku] AS s
    LEFT JOIN [SalesSpu] AS p ON p.[Id] = s.[SalesSpuId]
    WHERE s.[SpecAttributes] IS NULL OR ISJSON(s.[SpecAttributes]) = 0;

    SET @duplicateSamples = NULL;
    SELECT TOP (1) @duplicateSamples = [AttributesSignature]
    FROM (
        SELECT [AttributesSignature]
        FROM [SalesSku]
        WHERE [IsDeleted] = 0
        GROUP BY [AttributesSignature]
        HAVING COUNT(*) > 1
    ) AS d;
    SET @signatureDuplicates = @@ROWCOUNT;

    IF @signatureDuplicates > 0
    BEGIN
        SET @message = N'SalesSku.AttributesSignature 归一后存在重复值, 例如 ' + ISNULL(@duplicateSamples, N'(空)')
            + N'; 请先合并或删除重复 SalesSku 后重跑本脚本';
        THROW 50005, @message, 1;
    END;

    CREATE UNIQUE INDEX [UX_SalesSku_AttributesSignature] ON [SalesSku] ([AttributesSignature]) WHERE [IsDeleted] = 0;
END;

-- 4. 视图/存储过程定义里的历史 JSON 路径归一。
--    库里的 StockActionLogView 把 JSON_VALUE(SkuAttributes, '$.SPH') 写死在定义里, 数据键名
--    归一后这些定义会恒取到 NULL(DegreesType 全部变成 '-/-'), 所以这里把定义文本里的
--    $.SPH/$.CYL 一并改写成 $.Sph/$.Cyl。
DECLARE @moduleName nvarchar(776);
DECLARE @moduleDefinition nvarchar(max);
DECLARE @patchedDefinition nvarchar(max);
DECLARE @createAt int;
DECLARE @searchFrom int;
DECLARE @candidateAt int;
DECLARE @afterCreate nvarchar(64);
DECLARE @patchedModules int = 0;
DECLARE moduleCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT QUOTENAME(OBJECT_SCHEMA_NAME(m.[object_id])) + N'.' + QUOTENAME(OBJECT_NAME(m.[object_id]))
    FROM sys.sql_modules AS m
    INNER JOIN sys.objects AS o ON o.[object_id] = m.[object_id]
    WHERE o.[is_ms_shipped] = 0
        AND o.[type] IN (N'V', N'P', N'FN', N'IF', N'TF')
        AND (m.[definition] LIKE N'%$.SPH%' OR m.[definition] LIKE N'%$.CYL%');
OPEN moduleCursor;
FETCH NEXT FROM moduleCursor INTO @moduleName;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @moduleDefinition = OBJECT_DEFINITION(OBJECT_ID(@moduleName));
    -- 库默认排序规则多为 CI(如 Chinese_PRC_CI_AS), 此时 '$.SPH' = '$.Sph' 成立,
    -- REPLACE 和 <> 都会被大小写吞掉(替换"成功"但结果不变、比较"相等"而跳过), 必须显式用 CS 排序规则。
    SET @patchedDefinition = REPLACE(@moduleDefinition COLLATE Latin1_General_CS_AS, N'$.SPH', N'$.Sph');
    SET @patchedDefinition = REPLACE(@patchedDefinition COLLATE Latin1_General_CS_AS, N'$.CYL', N'$.Cyl');

    IF @patchedDefinition COLLATE Latin1_General_CS_AS <> @moduleDefinition COLLATE Latin1_General_CS_AS
    BEGIN
        -- 定义文本可能以注释开头, 所以不能直接取第一个 CREATE; 逐个往后找,
        -- 只认后面跟 VIEW/PROC/PROCEDURE/FUNCTION/TRIGGER 的那个(跳过注释里的字样)。
        SET @createAt = 0;
        SET @searchFrom = 1;
        WHILE @searchFrom > 0
        BEGIN
            SET @candidateAt = CHARINDEX(N'CREATE', @patchedDefinition, @searchFrom);
            IF @candidateAt = 0
                BREAK;

            SET @afterCreate = LTRIM(SUBSTRING(@patchedDefinition, @candidateAt + 6, 32));
            IF @afterCreate LIKE N'VIEW%' OR @afterCreate LIKE N'PROC%'
                OR @afterCreate LIKE N'FUNCTION%' OR @afterCreate LIKE N'TRIGGER%'
            BEGIN
                SET @createAt = @candidateAt;
                BREAK;
            END;

            SET @searchFrom = @candidateAt + 6;
        END;

        IF @createAt > 0
        BEGIN
            -- ALTER 必须是批内第一条语句, 所以走 sp_executesql 单独成批。
            SET @patchedDefinition = STUFF(@patchedDefinition, @createAt, 6, N'ALTER');
            EXEC sp_executesql @patchedDefinition;
            SET @patchedModules = @patchedModules + 1;
        END;
    END;

    FETCH NEXT FROM moduleCursor INTO @moduleName;
END
CLOSE moduleCursor;
DEALLOCATE moduleCursor;
PRINT N'06: 视图/存储过程定义中历史 JSON 路径改写数量 = ' + CONVERT(nvarchar(20), @patchedModules);

-- 5. 依赖这两个表的视图刷新元数据(列宽变了), 避免遗留视图报『架构已更改』。
DECLARE @viewName nvarchar(776);
DECLARE viewCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT DISTINCT QUOTENAME(OBJECT_SCHEMA_NAME(d.referencing_id)) + N'.' + QUOTENAME(OBJECT_NAME(d.referencing_id))
    FROM sys.sql_expression_dependencies AS d
    WHERE d.referenced_id IN (OBJECT_ID(N'[Sku]'), OBJECT_ID(N'[SalesSku]'))
        AND OBJECTPROPERTY(d.referencing_id, 'IsView') = 1;
OPEN viewCursor;
FETCH NEXT FROM viewCursor INTO @viewName;
WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC sp_refreshview @viewName;
    FETCH NEXT FROM viewCursor INTO @viewName;
END
CLOSE viewCursor;
DEALLOCATE viewCursor;

COMMIT TRANSACTION;

-- 6. 收尾核对: 仍有历史键的表会列出来, 结果为空表示归一完成。
DECLARE @verify TABLE ([TableName] sysname NOT NULL, [ColumnName] sysname NOT NULL, [RemainingRows] int NOT NULL);
DECLARE verifyCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT [TableName], [ColumnName]
    FROM @targets
    WHERE OBJECT_ID([TableName], N'U') IS NOT NULL
        AND COL_LENGTH([TableName], [ColumnName]) IS NOT NULL;
OPEN verifyCursor;
FETCH NEXT FROM verifyCursor INTO @tableName, @columnName;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'SELECT @bad = COUNT(*) FROM {T} WHERE ISJSON({C}) = 1 AND '
        + N'(JSON_VALUE({C}, ''$.SPH'') IS NOT NULL OR JSON_VALUE({C}, ''$.CYL'') IS NOT NULL)';
    SET @sql = REPLACE(REPLACE(@sql, N'{T}', QUOTENAME(@tableName)), N'{C}', QUOTENAME(@columnName));
    SET @badRows = 0;
    EXEC sp_executesql @sql, N'@bad int OUTPUT', @bad = @badRows OUTPUT;
    IF @badRows > 0
        INSERT INTO @verify ([TableName], [ColumnName], [RemainingRows]) VALUES (@tableName, @columnName, @badRows);
    FETCH NEXT FROM verifyCursor INTO @tableName, @columnName;
END
CLOSE verifyCursor;
DEALLOCATE verifyCursor;

SELECT [TableName], [ColumnName], [RemainingRows] FROM @verify;

-- 6.1 核对 Attribute.Code: 结果为空表示归一完成。
IF OBJECT_ID(N'[Attribute]', N'U') IS NOT NULL
    SELECT [ProductType], [Scope], [Code]
    FROM [Attribute]
    WHERE [Code] COLLATE Latin1_General_CS_AS IN (N'SPH' COLLATE Latin1_General_CS_AS, N'CYL' COLLATE Latin1_General_CS_AS);
