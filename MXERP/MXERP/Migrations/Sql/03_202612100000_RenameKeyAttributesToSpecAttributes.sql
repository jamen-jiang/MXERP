/* =====================================================================
   03 / 202612100000 关键属性列改名: KeyAttributes -> SpecAttributes
   执行顺序: 03(必须在 04/05 之前)
   幂等: 旧列不存在或新列已存在时跳过
   ===================================================================== */
SET NOCOUNT ON;

IF OBJECT_ID(N'[Sku]', N'U') IS NOT NULL
    AND COL_LENGTH(N'[Sku]', N'KeyAttributes') IS NOT NULL
    AND COL_LENGTH(N'[Sku]', N'SpecAttributes') IS NULL
    EXEC sp_rename N'[Sku].[KeyAttributes]', N'SpecAttributes', N'COLUMN';

IF OBJECT_ID(N'[SalesSku]', N'U') IS NOT NULL
    AND COL_LENGTH(N'[SalesSku]', N'KeyAttributes') IS NOT NULL
    AND COL_LENGTH(N'[SalesSku]', N'SpecAttributes') IS NULL
    EXEC sp_rename N'[SalesSku].[KeyAttributes]', N'SpecAttributes', N'COLUMN';
