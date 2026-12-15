CREATE PROCEDURE sp_GetProductVariantByID
    @VariantID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PV.VariantID,
        PV.ProductID,
        PV.SKU,
        PV.UnitOfMeasure, PV.ContentUnit, PV.UnitsPerPackage, PV.SellingUnit,
        PV.Size,
        PV.Color,
        PV.CostPrice,
        PV.SellingPrice,
        PV.StockQuantity,
        PV.ReorderLevel,
        CAST(CASE WHEN PV.StockQuantity > 0
            OR EXISTS (SELECT 1 FROM Inventory WHERE VariantID = PV.VariantID)
            OR EXISTS (SELECT 1 FROM SalesItems WHERE VariantID = PV.VariantID)
            OR EXISTS (SELECT 1 FROM SalesOrderItems WHERE VariantID = PV.VariantID)
            THEN 1 ELSE 0 END AS BIT) AS UnitLocked,
        PV.Status
    FROM
        ProductVariants PV
    WHERE
        PV.VariantID = @VariantID
END
GO