CREATE PROCEDURE sp_GetSalesReturns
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
        R.ReturnID,
        'RET-' + RIGHT('000000' + CAST(R.ReturnID AS VARCHAR(10)), 6) AS ReturnNumber,
        R.ReturnDate,
        R.SaleID,
        'INV-' + RIGHT('000000' + CAST(R.SaleID AS VARCHAR(10)), 6) AS InvoiceNumber,
        ISNULL(LTRIM(RTRIM(C.FirstName + ' ' + C.LastName)), 'Walk-In Customer') AS CustomerName,
        LTRIM(RTRIM(U.FirstName + ' ' + U.LastName)) AS ProcessedBy,
        R.RefundAmount,
        R.RefundMethod,
        CASE WHEN R.IsVoid = 1 THEN N'VOID: ' ELSE N'' END + R.Reason AS Reason,
        ISNULL((SELECT SUM(RI.Quantity) FROM SalesReturnItems RI WHERE RI.ReturnID = R.ReturnID), 0) AS ItemCount
    FROM
        SalesReturns R
    INNER JOIN
        Sales S ON R.SaleID = S.SaleID
    INNER JOIN
        Users U ON R.ProcessedByUserID = U.UserID
    LEFT JOIN
        Customers C ON S.CustomerID = C.CustomerID
    WHERE
        (@StartDate IS NULL OR R.ReturnDate >= @StartDate)
        AND (@AdjustedEndDate IS NULL OR R.ReturnDate < @AdjustedEndDate)
        AND (@ProcessedByUserID IS NULL OR S.ProcessedByUserID = @ProcessedByUserID)
        AND
        (
            @SearchTerm IS NULL
            OR LTRIM(RTRIM(@SearchTerm)) = ''
            OR CONCAT('RET-', FORMAT(R.ReturnID, '000000')) LIKE '%' + LTRIM(RTRIM(@SearchTerm)) + '%'
            OR CAST(R.ReturnID AS VARCHAR(20)) LIKE '%' + LTRIM(RTRIM(@SearchTerm)) + '%'
            OR CAST(R.SaleID AS VARCHAR(20)) LIKE '%' + LTRIM(RTRIM(@SearchTerm)) + '%'
            OR ('INV-' + RIGHT('000000' + CAST(R.SaleID AS VARCHAR(10)), 6)) LIKE '%' + LTRIM(RTRIM(@SearchTerm)) + '%'
            OR ISNULL(C.FirstName + ' ' + C.LastName, '') LIKE '%' + LTRIM(RTRIM(@SearchTerm)) + '%'
        )
    ORDER BY
        R.ReturnDate DESC,
        R.ReturnID DESC;
END
GO
