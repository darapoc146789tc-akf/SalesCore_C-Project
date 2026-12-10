CREATE PROCEDURE sp_GetSalesOrders
    @CreatedByUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        O.OrderID,
        O.OrderDate,
        LTRIM(RTRIM(C.FirstName + ' ' + C.LastName)) AS CustomerName,
        LTRIM(RTRIM(U.FirstName + ' ' + U.LastName)) AS CreatedBy,
        O.Status,
        O.TotalAmount,
        O.TaxAmount,
        O.SaleID,
        (SELECT COUNT(*) FROM SalesOrderItems OI WHERE OI.OrderID = O.OrderID) AS ItemCount
    FROM
        SalesOrders O
    INNER JOIN
        Customers C ON O.CustomerID = C.CustomerID
    INNER JOIN
        Users U ON O.CreatedByUserID = U.UserID
    WHERE
        (@CreatedByUserID IS NULL OR O.CreatedByUserID = @CreatedByUserID)
    ORDER BY
        CASE WHEN O.Status = 'Pending' THEN 0 ELSE 1 END,
        O.OrderDate DESC,
        O.OrderID DESC;
END
GO
