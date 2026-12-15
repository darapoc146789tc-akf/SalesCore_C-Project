CREATE PROCEDURE sp_CreateSalesOrder
(
    @CustomerID INT,
    @CreatedByUserID INT,
    @TaxRate DECIMAL(5, 4) = 0,
    @Notes NVARCHAR(500) = NULL,
    @OrderItems udt_SalesOrderItemType READONLY
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @TaxRate < 0 OR @TaxRate > 1
    BEGIN
        RAISERROR('Order failed: Tax rate must be between 0 and 1.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM @OrderItems)
    BEGIN
        RAISERROR('Order failed: No items were provided.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM @OrderItems WHERE Quantity <= 0 OR ISNULL(Discount, 0) < 0)
    BEGIN
        RAISERROR('Order failed: Quantity must be positive and discount cannot be negative.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT VariantID FROM @OrderItems GROUP BY VariantID HAVING COUNT(*) > 1)
    BEGIN
        RAISERROR('Order failed: Duplicate variants in order items.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Customers WHERE CustomerID = @CustomerID)
    BEGIN
        RAISERROR('Order failed: Customer does not exist.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @CreatedByUserID)
    BEGIN
        RAISERROR('Order failed: User does not exist.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @Priced TABLE
        (
            VariantID INT PRIMARY KEY,
            Quantity INT NOT NULL,
            UnitPrice DECIMAL(10, 2) NOT NULL,
            Discount DECIMAL(10, 2) NOT NULL,
            SubTotal DECIMAL(10, 2) NOT NULL
        );

        INSERT INTO @Priced (VariantID, Quantity, UnitPrice, Discount, SubTotal)
        SELECT
            PV.VariantID,
            OI.Quantity,
            PV.SellingPrice,
            CASE WHEN ISNULL(OI.Discount, 0) > OI.Quantity * PV.SellingPrice
                 THEN OI.Quantity * PV.SellingPrice
                 ELSE ISNULL(OI.Discount, 0) END,
            OI.Quantity * PV.SellingPrice
                - CASE WHEN ISNULL(OI.Discount, 0) > OI.Quantity * PV.SellingPrice
                       THEN OI.Quantity * PV.SellingPrice
                       ELSE ISNULL(OI.Discount, 0) END
        FROM ProductVariants PV
        INNER JOIN @OrderItems OI ON PV.VariantID = OI.VariantID
        WHERE PV.Status = 'Active'
          AND (PV.UnitOfMeasure NOT IN ('Pack','Box') OR PV.UnitsPerPackage IS NOT NULL);

        IF (SELECT COUNT(*) FROM @Priced) <> (SELECT COUNT(*) FROM @OrderItems)
        BEGIN
            RAISERROR('Order failed: One or more products are unavailable.', 16, 1);
        END

        DECLARE @NetTotal DECIMAL(10, 2) = (SELECT SUM(SubTotal) FROM @Priced);
        DECLARE @TaxAmount DECIMAL(10, 2) = ROUND(@NetTotal * @TaxRate, 2);
        DECLARE @GrandTotal DECIMAL(10, 2) = @NetTotal + @TaxAmount;

        INSERT INTO SalesOrders (CustomerID, CreatedByUserID, Status, TotalAmount, TaxRate, TaxAmount, Notes)
        VALUES (@CustomerID, @CreatedByUserID, 'Pending', @GrandTotal, @TaxRate, @TaxAmount, @Notes);

        DECLARE @OrderID INT = SCOPE_IDENTITY();

        INSERT INTO SalesOrderItems (OrderID, VariantID, Quantity, UnitPrice, Discount, SubTotal)
        SELECT @OrderID, VariantID, Quantity, UnitPrice, Discount, SubTotal
        FROM @Priced;

        COMMIT TRANSACTION;

        SELECT @OrderID AS OrderID, @GrandTotal AS TotalAmount;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO
