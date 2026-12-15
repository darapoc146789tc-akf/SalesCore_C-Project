CREATE PROCEDURE sp_GetProductVariantsByProductID
    @ProductID INT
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
        PV.Status
    FROM
        ProductVariants PV
    WHERE
        PV.ProductID = @ProductID
END
GO