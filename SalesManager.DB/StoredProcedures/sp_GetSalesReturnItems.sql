CREATE PROCEDURE sp_GetSalesReturnItems
    @ReturnID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RI.ReturnItemID,
        RI.SaleItemID,
        P.ProductName,
        PV.SKU,
        PV.UnitOfMeasure, PV.ContentUnit, PV.UnitsPerPackage, PV.SellingUnit,
        PV.Size + ', ' + PV.Color AS VariantDetails,
        RI.Quantity,
        RI.UnitPrice,
        RI.RefundAmount
    FROM
        SalesReturnItems RI
    INNER JOIN
        ProductVariants PV ON RI.VariantID = PV.VariantID
    INNER JOIN
        Products P ON PV.ProductID = P.ProductID
    WHERE
        RI.ReturnID = @ReturnID
    ORDER BY
        RI.ReturnItemID;
END
GO
