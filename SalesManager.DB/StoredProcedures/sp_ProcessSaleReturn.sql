CREATE PROCEDURE sp_ProcessSaleReturn
(
    @SaleID INT,
    @ProcessedByUserID INT,
    @RefundMethod VARCHAR(20),
    @Reason NVARCHAR(200),
    @ReturnItems udt_SaleReturnItemType READONLY
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @RefundMethod IS NULL OR @RefundMethod NOT IN ('Cash', 'Card', 'GCash', 'Bank Transfer')
    BEGIN
        RAISERROR('Return failed: Invalid refund method.', 16, 1);
        RETURN;
    END

    IF @Reason IS NULL OR LTRIM(RTRIM(@Reason)) = ''
    BEGIN
        RAISERROR('Return failed: Please provide a reason for the return.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM @ReturnItems)
    BEGIN
        RAISERROR('Return failed: No items were selected for return.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM @ReturnItems WHERE Quantity <= 0)
    BEGIN
        RAISERROR('Return failed: Return quantity must be positive.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT SaleItemID FROM @ReturnItems GROUP BY SaleItemID HAVING COUNT(*) > 1)
    BEGIN
        RAISERROR('Return failed: Duplicate sale items in the return.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Sales WHERE SaleID = @SaleID)
    BEGIN
        RAISERROR('Return failed: Sale does not exist.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @ProcessedByUserID)
    BEGIN
        RAISERROR('Return failed: User does not exist.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @Returnable TABLE
        (
            SaleItemID INT PRIMARY KEY,
            VariantID INT NOT NULL,
            SoldQuantity INT NOT NULL,
            ReturnedQuantity INT NOT NULL,
            UnitPrice DECIMAL(10, 2) NOT NULL,
            SubTotal DECIMAL(10, 2) NOT NULL
        );

        INSERT INTO @Returnable (SaleItemID, VariantID, SoldQuantity, ReturnedQuantity, UnitPrice, SubTotal)
        SELECT
            SI.SaleItemID,
            SI.VariantID,
            SI.Quantity,
            ISNULL(SUM(RI.Quantity), 0),
            SI.UnitPrice,
            SI.SubTotal
        FROM
            SalesItems SI
        LEFT JOIN
            SalesReturnItems RI ON RI.SaleItemID = SI.SaleItemID
        WHERE
            SI.SaleID = @SaleID
        GROUP BY
            SI.SaleItemID, SI.VariantID, SI.Quantity, SI.UnitPrice, SI.SubTotal;

        IF EXISTS
        (
            SELECT 1
            FROM @ReturnItems RQ
            LEFT JOIN @Returnable R ON RQ.SaleItemID = R.SaleItemID
            WHERE R.SaleItemID IS NULL
               OR RQ.Quantity > (R.SoldQuantity - R.ReturnedQuantity)
        )
        BEGIN
            RAISERROR('Return failed: One or more items are not part of this sale or exceed the returnable quantity.', 16, 1);
        END

        DECLARE @NetRefund DECIMAL(10, 2) = 0.00;

        SELECT
            @NetRefund = SUM(ROUND(CAST(R.SubTotal AS DECIMAL(18, 4)) * RQ.Quantity / R.SoldQuantity, 2))
        FROM
            @ReturnItems RQ
        INNER JOIN
            @Returnable R ON RQ.SaleItemID = R.SaleItemID;

        DECLARE @TaxRate DECIMAL(5, 4) = (SELECT TaxRate FROM Sales WHERE SaleID = @SaleID);
        DECLARE @RefundTax DECIMAL(10, 2) = ROUND(@NetRefund * @TaxRate, 2);
        DECLARE @RefundAmount DECIMAL(10, 2) = @NetRefund + @RefundTax;

        INSERT INTO SalesReturns (SaleID, ProcessedByUserID, RefundAmount, RefundMethod, Reason)
        VALUES (@SaleID, @ProcessedByUserID, @RefundAmount, @RefundMethod, LTRIM(RTRIM(@Reason)));

        DECLARE @ReturnID INT = SCOPE_IDENTITY();

        INSERT INTO SalesReturnItems (ReturnID, SaleItemID, VariantID, Quantity, UnitPrice, RefundAmount)
        SELECT
            @ReturnID,
            R.SaleItemID,
            R.VariantID,
            RQ.Quantity,
            R.UnitPrice,
            ROUND(CAST(R.SubTotal AS DECIMAL(18, 4)) * RQ.Quantity / R.SoldQuantity, 2)
        FROM
            @ReturnItems RQ
        INNER JOIN
            @Returnable R ON RQ.SaleItemID = R.SaleItemID;

        UPDATE PV
        SET PV.StockQuantity = PV.StockQuantity + RQ.Quantity
        FROM ProductVariants PV
        INNER JOIN @Returnable R ON PV.VariantID = R.VariantID
        INNER JOIN @ReturnItems RQ ON RQ.SaleItemID = R.SaleItemID;

        INSERT INTO Inventory (VariantID, QuantityChange, Reason, ProcessedByUserID, TransactionReferenceID, Notes)
        SELECT
            R.VariantID,
            RQ.Quantity,
            'Sale Return',
            @ProcessedByUserID,
            @ReturnID,
            'Customer return for sale ' + CAST(@SaleID AS VARCHAR(20)) + '.'
        FROM
            @ReturnItems RQ
        INNER JOIN
            @Returnable R ON RQ.SaleItemID = R.SaleItemID;

        COMMIT TRANSACTION;

        SELECT @ReturnID AS ReturnID, @RefundAmount AS RefundAmount;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO
