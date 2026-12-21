/* =====================================================================
   11 / 202612210000 删除「成品备货申请 / 半成品备货申请 / 销售预估」菜单与权限
   说明: 三个模块的实体、命令、查询、接口与前端页面均已删除,
         对应 App 表中的菜单(App)与操作权限(Resource)也要一并清理,
         否则侧边栏仍会显示这三个菜单, 点击后前端匹配不到路由。
   幂等: 按 License / Name / Path 匹配, 重复执行不会多删。
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- 先删资源(操作权限), 再删菜单, 最后删分组
DELETE FROM [dbo].[App]
WHERE [License] LIKE N'System_SalesForecast[_]%'
   OR [License] LIKE N'System_SemiProductRequisition[_]%'
   OR [License] LIKE N'System_EndProductRequisition[_]%';
PRINT N'11: 已删除资源(操作权限) ' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 条';

DELETE FROM [dbo].[App]
WHERE [Name] IN (N'distribution_sales-forecast', N'distribution_sales-forecast-detail',
                 N'distribution_semi-product-requisition', N'distribution_semi-product-requisition-detail',
                 N'distribution_end-product-requisition', N'distribution_end-product-requisition-detail');
PRINT N'11: 已删除菜单 ' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 条';

-- 分组 distribution 下已无子菜单时一并删除
IF NOT EXISTS (SELECT 1 FROM [dbo].[App] WHERE [ParentId] = (SELECT [Id] FROM [dbo].[App] WHERE [Name] = N'distribution' AND [Path] = N'/Distribution'))
BEGIN
    DELETE FROM [dbo].[App] WHERE [Name] = N'distribution' AND [Path] = N'/Distribution';
    PRINT N'11: 已删除分组 distribution ' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 条';
END;

COMMIT TRANSACTION;