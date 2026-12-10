CREATE PROCEDURE sp_CancelSalesOrder
    @OrderID INT,
    @ProcessedByUserID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM SalesOrders WHERE OrderID = @OrderID)
    BEGIN
        RAISERROR('Order failed: Order does not exist.', 16, 1);
        RETURN;
    END

    UPDATE SalesOrders
    SET Status = 'Cancelled'
    WHERE OrderID = @OrderID
      AND Status = 'Pending';

    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Order failed: Only pending orders can be cancelled.', 16, 1);
    END
END
GO
