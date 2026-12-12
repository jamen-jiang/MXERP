/* =====================================================================
   09 / 202612120002 Job 移除冗余启用状态 IsEnable
   说明: JobId 有值即启用，null 即停止，启用状态只保存一份。
   数据: IsEnable=0 时清空异常残留的 JobId；IsEnable=1 且 JobId=null
         的旧行按停止处理，重新开始任务即可生成新的调度实例。
   幂等: IsEnable 已删除时跳过；执行顺序在 08 之后。
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.Job', N'U') IS NULL
    THROW 50001, N'09: 缺少 dbo.Job 表。', 1;

IF COL_LENGTH(N'dbo.Job', N'IsEnable') IS NULL
BEGIN
    PRINT N'09: dbo.Job.IsEnable 已不存在，跳过。';
    RETURN;
END;

UPDATE [dbo].[Job]
SET [JobId] = NULL
WHERE [IsEnable] = 0
  AND [JobId] IS NOT NULL;

DECLARE @defaultConstraint sysname;
SELECT @defaultConstraint = dc.[name]
FROM [sys].[default_constraints] AS dc
INNER JOIN [sys].[columns] AS c
    ON c.[object_id] = dc.[parent_object_id]
   AND c.[column_id] = dc.[parent_column_id]
WHERE dc.[parent_object_id] = OBJECT_ID(N'dbo.Job')
  AND c.[name] = N'IsEnable';

IF @defaultConstraint IS NOT NULL
BEGIN
    DECLARE @sql nvarchar(max) =
        N'ALTER TABLE [dbo].[Job] DROP CONSTRAINT ' + QUOTENAME(@defaultConstraint) + N';';
    EXEC [sys].[sp_executesql] @sql;
END;

ALTER TABLE [dbo].[Job] DROP COLUMN [IsEnable];
PRINT N'09: dbo.Job.IsEnable 已删除。';
