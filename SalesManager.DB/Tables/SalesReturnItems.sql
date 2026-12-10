CREATE TABLE SalesReturnItems (
    ReturnItemID INT PRIMARY KEY IDENTITY(1,1),
    ReturnID INT NOT NULL,
    SaleItemID INT NOT NULL,
    VariantID INT NOT NULL,
    Quantity INT NOT NULL CONSTRAINT CK_SalesReturnItems_Quantity CHECK (Quantity > 0),
    UnitPrice DECIMAL(10, 2) NOT NULL,
    RefundAmount DECIMAL(10, 2) NOT NULL
        CONSTRAINT CK_SalesReturnItems_RefundAmount CHECK (RefundAmount >= 0),

    FOREIGN KEY (ReturnID) REFERENCES SalesReturns(ReturnID),
    FOREIGN KEY (SaleItemID) REFERENCES SalesItems(SaleItemID),
    FOREIGN KEY (VariantID) REFERENCES ProductVariants(VariantID)
);
