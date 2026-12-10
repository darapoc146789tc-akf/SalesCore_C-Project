CREATE TABLE SalesOrderItems (
    OrderItemID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL,
    VariantID INT NOT NULL,
    Quantity INT NOT NULL CONSTRAINT CK_SalesOrderItems_Quantity CHECK (Quantity > 0),
    UnitPrice DECIMAL(10, 2) NOT NULL CONSTRAINT CK_SalesOrderItems_UnitPrice CHECK (UnitPrice >= 0),
    Discount DECIMAL(10, 2) NOT NULL DEFAULT 0.00
        CONSTRAINT CK_SalesOrderItems_Discount CHECK (Discount >= 0),
    SubTotal DECIMAL(10, 2) NOT NULL CONSTRAINT CK_SalesOrderItems_SubTotal CHECK (SubTotal >= 0),

    FOREIGN KEY (OrderID) REFERENCES SalesOrders(OrderID),
    FOREIGN KEY (VariantID) REFERENCES ProductVariants(VariantID)
);
