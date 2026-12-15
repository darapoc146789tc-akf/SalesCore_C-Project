CREATE PROCEDURE sp_CompleteSalesOrder
(
    @OrderID INT,
    @ProcessedByUserID INT,
    @PaymentAmount DECIMAL(10, 2) = NULL,
    @PaymentMethod VARCHAR(20) = 'Cash'
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @PaymentMethod IS NULL OR @PaymentMethod NOT IN ('Cash', 'Card', 'GCash', 'Bank Transfer')
    BEGIN
        RAISERROR('Order failed: Invalid payment method.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @Status VARCHAR(20);
        DECLARE @CustomerID INT;
        DECLARE @TaxRate DECIMAL(5, 4);
        DECLARE @StoredTotal DECIMAL(10, 2);

        SELECT
            @Status = O.Status,
            @CustomerID = O.CustomerID,
            @TaxRate = O.TaxRate,
            @StoredTotal = O.TotalAmount
        FROM
            SalesOrders O WITH (UPDLOCK, HOLDLOCK)
        WHERE
            O.OrderID = @OrderID;

        IF @Status IS NULL
        BEGIN
            RAISERROR('Order failed: Order does not exist.', 16, 1);
        END

        IF @Status <> 'Pending'
        BEGIN
            RAISERROR('Order failed: Only pending orders can be completed.', 16, 1);
        END

        IF NOT EXISTS (SELECT 1 FROM SalesOrderItems WHERE OrderID = @OrderID)
        BEGIN
            RAISERROR('Order failed: The order has no items.', 16, 1);
        END

        -- Take the stock atomically. If any line no longer has enough stock the whole order fails.
        UPDATE PV
        SET PV.StockQuantity = PV.StockQuantity - OI.Quantity
        FROM ProductVariants PV
        INNER JOIN SalesOrderItems OI ON PV.VariantID = OI.VariantID
        WHERE OI.OrderID = @OrderID
          AND PV.StockQuantity >= OI.Quantity
          AND PV.Status = 'Active'
          AND (PV.UnitOfMeasure NOT IN ('Pack','Box') OR PV.UnitsPerPackage IS NOT NULL);

        IF @@ROWCOUNT <> (SELECT COUNT(*) FROM SalesOrderItems WHERE OrderID = @OrderID)
        BEGIN
            RAISERROR('Order failed: Insufficient stock or unavailable product for one or more items.', 16, 1);
        END

        DECLARE @NetTotal DECIMAL(10, 2) = (SELECT SUM(SubTotal) FROM SalesOrderItems WHERE OrderID = @OrderID);
        DECLARE @TaxAmount DECIMAL(10, 2) = ROUND(@NetTotal * @TaxRate, 2);
        DECLARE @GrandTotal DECIMAL(10, 2) = @NetTotal + @TaxAmount;

        IF @GrandTotal <> @StoredTotal
        BEGIN
            RAISERROR('Order failed: The order total no longer matches its items.', 16, 1);
        END

        IF @PaymentAmount IS NULL
            SET @PaymentAmount = @GrandTotal;

        IF @PaymentAmount < @GrandTotal
        BEGIN
            RAISERROR('Order failed: Payment does not cover the total amount.', 16, 1);
        END

        DECLARE @ChangeDue DECIMAL(10, 2) = @PaymentAmount - @GrandTotal;
        DECLARE @SaleID INT;

        INSERT INTO Sales (CustomerID, ProcessedByUserID, TotalAmount, TaxRate, TaxAmount, PaymentMethod, PaymentAmount, ChangeDue)
        VALUES (@CustomerID, @ProcessedByUserID, @GrandTotal, @TaxRate, @TaxAmount, @PaymentMethod, @PaymentAmount, @ChangeDue);

        SET @SaleID = SCOPE_IDENTITY();

        INSERT INTO SalesItems (SaleID, VariantID, Quantity, UnitPrice, Discount, SubTotal)
        SELECT @SaleID, VariantID, Quantity, UnitPrice, Discount, SubTotal
        FROM SalesOrderItems
        WHERE OrderID = @OrderID;

        INSERT INTO Inventory (VariantID, QuantityChange, Reason, ProcessedByUserID, TransactionReferenceID, Notes)
        SELECT VariantID, -Quantity, 'Sale', @ProcessedByUserID, @SaleID, 'Completed sales order ' + CAST(@OrderID AS VARCHAR(20)) + '.'
        FROM SalesOrderItems
        WHERE OrderID = @OrderID;

        UPDATE SalesOrders
        SET Status = 'Completed', SaleID = @SaleID
        WHERE OrderID = @OrderID;

        COMMIT TRANSACTION;

        SELECT @SaleID AS SaleID, @GrandTotal AS TotalAmount, @ChangeDue AS ChangeDue;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO
