CREATE PROCEDURE sp_GetSaleDetails
    @SaleID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        S.SaleID,
        'INV-' + RIGHT('000000' + CAST(S.SaleID AS VARCHAR(10)), 6) AS InvoiceNumber,
        S.SaleDate,
        CAST(CASE WHEN EXISTS (SELECT 1 FROM SalesReturns WHERE SaleID = S.SaleID AND IsVoid = 1) THEN 1 ELSE 0 END AS BIT) AS IsVoid,
        S.CustomerID,
        ISNULL(LTRIM(RTRIM(C.FirstName + ' ' + C.LastName)), 'Walk-In Customer') AS CustomerName,
        LTRIM(RTRIM(U.FirstName + ' ' + U.LastName)) AS Cashier,
        S.PaymentMethod,
        S.PaymentAmount,
        S.ChangeDue,
        S.TotalAmount,
        S.TaxRate,
        S.TaxAmount,
        ISNULL((SELECT SUM(SI.SubTotal) FROM SalesItems SI WHERE SI.SaleID = S.SaleID), 0.00) AS Subtotal,
        ISNULL((SELECT SUM(SI.Discount) FROM SalesItems SI WHERE SI.SaleID = S.SaleID), 0.00) AS TotalDiscount,
        ISNULL((SELECT SUM(R.RefundAmount) FROM SalesReturns R WHERE R.SaleID = S.SaleID), 0.00) AS RefundedAmount
    FROM
        Sales S
    INNER JOIN
        Users U ON S.ProcessedByUserID = U.UserID
    LEFT JOIN
        Customers C ON S.CustomerID = C.CustomerID
    WHERE
        S.SaleID = @SaleID;

    SELECT
        SI.SaleItemID,
        P.ProductName,
        PV.SKU,
        PV.UnitOfMeasure, PV.ContentUnit, PV.UnitsPerPackage, PV.SellingUnit,
        PV.Size + ', ' + PV.Color AS VariantDetails,
        SI.VariantID,
        SI.Quantity,
        SI.UnitPrice,
        SI.Discount,
        SI.SubTotal,
        ISNULL(RX.ReturnedQuantity, 0) AS RefundedQuantity,
        ISNULL(RX.ReturnedNet, 0) AS RefundedNet,
        SI.Quantity - ISNULL(RX.ReturnedQuantity, 0) AS ReturnableQuantity
    FROM
        SalesItems SI
    INNER JOIN
        ProductVariants PV ON SI.VariantID = PV.VariantID
    INNER JOIN
        Products P ON PV.ProductID = P.ProductID
    OUTER APPLY
    (
        SELECT SUM(RI.Quantity) AS ReturnedQuantity, SUM(RI.RefundAmount) AS ReturnedNet
        FROM SalesReturnItems RI
        WHERE RI.SaleItemID = SI.SaleItemID
    ) RX
    WHERE
        SI.SaleID = @SaleID
    ORDER BY
        SI.SaleItemID;
END
GO
