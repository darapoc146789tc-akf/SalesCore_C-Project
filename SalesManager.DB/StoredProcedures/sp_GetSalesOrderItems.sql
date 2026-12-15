CREATE PROCEDURE sp_GetSalesOrderItems
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        OI.OrderItemID,
        P.ProductName,
        PV.SKU,
        PV.UnitOfMeasure, PV.ContentUnit, PV.UnitsPerPackage, PV.SellingUnit,
        PV.Size + ', ' + PV.Color AS VariantDetails,
        OI.VariantID,
        OI.Quantity,
        OI.UnitPrice,
        OI.Discount,
        OI.SubTotal
    FROM
        SalesOrderItems OI
    INNER JOIN
        ProductVariants PV ON OI.VariantID = PV.VariantID
    INNER JOIN
        Products P ON PV.ProductID = P.ProductID
    WHERE
        OI.OrderID = @OrderID
    ORDER BY
        OI.OrderItemID;
END
GO
