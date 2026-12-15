CREATE PROCEDURE sp_GenerateSalesReport
    @StartDate DATETIME2,
    @EndDate DATETIME2,
    @ProcessedByUserID INT = NULL
AS
BEGIN
    SET @EndDate = DATEADD(ms, -3, DATEADD(dd, 1, @EndDate));

    SELECT
        S.SaleID,
        S.SaleDate,
        LTRIM(RTRIM(U.FirstName + ' ' + U.LastName)) AS ProcessedBy,
        LTRIM(RTRIM(ISNULL(C.FirstName + ' ' + C.LastName, 'Walk-In Customer'))) AS CustomerName,
        P.ProductName,
        PV.Size + ', ' + PV.Color AS VariantDetails,
        CAT.CategoryName AS Category,
        PV.SKU,
        PV.UnitOfMeasure, PV.ContentUnit, PV.UnitsPerPackage, PV.SellingUnit,
        SI.Quantity,
        SI.UnitPrice,
        SI.Discount,

        SI.SubTotal AS Revenue,
        (PV.CostPrice * SI.Quantity) AS COGS,
        (SI.SubTotal - (PV.CostPrice * SI.Quantity)) AS GrossProfit,

        S.TaxRate,
        S.TaxAmount,
        S.TotalAmount
    FROM
        Sales S
    INNER JOIN
        SalesItems SI ON S.SaleID = SI.SaleID
    INNER JOIN
        ProductVariants PV ON SI.VariantID = PV.VariantID
    INNER JOIN
        Products P ON PV.ProductID = P.ProductID
    INNER JOIN
        Categories CAT ON P.CategoryID = CAT.CategoryID
    INNER JOIN
        Users U ON S.ProcessedByUserID = U.UserID
    LEFT JOIN
        Customers C ON S.CustomerID = C.CustomerID
    WHERE
        NOT EXISTS (SELECT 1 FROM SalesReturns R WHERE R.SaleID = S.SaleID AND R.IsVoid = 1)
        AND S.SaleDate >= @StartDate
        AND S.SaleDate <= @EndDate
        AND (@ProcessedByUserID IS NULL OR S.ProcessedByUserID = @ProcessedByUserID)
    ORDER BY
        S.SaleDate DESC, S.SaleID, SI.SaleItemID;

END;
GO
