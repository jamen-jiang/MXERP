/* =====================================================================
   07 / 202612100004 属性列改名: SkuAttributes -> SpecAttributes
   背景: 领域里同一个值对象在 Sku/SalesSku 上叫 SpecAttributes, 在明细表上却叫
         SkuAttributes, C# 侧已统一改成 SpecAttributes, 这里把列名对齐。
   执行顺序: 必须在 06 之后(06 的归一目标是旧列名, 先归一 JSON 键再改名)。
   幂等: 旧列不存在或新列已存在时跳过。
   影响: 表 Stock / BulkOrderItemRange / EnterStockOrderItem / InventoryOrderItem /
         LeaveStockBatchItem / LeaveStockOrderItem / LeaveStockPlanItem /
         PurchaseBatchItem / PurchaseOrderItem / PurchasePlanItem;
         视图 StockActionLogView 的定义里写死了 SkuAttributes, 一并改写。
   注意: 不可逆; 执行前请备份上述表。
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

DECLARE @targets TABLE ([TableName] sysname NOT NULL);
INSERT INTO @targets ([TableName]) VALUES
    (N'Stock'),
    (N'BulkOrderItemRange'),
    (N'EnterStockOrderItem'),
    (N'InventoryOrderItem'),
    (N'LeaveStockBatchItem'),
    (N'LeaveStockOrderItem'),
    (N'LeaveStockPlanItem'),
    (N'PurchaseBatchItem'),
    (N'PurchaseOrderItem'),
    (N'PurchasePlanItem');

DECLARE @tableName sysname;
DECLARE @oldColumnName nvarchar(300);
DECLARE @renamed int = 0;
DECLARE @message nvarchar(2048);

BEGIN TRANSACTION;

-- 1. 列改名。sp_rename 会带着索引/统计一起走(索引列按 column_id 记录, 不需要重建)。
DECLARE tableCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT [TableName] FROM @targets WHERE OBJECT_ID([TableName], N'U') IS NOT NULL;
OPEN tableCursor;
FETCH NEXT FROM tableCursor INTO @tableName;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF COL_LENGTH(@tableName, N'SkuAttributes') IS NOT NULL
        AND COL_LENGTH(@tableName, N'SpecAttributes') IS NULL
    BEGIN
        -- EXEC 的参数不能直接写表达式, 先拼到变量里再传。
        SET @oldColumnName = N'[' + @tableName + N'].[SkuAttributes]';
        EXEC sp_rename @oldColumnName, N'SpecAttributes', N'COLUMN';
        SET @renamed = @renamed + 1;
    END;

    FETCH NEXT FROM tableCursor INTO @tableName;
END
CLOSE tableCursor;
DEALLOCATE tableCursor;
PRINT N'07: 列改名数量 = ' + CONVERT(nvarchar(20), @renamed);

-- 2. 视图/存储过程/函数/触发器定义里的旧列名归一。
--    库默认排序规则多为 CI(如 Chinese_PRC_CI_AS), 比较会被大小写吞掉, 显式用 CS 排序规则。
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
        AND o.[type] IN (N'V', N'P', N'FN', N'IF', N'TF', N'TR')
        AND m.[definition] COLLATE Latin1_General_CS_AS LIKE N'%SkuAttributes%';
OPEN moduleCursor;
FETCH NEXT FROM moduleCursor INTO @moduleName;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @moduleDefinition = OBJECT_DEFINITION(OBJECT_ID(@moduleName));
    SET @patchedDefinition = REPLACE(@moduleDefinition COLLATE Latin1_General_CS_AS, N'SkuAttributes', N'SpecAttributes');

    IF @patchedDefinition COLLATE Latin1_General_CS_AS <> @moduleDefinition COLLATE Latin1_General_CS_AS
    BEGIN
        -- 定义文本可能以注释开头, 不能直接取第一个 CREATE; 逐个往后找,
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
PRINT N'07: 视图/存储过程定义中旧列名改写数量 = ' + CONVERT(nvarchar(20), @patchedModules);

-- 3. 依赖这些表的视图刷新元数据(列名变了), 避免遗留视图报『列名无效』。
DECLARE @viewName nvarchar(776);
DECLARE viewCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT DISTINCT QUOTENAME(OBJECT_SCHEMA_NAME(d.referencing_id)) + N'.' + QUOTENAME(OBJECT_NAME(d.referencing_id))
    FROM sys.sql_expression_dependencies AS d
    WHERE OBJECTPROPERTY(d.referencing_id, 'IsView') = 1
        AND d.referenced_id IN (SELECT OBJECT_ID([TableName]) FROM @targets WHERE OBJECT_ID([TableName], N'U') IS NOT NULL);
OPEN viewCursor;
FETCH NEXT FROM viewCursor INTO @viewName;
WHILE @@FETCH_STATUS = 0
BEGIN
    BEGIN TRY
        EXEC sp_refreshview @viewName;
    END TRY
    BEGIN CATCH
        PRINT N'07: 视图刷新失败 ' + @viewName + N' -> ' + ERROR_MESSAGE();
    END CATCH;

    FETCH NEXT FROM viewCursor INTO @viewName;
END
CLOSE viewCursor;
DEALLOCATE viewCursor;

COMMIT TRANSACTION;

-- 4. 收尾核对: 仍叫 SkuAttributes 的列会列出来, 结果为空表示改名完成。
SELECT [SchemaName] = OBJECT_SCHEMA_NAME([object_id]), [TableName] = OBJECT_NAME([object_id]), [ColumnName] = [name]
FROM sys.columns
WHERE [name] COLLATE Latin1_General_CS_AS = N'SkuAttributes' COLLATE Latin1_General_CS_AS;

-- 4.1 核对仍有旧列名的模块定义: 结果为空表示改写完成。
SELECT [ObjectType] = o.[type_desc], [ObjectName] = OBJECT_SCHEMA_NAME(o.[object_id]) + N'.' + o.[name]
FROM sys.sql_modules AS m
INNER JOIN sys.objects AS o ON o.[object_id] = m.[object_id]
WHERE o.[is_ms_shipped] = 0
    AND m.[definition] COLLATE Latin1_General_CS_AS LIKE N'%SkuAttributes%';
