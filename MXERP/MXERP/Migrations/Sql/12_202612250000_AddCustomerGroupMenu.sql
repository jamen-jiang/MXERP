/* =====================================================================
   12 / 202612250000 添加「客户分组」菜单
   说明: 新增客户分组管理页面 basic-data_customer-group 的 App 菜单记录。
   幂等: 按 Name 匹配, 已存在时跳过。
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM [dbo].[App] WHERE [Name] = N'basic-data_customer-group')
BEGIN
    INSERT INTO [dbo].[App]
        ([Level], [ParentId], [Type], [Name], [Path], [Component], [Redirect], [License], [Title], [Icon],
         [IsKeepAlive], [IsMultiTab], [IsHide], [Sort], [Remark], [CreatorId], [Creator], [CreationTime],
         [LastModifierId], [LastModifier], [LastModificationTime], [IsDeleted], [FixedIndexInTab], [I18nKey])
    VALUES
        (N'2', 2, N'App', N'basic-data_customer-group', N'/basic-data/customer-group', N'view.basic-data_customer-group',
         NULL, NULL, N'客户分组', N'fluent:people-team-24-filled', 1, 0, 0, 1600, NULL, 1, N'超级管理员', GETDATE(),
         1, N'超级管理员', GETDATE(), 0, NULL, N'route.basic-data_customer-group');
    PRINT N'12: 已添加客户分组菜单 1 条';
END;

COMMIT TRANSACTION;
