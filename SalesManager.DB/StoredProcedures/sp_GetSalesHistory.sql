CREATE PROCEDURE sp_GetSalesHistory
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL,
    @SearchTerm VARCHAR(100) = NULL,
    @ProcessedByUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AdjustedEndDate DATETIME2 = NULL;
    IF @EndDate IS NOT NULL
    BEGIN
        SET @AdjustedEndDate = DATEADD(day, 1, CAST(@EndDate AS DATE));
    END

    SELECT
        S.SaleID,
        'INV-' + RIGHT('000000' + CAST(S.SaleID AS VARCHAR(10)), 6) AS InvoiceNumber,
        S.SaleDate,
        ISNULL(LTRIM(RTRIM(C.FirstName + ' ' + C.LastName)), 'Walk-In Customer') AS CustomerName,
        LTRIM(RTRIM(U.FirstName + ' ' + U.LastName)) AS Cashier,
        S.PaymentMethod,
        S.PaymentAmount,
        S.ChangeDue,
        S.TotalAmount,
        S.TaxRate,
        S.TaxAmount,
        ISNULL((SELECT SUM(SI.Quantity) FROM SalesItems SI WHERE SI.SaleID = S.SaleID), 0) AS ItemCount,
        ISNULL(RF.RefundedAmount, 0.00) AS RefundedAmount,
        CASE
            WHEN RF.IsVoid = 1 THEN 'Voided'
            WHEN RF.RefundedAmount >= S.TotalAmount THEN 'Refunded'
            WHEN ISNULL(RF.RefundedAmount, 0.00) > 0.00 THEN 'Partially Refunded'
            ELSE 'Completed'
        END AS Status
    FROM
        Sales S
    INNER JOIN
        Users U ON S.ProcessedByUserID = U.UserID
    LEFT JOIN
        Customers C ON S.CustomerID = C.CustomerID
    OUTER APPLY
    (
        SELECT SUM(R.RefundAmount) AS RefundedAmount, MAX(CAST(R.IsVoid AS INT)) AS IsVoid
        FROM SalesReturns R
        WHERE R.SaleID = S.SaleID
    ) RF
    WHERE
        (@StartDate IS NULL OR S.SaleDate >= @StartDate)
        AND (@AdjustedEndDate IS NULL OR S.SaleDate < @AdjustedEndDate)
        AND (@ProcessedByUserID IS NULL OR S.ProcessedByUserID = @ProcessedByUserID)
        AND
        (
            @SearchTerm IS NULL
            OR LTRIM(RTRIM(@SearchTerm)) = ''
            OR CAST(S.SaleID AS VARCHAR(20)) LIKE '%' + LTRIM(RTRIM(@SearchTerm)) + '%'
            OR ('INV-' + RIGHT('000000' + CAST(S.SaleID AS VARCHAR(10)), 6)) LIKE '%' + LTRIM(RTRIM(@SearchTerm)) + '%'
            OR ISNULL(C.FirstName + ' ' + C.LastName, '') LIKE '%' + LTRIM(RTRIM(@SearchTerm)) + '%'
            OR U.FirstName + ' ' + U.LastName LIKE '%' + LTRIM(RTRIM(@SearchTerm)) + '%'
        )
    ORDER BY
        S.SaleDate DESC,
        S.SaleID DESC;
END
GO
