CREATE TABLE SalesOrders (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    CustomerID INT NOT NULL,
    OrderDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    CreatedByUserID INT NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Pending'
        CONSTRAINT CK_SalesOrders_Status CHECK (Status IN ('Pending', 'Completed', 'Cancelled')),
    TotalAmount DECIMAL(10, 2) NOT NULL CONSTRAINT CK_SalesOrders_TotalAmount CHECK (TotalAmount >= 0),
    TaxRate DECIMAL(5, 4) NOT NULL DEFAULT 0.0000
        CONSTRAINT CK_SalesOrders_TaxRate CHECK (TaxRate >= 0 AND TaxRate <= 1),
    TaxAmount DECIMAL(10, 2) NOT NULL DEFAULT 0.00
        CONSTRAINT CK_SalesOrders_TaxAmount CHECK (TaxAmount >= 0),
    SaleID INT NULL,
    Notes NVARCHAR(500) NULL,

    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (CreatedByUserID) REFERENCES Users(UserID),
    FOREIGN KEY (SaleID) REFERENCES Sales(SaleID)
);
