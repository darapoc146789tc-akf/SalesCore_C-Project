CREATE TYPE udt_SalesOrderItemType AS TABLE (
    VariantID INT NOT NULL,
    Quantity INT NOT NULL,
    Discount DECIMAL(10, 2) NOT NULL DEFAULT 0.00
);
GO
