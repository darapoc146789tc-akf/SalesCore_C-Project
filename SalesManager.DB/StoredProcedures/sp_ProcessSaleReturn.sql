CREATE PROCEDURE sp_ProcessSaleReturn
(
    @SaleID INT,
    @ProcessedByUserID INT,
    @RefundMethod VARCHAR(20),
    @Reason NVARCHAR(200),
    @ReturnItems udt_SaleReturnItemType READONLY,
    @IsVoid BIT = 0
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

    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @ProcessedByUserID AND Role IN ('Admin', 'Manager'))
    BEGIN
        RAISERROR('Return failed: An administrator or manager is required.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    BEGIN TRY
        -- Serialize competing refunds and voids before reading returned quantities.
        DECLARE @OriginalMethod VARCHAR(20);
        SELECT @OriginalMethod = PaymentMethod FROM Sales WITH (UPDLOCK, HOLDLOCK) WHERE SaleID = @SaleID;
        IF @IsVoid = 1 AND (@OriginalMethod <> @RefundMethod
            OR EXISTS (SELECT 1 FROM SalesReturns WHERE SaleID = @SaleID)
            OR EXISTS (SELECT SaleItemID, Quantity FROM SalesItems WHERE SaleID = @SaleID
                       EXCEPT SELECT SaleItemID, Quantity FROM @ReturnItems))
            RAISERROR('Only an untouched, complete sale can be voided using its original payment method.', 16, 1);

        DECLARE @Returnable TABLE
        (
            SaleItemID INT PRIMARY KEY,
            VariantID INT NOT NULL,
            SoldQuantity INT NOT NULL,
            ReturnedQuantity INT NOT NULL,
            ReturnedNet DECIMAL(10, 2) NOT NULL,
            LineRefund DECIMAL(10, 2) NULL,
            UnitPrice DECIMAL(10, 2) NOT NULL,
            SubTotal DECIMAL(10, 2) NOT NULL
        );

        INSERT INTO @Returnable (SaleItemID, VariantID, SoldQuantity, ReturnedQuantity, ReturnedNet, UnitPrice, SubTotal)
        SELECT
            SI.SaleItemID,
            SI.VariantID,
            SI.Quantity,
            ISNULL(SUM(RI.Quantity), 0),
            ISNULL(SUM(RI.RefundAmount), 0),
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

        -- Round cumulative entitlements, then subtract amounts already paid.
        -- Splitting a discounted line across receipts must not create or lose centavos.
        UPDATE R SET LineRefund = ROUND(R.SubTotal * (R.ReturnedQuantity + Q.Quantity) / R.SoldQuantity, 2) - R.ReturnedNet
        FROM @Returnable R JOIN @ReturnItems Q ON Q.SaleItemID = R.SaleItemID;

        DECLARE @CumulativeNet DECIMAL(10, 2) =
            (SELECT SUM(ReturnedNet + ISNULL(LineRefund, 0)) FROM @Returnable);
        DECLARE @AlreadyPaid DECIMAL(10, 2) =
            (SELECT ISNULL(SUM(RefundAmount), 0) FROM SalesReturns WHERE SaleID = @SaleID);
        DECLARE @RefundAmount DECIMAL(10, 2);
        SELECT @RefundAmount = @CumulativeNet + ROUND(@CumulativeNet * TaxRate, 2) - @AlreadyPaid
        FROM Sales WHERE SaleID = @SaleID;

        INSERT INTO SalesReturns (SaleID, ProcessedByUserID, RefundAmount, RefundMethod, Reason, IsVoid)
        VALUES (@SaleID, @ProcessedByUserID, @RefundAmount, @RefundMethod, LTRIM(RTRIM(@Reason)), @IsVoid);

        DECLARE @ReturnID INT = SCOPE_IDENTITY();

        INSERT INTO SalesReturnItems (ReturnID, SaleItemID, VariantID, Quantity, UnitPrice, RefundAmount)
        SELECT
            @ReturnID,
            R.SaleItemID,
            R.VariantID,
            RQ.Quantity,
            R.UnitPrice,
            R.LineRefund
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
            CASE WHEN @IsVoid = 1 THEN 'Void of sale ' ELSE 'Customer return for sale ' END + CAST(@SaleID AS VARCHAR(20)) + '.'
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
