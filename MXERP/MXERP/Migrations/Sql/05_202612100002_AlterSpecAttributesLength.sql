/* =====================================================================
   05 / 202612100002 关键属性 JSON 列宽改为 500
   执行顺序: 05(依赖 03 已把列改名为 SpecAttributes)
   幂等: 列不存在跳过; 有超长数据会直接报错, 需先清理
   ===================================================================== */
SET NOCOUNT ON;

IF OBJECT_ID(N'[Sku]', N'U') IS NOT NULL AND COL_LENGTH(N'[Sku]', N'SpecAttributes') IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM [Sku] WHERE DATALENGTH([SpecAttributes]) > 1000)
        THROW 50001, N'Sku.SpecAttributes 存在超过500字符的数据, 请先清理', 1;
    ALTER TABLE [Sku] ALTER COLUMN [SpecAttributes] nvarchar(500) NULL;
END;

IF OBJECT_ID(N'[SalesSku]', N'U') IS NOT NULL AND COL_LENGTH(N'[SalesSku]', N'SpecAttributes') IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM [SalesSku] WHERE DATALENGTH([SpecAttributes]) > 1000)
        THROW 50002, N'SalesSku.SpecAttributes 存在超过500字符的数据, 请先清理', 1;
    ALTER TABLE [SalesSku] ALTER COLUMN [SpecAttributes] nvarchar(500) NULL;
END;
