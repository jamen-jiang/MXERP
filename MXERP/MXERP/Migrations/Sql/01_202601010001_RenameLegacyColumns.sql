/* =====================================================================
   01 / 202601010001 历史列名 -> 当前实体属性名 批量重命名
   执行顺序: 01(最先执行) / 目标库: mx_erp
   用法: 连到目标库后整段执行; 幂等(目标列已存在则跳过), 可重复执行
   覆盖: 审计六列 + 完成/取消/审核/提交/通过/打印/开始/结束/发送/处理 等业务时间与操作人列
   注意: 不用 SET XACT_ABORT ON, 否则某列改名失败会整体回滚
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT OFF;

-- 脚本自身不开启事务: 由执行者按需包裹, 避免改名失败时整体回滚。

DECLARE @map TABLE (OldName sysname NOT NULL PRIMARY KEY, NewName sysname NOT NULL);

INSERT INTO @map (OldName, NewName) VALUES
    (N'CreatedBy', N'CreatorId'),
    (N'CreatedByName', N'Creator'),
    (N'CreatedOn', N'CreationTime'),
    (N'UpdatedBy', N'LastModifierId'),
    (N'UpdatedByName', N'LastModifier'),
    (N'UpdatedOn', N'LastModificationTime'),
    (N'FinishedBy', N'FinisherId'),
    (N'FinishedByName', N'Finisher'),
    (N'FinishedOn', N'FinishedTime'),
    (N'CanceledBy', N'CancelerId'),
    (N'CanceledByName', N'Canceler'),
    (N'CanceledOn', N'CanceledTime'),
    (N'CheckedBy', N'CheckerId'),
    (N'CheckedByName', N'Checker'),
    (N'CheckedOn', N'CheckedTime'),
    (N'CommittedBy', N'CommitterId'),
    (N'CommittedByName', N'Committer'),
    (N'CommittedOn', N'CommittedTime'),
    (N'PassedBy', N'PasserId'),
    (N'PassedByName', N'Passer'),
    (N'PassedOn', N'PassedTime'),
    (N'PrintedBy', N'PrinterId'),
    (N'PrintedByName', N'Printer'),
    (N'PrintedOn', N'PrintedTime'),
    (N'StartedOn', N'StartedTime'),
    (N'EndedOn', N'EndedTime'),
    (N'SendedOn', N'SendedTime'),
    (N'HandlerName', N'Handler'),
    (N'HandledOn', N'HandledTime');

DECLARE @targets TABLE (SchemaName sysname, TableName sysname, OldName sysname, NewName sysname);

INSERT INTO @targets (SchemaName, TableName, OldName, NewName)
SELECT s.name, t.name, c.name, m.NewName
FROM sys.columns AS c
    JOIN sys.tables AS t ON t.object_id = c.object_id
    JOIN sys.schemas AS s ON s.schema_id = t.schema_id
    JOIN @map AS m ON m.OldName = c.name
WHERE t.is_ms_shipped = 0
    AND NOT EXISTS (SELECT 1 FROM sys.columns AS x WHERE x.object_id = c.object_id AND x.name = m.NewName);

DECLARE @schemaName sysname, @tableName sysname, @oldName sysname, @newName sysname;
DECLARE @qualified nvarchar(776), @sql nvarchar(max), @renamed int = 0, @failed int = 0;

DECLARE columnCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT SchemaName, TableName, OldName, NewName FROM @targets ORDER BY SchemaName, TableName, OldName;

OPEN columnCursor;
FETCH NEXT FROM columnCursor INTO @schemaName, @tableName, @oldName, @newName;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @qualified = QUOTENAME(@schemaName) + N'.' + QUOTENAME(@tableName) + N'.' + QUOTENAME(@oldName);
    SET @sql = N'EXEC sys.sp_rename N''' + REPLACE(@qualified, N'''', N'''''') + N''', N''' + REPLACE(@newName, N'''', N'''''') + N''', N''COLUMN'';';

    BEGIN TRY
        EXEC sys.sp_executesql @sql;
        SET @renamed += 1;
    END TRY
    BEGIN CATCH
        SET @failed += 1;
        PRINT N'重命名失败: ' + @qualified + N' -> ' + @newName + N' : ' + ERROR_MESSAGE();
    END CATCH

    FETCH NEXT FROM columnCursor INTO @schemaName, @tableName, @oldName, @newName;
END

CLOSE columnCursor;
DEALLOCATE columnCursor;

-- 索引名带旧列名的一并改名(如 IX_Spu_CreatedOn -> IX_Spu_CreationTime), 列改名不会连带改索引名
DECLARE @indexSchema sysname, @indexTable sysname, @indexName sysname, @newIndexName sysname, @qualifiedIndex nvarchar(776);
DECLARE @renamedIndexes int = 0, @failedIndexes int = 0;

DECLARE indexCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT DISTINCT s.name, t.name, i.name
    FROM sys.indexes AS i
        JOIN sys.tables AS t ON t.object_id = i.object_id
        JOIN sys.schemas AS s ON s.schema_id = t.schema_id
        JOIN @map AS m ON i.name LIKE N'%[_]' + m.OldName
    WHERE i.type > 0
      AND t.is_ms_shipped = 0
    ORDER BY s.name, t.name, i.name;

OPEN indexCursor;
FETCH NEXT FROM indexCursor INTO @indexSchema, @indexTable, @indexName;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- 取最长匹配的旧列名, 避免 CreatedBy 抢掉 CreatedByName
    SELECT TOP (1) @newIndexName = LEFT(@indexName, LEN(@indexName) - LEN(m.OldName)) + m.NewName
    FROM @map AS m
    WHERE @indexName LIKE N'%[_]' + m.OldName
    ORDER BY LEN(m.OldName) DESC;

    IF @newIndexName <> @indexName
    BEGIN
        SET @qualifiedIndex = QUOTENAME(@indexSchema) + N'.' + QUOTENAME(@indexTable) + N'.' + QUOTENAME(@indexName);

        BEGIN TRY
            EXEC sys.sp_rename @objname = @qualifiedIndex, @newname = @newIndexName, @objtype = N'INDEX';
            SET @renamedIndexes += 1;
        END TRY
        BEGIN CATCH
            SET @failedIndexes += 1;
            PRINT N'索引改名失败: ' + @qualifiedIndex + N' -> ' + @newIndexName + N' : ' + ERROR_MESSAGE();
        END CATCH
    END

    FETCH NEXT FROM indexCursor INTO @indexSchema, @indexTable, @indexName;
END

CLOSE indexCursor;
DEALLOCATE indexCursor;

SELECT @renamed AS RenamedColumns, @failed AS FailedColumns, @renamedIndexes AS RenamedIndexes, @failedIndexes AS FailedIndexes;

-- 核对: 仍然存在的旧列名(应为空)
SELECT m.OldName AS 旧列名, COUNT(*) AS 剩余表数
FROM sys.columns AS c
    JOIN sys.tables AS t ON t.object_id = c.object_id
    JOIN @map AS m ON m.OldName = c.name
WHERE t.is_ms_shipped = 0
GROUP BY m.OldName;



-- 后置: 视图刷新 + 仍引用旧列名的对象清单(改名后这些对象需要重建)
DECLARE @objectName nvarchar(776), @objectType char(2);
DECLARE @refreshed int = 0;

DECLARE objectCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT QUOTENAME(s.name) + N'.' + QUOTENAME(o.name), o.type
    FROM sys.objects AS o
        JOIN sys.schemas AS s ON s.schema_id = o.schema_id
    WHERE o.is_ms_shipped = 0
      AND o.type IN ('V', 'P', 'FN', 'IF', 'TF', 'TR')
      AND EXISTS (SELECT 1 FROM sys.sql_modules AS md WHERE md.object_id = o.object_id
                  AND EXISTS (SELECT 1 FROM @map AS mm WHERE md.definition LIKE N'%' + mm.OldName + N'%'))
    ORDER BY o.type, o.name;

OPEN objectCursor;
FETCH NEXT FROM objectCursor INTO @objectName, @objectType;

WHILE @@FETCH_STATUS = 0
BEGIN
    IF @objectType = 'V'
    BEGIN
        BEGIN TRY
            EXEC sys.sp_refreshview @objectName;
            SET @refreshed += 1;
            PRINT N'视图已刷新: ' + @objectName;
        END TRY
        BEGIN CATCH
            PRINT N'视图刷新失败(需要重建): ' + @objectName + N' -> ' + ERROR_MESSAGE();
        END CATCH
    END
    ELSE
        PRINT N'仍引用旧列名(需要重建): ' + @objectName;

    FETCH NEXT FROM objectCursor INTO @objectName, @objectType;
END

CLOSE objectCursor;
DEALLOCATE objectCursor;

SELECT @refreshed AS RefreshedViews;
