/* =====================================================================
   08 / 202612120001 Job 增加 Hangfire 周期任务标识 JobId
   说明: JobId 在启用任务时生成，停用或删除任务时清空；仅保存调度实例 ID，
         BeanName + MethodName 继续用于动态解析实际执行服务和方法。
   幂等: JobId 已存在时跳过。既有数据保持原值，重新开始任务即可补齐 JobId。
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.Job', N'U') IS NULL
BEGIN
    THROW 50000, N'08: dbo.Job 表不存在。', 1;
END;

IF COL_LENGTH(N'dbo.Job', N'JobId') IS NULL
BEGIN
    ALTER TABLE [dbo].[Job] ADD [JobId] nvarchar(32) NULL;
    PRINT N'08: dbo.Job.JobId 已添加。';
END
ELSE
BEGIN
    PRINT N'08: dbo.Job.JobId 已存在，跳过。';
END;
