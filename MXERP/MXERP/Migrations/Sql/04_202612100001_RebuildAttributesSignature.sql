/* =====================================================================
   04 / 202612100001 特征值改为可读串并扩宽到 500
   执行顺序: 04(依赖 03 已把列改名为 SpecAttributes)
   说明: 新串形如 C025|CYL=-25|SPH=25 / C025|Add=0|Base=8|Diameter=14|EyeType=R,
         前缀取产品代码, 键名排序、空值不输出, 与 SpecAttributeVO.ToSignature 同口径。
   注意: 不可逆; 执行前请备份 Sku/SalesSku。
   ===================================================================== */
SET NOCOUNT ON;

IF OBJECT_ID(N'[Sku]') IS NULL OR OBJECT_ID(N'[SalesSku]') IS NULL
    RETURN;

-- 1. 唯一索引先卸掉: 回填过程中新旧值混存, 避免中途撞唯一键。
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Sku_AttributesSignature' AND object_id = OBJECT_ID(N'[Sku]'))
    DROP INDEX [UX_Sku_AttributesSignature] ON [Sku];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_SalesSku_AttributesSignature' AND object_id = OBJECT_ID(N'[SalesSku]'))
    DROP INDEX [UX_SalesSku_AttributesSignature] ON [SalesSku];

-- 2. 列宽 100 -> 500: 可读串最长约 300, 留足余量。
ALTER TABLE [Sku] ALTER COLUMN [AttributesSignature] nvarchar(500) NOT NULL;
ALTER TABLE [SalesSku] ALTER COLUMN [AttributesSignature] nvarchar(500) NOT NULL;

-- 3. 历史 MD5 回填: 与 SpecAttributeVO.ToSignature 同口径, 前缀取产品代码, 键名排序、空值不输出。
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

-- 4. 唯一索引重建: 500 个 nvarchar = 1000 字节, 在 1700 字节索引键上限内。
CREATE UNIQUE INDEX [UX_Sku_AttributesSignature] ON [Sku] ([AttributesSignature]) WHERE [IsDeleted] = 0;
CREATE UNIQUE INDEX [UX_SalesSku_AttributesSignature] ON [SalesSku] ([AttributesSignature]) WHERE [IsDeleted] = 0;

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
